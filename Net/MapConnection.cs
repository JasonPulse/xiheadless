using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;

namespace XiHeadless.Net;

/// Persistent map-server session: keeps the UDP connection alive, decrypts/decompresses/
/// splits inbound into WorldState, and frames/compresses/encrypts outbound. Runs a recv
/// loop + a send loop (keepalive 0x015). Brains drive it through the capability layer,
/// which talks to it via ISession (State + Enqueue) — there is no separate verb surface.
public sealed class MapConnection : ISession
{
    const int PH = 28; // FFXI_HEADER_SIZE
    static readonly bool Dbg = Environment.GetEnvironmentVariable("XI_DEBUG") == "1";

    readonly Socket _udp;
    readonly uint _charId;
    readonly byte[] _sessionKey;     // 20-byte key; md5 -> blowfish hash. key[4] (LE @16) +=2 each zone.
    FfxiBlowfish _bf;                // rebuilt on every zone change (server increments its copy too)
    readonly FfxiDecompress _dec;
    readonly FfxiCompress _comp;

    /// Fired after a zone change completes, with the new zone id (for navmesh reload).
    public event Action<ushort>? ZoneChanged;

    public WorldState State { get; } = new();

    ushort _clientId;       // our outgoing packet counter
    ushort _serverId;       // highest server packet id we've acked
    readonly object _sendLock = new();
    readonly List<byte[][]> _outQueue = new(); // pending sub-packet GROUPS (an atomic group never splits across frames)
    // The server decompresses each datagram into a 2500-byte buffer (map_constants.h kMaxBufferSize) and memcpy's it
    // back in after the 28-byte header, with no bounds check: a body over 2472 bytes overflows it and xi_map aborts
    // (__fortify_fail in recv_parse). Draining the whole queue into one frame did exactly that when a BLU queued 15
    // 164-byte 0x102 set-spell packets at once (2026-12-22, map pod restart). Cap each frame well under the limit;
    // the rest goes out on the next tick.
    const int MaxFrameBody = 1400;
    volatile bool _running;

    public MapConnection(IPEndPoint mapServer, uint charId, byte[] sessionKey, string resDir)
    {
        _charId = charId;
        _sessionKey = (byte[])sessionKey.Clone();
        _bf = BuildBlowfish();
        _dec = new FfxiDecompress(Path.Combine(resDir, "decompress.dat"));
        _comp = new FfxiCompress(Path.Combine(resDir, "compress.dat"));
        _mapServer = mapServer;
        _udp = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        // 1 MB SO_RCVBUF: the zone-in char-stream burst overflows the default kernel buffer and the OS
        // silently discards datagrams — the small event (0x032/0x034) frames that fire right after a
        // zone-in (home-point / new-char / gate-proximity cutscenes) were prime casualties, so their
        // event id never reached the parser (w.EventId stayed 0 -> generic auto-finish inert).
        _udp.ReceiveBufferSize = 1 << 20;
        // Same local address as the lobby used, for the reason spelled out on XiClient.LocalBind:
        // the map server looks our session up by the UDP source IP and compares it with the address the
        // login server recorded from the TCP side. They have to agree.
        XiClient.PinInterface(_udp);
        if (XiClient.LocalBind() is { } localEp)
        {
            _udp.Bind(localEp);
            Log.Always($"[map] bound local endpoint to {localEp.Address}");
        }
        // A Connect()ed UDP socket accepts datagrams ONLY from the exact peer address:port and discards
        // everything else without a trace. XI_UDP_OPEN=1 leaves it unconnected and uses SendTo/ReceiveFrom
        // instead, so a reply arriving from an unexpected source is seen and logged rather than silently
        // dropped. That is the difference between "the server never answered" and "we threw the answer away".
        _openSocket = Environment.GetEnvironmentVariable("XI_UDP_OPEN") == "1";
        if (_openSocket) _udp.Bind(new IPEndPoint(IPAddress.Any, 0));
        else _udp.Connect(mapServer); // matches the proven M1 path (Connect + Send/Receive)
    }

    readonly IPEndPoint _mapServer;
    readonly bool _openSocket;

    void Tx(byte[] p)
    {
        if (_openSocket) _udp.SendTo(p, _mapServer); else _udp.Send(p);
    }

    int Rx(byte[] buf)
    {
        if (!_openSocket) return _udp.Receive(buf);
        EndPoint from = new IPEndPoint(IPAddress.Any, 0);
        int n = _udp.ReceiveFrom(buf, ref from);
        Log.Always($"[udp] {n}B from {from}");
        return n;
    }

    // Mirrors the server's initBlowfish(): md5 of the 20-byte session key, then zero-truncate
    // the hash at its first zero byte, then key-schedule. (map_session.cpp initBlowfish)
    FfxiBlowfish BuildBlowfish()
    {
        var h = MD5.HashData(_sessionKey.AsSpan(0, 20));
        for (int i = 0; i < 16; i++) if (h[i] == 0) { for (int k = i; k < 16; k++) h[k] = 0; break; }
        return new FfxiBlowfish(h);
    }

    // Mirrors incrementBlowfish(): key[4] (the 5th uint32 = bytes 16-19 LE) += 2, then rebuild.
    void IncrementBlowfish()
    {
        uint k4 = BinaryPrimitives.ReadUInt32LittleEndian(_sessionKey.AsSpan(16));
        BinaryPrimitives.WriteUInt32LittleEndian(_sessionKey.AsSpan(16), k4 + 2);
        _bf = BuildBlowfish();
    }

    // ---- zone-in: SYNCHRONOUS send+receive on one thread (matches the proven M1/spike path),
    // BEFORE any background loops, to avoid a two-thread race on the socket. ----
    public bool ZoneInSync(int timeoutMs = 12000) => Handshake0x0A(timeoutMs);

    // The 0x00A double-send handshake, used for both the initial zone-in and every later
    // zone change. Sends 0x00A repeatedly (1st creates the session, a later one flushes char
    // data) until 0x00A comes back (InZone), then queues the 0x00C gameok. Runs on whichever
    // thread owns the socket reads at the time (initial: main; re-zone: the recv loop).
    bool Handshake0x0A(int timeoutMs)
    {
        _udp.ReceiveTimeout = 350;
        // 64 KB to match RecvLoop: this is the ONLY receive path during login AND every zone-in re-key —
        // the "login window" where the event (0x032) burst arrives. At 8192 a large zone-in/cutscene
        // datagram threw MessageSize, was swallowed as a timeout below, and vanished (no md5/decompress/
        // socket-error trace) — the root of the 0x032 reception gap. (Was left behind when RecvLoop hardened.)
        var buf = new byte[65536];
        ushort seq = 0;
        int sockErrs = 0;
        State.InZone = false;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < timeoutMs && !State.InZone)
        {
            seq++;
            var login = BuildLogin0x0A(seq);
            try
            {
                // The send belongs inside the retry, not ahead of it. Outside it, one transient send failure
                // was an UNHANDLED exception that killed the process: on a route that flaps (a Tailscale
                // advertised subnet, in the case that found this) macOS returns NetworkUnreachable on a
                // single datagram and is fine on the next one a moment later.
                // XI_MAP_PORT_SWEEP=lo-hi fans the handshake across a port range, for finding which port
                // the map process is really on when the zone table's answer gets us nothing. Diagnostic
                // only: the real client sends to the one port the lobby named.
                if (Environment.GetEnvironmentVariable("XI_MAP_PORT_SWEEP") is { Length: > 0 } sweep
                    && sweep.Split('-') is [var loS, var hiS]
                    && int.TryParse(loS, out int lo) && int.TryParse(hiS, out int hi))
                {
                    for (int port = lo; port <= hi; port++)
                        try { _udp.SendTo(login, new IPEndPoint(_mapServer.Address, port)); } catch { }
                }
                else Tx(login);                                          // first creates session; later one flushes
                if (Dbg && seq <= 6) Log.Info($"    [zonein] sent 0x00A seq {seq} to {_mapServer}");
                int n = Rx(buf);                                         // inline receive between sends
                // NEVER swallow a handshake-window dispatch failure (was Dbg-gated): this window is the zone-in
                // burst — exactly where event starts (0x032) ride — and a silent drop reads as "the server never
                // sent it" (the recv-gap ghost that strands chars in status=4 with no parsed id).
                if (n > PH + 16) { try { HandleInbound(buf[..n]); } catch (Exception ex) { Log.Always($"[zonein-dispatch-err] {n}B datagram DROPPED mid-dispatch: {ex.Message} (possible lost event burst)"); } }
            }
            catch (SocketException sx)
            {
                if (sx.SocketErrorCode != SocketError.TimedOut)
                {
                    sockErrs++;
                    Log.Always($"[zonein-sockerr] {sx.SocketErrorCode} — handshake datagram DROPPED (a lost event burst reads as a reception gap)");
                }
            }
        }
        if (!State.InZone && sockErrs > 0)
            Log.Always($"[zonein] gave up after {seq} attempts with {sockErrs} socket error(s). The route to {_mapServer} is failing, not the handshake");
        _clientId = (ushort)(seq + 1);
        if (State.InZone) { _everZoned = true; Enqueue(BuildGameOk()); }
        return State.InZone;
    }

    bool _everZoned;   // a session existed server-side at some point -> Stop() must run the full logout

    volatile bool _pendingZoneChange;   // set when a 0x0B ZONECHANGE is seen in the recv loop
    volatile bool _zoning;              // true while re-handshaking (pauses the send loop)
    int _gameOkCycles;                  // gameok resend counter; reset each zone-in
    bool _statusRequested;              // sent the 0x061 status request yet (this zone)?

    // c2s 0x061 GP_CLI_COMMAND_CLISTATUS: hdr(4) unknown00@4 padding@5. 8 bytes = 2 words. The server
    // replies via SendLocalPlayerPackets -> CLISTATUS2 0x062 (SKILLS), recasts, merits. Without this
    // request the bot never receives its skill levels.
    static byte[] BuildStatusRequest()
    {
        var p = new byte[8];
        SubPacket.WriteHeader(p, 0x061);
        return p; // unknown00 = 0
    }

    // Server sent 0x0B ZONECHANGE: it has already incremented its blowfish key (after encrypting
    // that packet), so we do the same, drop stale entities, and re-run the 0x00A handshake on the
    // new key. Same UDP socket/endpoint (single-process map server). Runs on the recv thread.
    void DoZoneChange()
    {
        _pendingZoneChange = false;
        _zoning = true;
        Log.Always("[zone] server requested zone change -> re-key + re-zone");
        ushort prevZone = State.ZoneId;
        State.InZone = false;
        State.Entities.Clear();
        _gameOkCycles = 0;                 // re-arm gameok resends for the new zone
        _statusRequested = false;          // re-request skills/status after the new zone-in
        IncrementBlowfish();   // ONCE — matches the server's single key-increment on the zone change (do NOT re-increment per retry)
        // CRITICAL PATH, now with RETRY: a single missed 0x00A used to leave the bot silently broken (thinks it
        // zoned but didn't). Retry the handshake on the same key before giving up.
        bool ok = false;
        for (int attempt = 1; attempt <= 3 && !ok; attempt++)
        {
            ok = Handshake0x0A(12000);
            if (!ok) Log.Always($"[zone] re-zone attempt {attempt}/3 — no 0x00A reply, retrying");
        }
        _udp.ReceiveTimeout = 1000;
        _zoning = false;
        if (ok) { Log.Always($"[zone] {prevZone} -> {State.ZoneId}"); ZoneChanged?.Invoke(State.ZoneId); }
        else Log.Always("[zone] re-zone FAILED after 3 attempts — connection likely dead; log will go stale for the babysitter to relaunch");
    }

    // 0x00C gameok: 12 bytes = hdr(4) + ClientState@4(u32,=0) + DebugClientFlg@8(u32,=0).
    // validate() requires ClientState==0 && DebugClientFlg==0, so the body fields are required.
    // Triggers the server to send the full char stream (JOB_INFO 0x01b, CLISTATUS 0x061, sync 0x067...).
    static byte[] BuildGameOk()
    {
        var p = new byte[12];
        SubPacket.WriteHeader(p, 0x00C);
        return p; // ClientState + DebugClientFlg already zero
    }

    byte[] BuildLogin0x0A(ushort seq)
    {
        var d = new byte[136];
        BinaryPrimitives.WriteUInt16LittleEndian(d, seq);
        BinaryPrimitives.WriteUInt16LittleEndian(d.AsSpan(PH), 0x000A);
        d[PH + 1] = 0x2E;
        BinaryPrimitives.WriteUInt16LittleEndian(d.AsSpan(PH + 2), seq);
        BinaryPrimitives.WriteUInt32LittleEndian(d.AsSpan(PH + 0x0C), _charId);
        BinaryPrimitives.WriteUInt16LittleEndian(d.AsSpan(PH + 0x58), 2);
        int sum = 0; for (int i = PH + 8; i < PH + 92; i++) sum += d[i];
        d[PH + 4] = (byte)(sum & 0xFF);
        MD5.HashData(d.AsSpan(PH, d.Length - PH - 16)).CopyTo(d, d.Length - 16);
        return d;
    }

    readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();

    public void Start()
    {
        _running = true;
        new Thread(RecvLoop) { IsBackground = true, Name = "xi-recv" }.Start();
        new Thread(SendLoop) { IsBackground = true, Name = "xi-send" }.Start();
    }

    int _stopping;

    public void Stop()
    {
        if (System.Threading.Interlocked.Exchange(ref _stopping, 1) == 1) return;
        if (!_loggedOut) TryLogout(abortOnHit: false);
        _running = false;
    }

    /// Clean logout: send 0x0E7 reqlogout (Mode=LogoutOn, Kind=Logout). The server applies a LEAVEGAME
    /// effect then runs the full logout (shuttingDown=1, char save) and only then is accounts_sessions
    /// DELETEd. The whole procedure takes ~30s; if we disconnect early the row falls to the slow
    /// MAX_TIME_LASTUPDATE d/c timeout instead -> ORPHANED session -> the next login fails 0xA2 on the
    /// unique-accid constraint. So hold the connection (SendLoop keeps the 0x015 keepalive flowing, so we're
    /// not flagged link-dead) for the full logout: ~30s in-game, ~40s real before the session is cleared.
    /// abortOnHit: LEAVEGAME carries the server's on-DAMAGE removal flag (status_effects.sql 'leavegame'),
    /// so one hit during the countdown CANCELS the logout server-side. Holding blindly then closed the socket
    /// on a char still in the world, and the mob killed it link-dead: 16 of 96 fleet sessions logged in dead
    /// (2026-09-30..10-07). With abortOnHit the hold returns false at the first HP drop, connection still up,
    /// so the caller can deal with the attacker and try again.
    public bool TryLogout(bool abortOnHit)
    {
        // InZone can be MOMENTARILY false mid-rezone (mog house 241->241, zone line) while the session is
        // very much alive server-side — skipping the logout then exits in milliseconds and ORPHANS the row
        // (the exact "instant stop, no 30s logout + 10s db clear" failure). If we were EVER zoned, the
        // session exists: wait briefly for the re-zone handshake to restore InZone, then do the full logout.
        if (!State.InZone && _everZoned)
            for (int t = 0; t < 15000 && !State.InZone; t += 500) Thread.Sleep(500);
        if (State.InZone)
        {
            Enqueue(BuildReqLogout());
            Log.Always("[logout] sent 0x0E7 — holding session 40s for the server's logout timer + db clear");
            byte last = State.Hpp;
            for (int t = 0; t < 40000; t += 250)
            {
                Thread.Sleep(250);
                byte now = State.Hpp;
                if (abortOnHit && now < last && t < 30000)   // past ~30s the server has already run leaveGame
                {
                    Log.Always($"[logout] hit during the logout countdown (HP {last}->{now}%) — the server cancelled it");
                    return false;
                }
                last = now;
            }
        }
        else if (_everZoned)
            Log.Always("[logout] WARNING: session was live but InZone never returned (dead re-zone?) — exiting without 0x0E7; the server row will orphan to the d/c timeout");
        _loggedOut = true;
        return true;
    }
    bool _loggedOut;

    static byte[] BuildReqLogout()
    {
        // 0x0E7: hdr(4) Mode@4 Kind@6 -> 8B = 2 words. Mode=LogoutOn(1), Kind=Logout(1).
        var p = new byte[8];
        SubPacket.WriteHeader(p, 0x0E7);
        BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(4), 0x01);
        BinaryPrimitives.WriteUInt16LittleEndian(p.AsSpan(6), 0x01);
        return p;
    }

    // ---- inbound: decrypt -> decompress -> split -> dispatch ----
    void RecvLoop()
    {
        _udp.ReceiveTimeout = 1000;
        // 64 KB read buffer: an inbound datagram larger than this makes Socket.Receive throw MessageSize and
        // (below) the whole frame was silently dropped — an event (0x032) riding a large zone-in/cutscene
        // datagram vanished with NO md5-fail and NO decompress-trunc, exactly the observed signature.
        var buf = new byte[65536];
        while (_running)
        {
            State.NowMs = _clock.ElapsedMilliseconds; // runtime clock for entity aging / repath timing
            int n;
            try { n = Rx(buf); }
            catch (SocketException sx) { if (sx.SocketErrorCode != SocketError.TimedOut) Log.Always($"[recv-sockerr] {sx.SocketErrorCode} — datagram DROPPED (a lost event frame reads as a reception gap)"); continue; }
            // Re-stamp at RECEIPT: Rx blocks up to 1s, so the pre-Rx stamp is stale. Packets stamped with it
            // tie a reader's "seen up to NowMs" marker and get skipped as old: a recruiter never saw the LFP
            // tell that landed during the block and never invited (Gamae/Nutha live test, 2026-10-07).
            State.NowMs = _clock.ElapsedMilliseconds;
            if (Dbg) Log.Info($"    [recv] {n}B head={Convert.ToHexString(buf.AsSpan(0, Math.Min(8, n)))}");
            if (n <= PH + 16) continue;
            var pkt = buf[..n];
            try { HandleInbound(pkt); } catch (Exception ex) { if (Dbg) Log.Info($"    [recv-err] {ex.Message}"); }
            if (_pendingZoneChange) DoZoneChange();   // re-key + re-zone on this same thread
        }
    }

    void HandleInbound(byte[] pkt)
    {
        State.LastInboundMs = Environment.TickCount64;   // server liveness (watchdog: silence = crash/restart)
        // server packet id from header[0:2] — echoed back as our ack (offset 2 outbound). ACK-AFTER-VALIDATE:
        // we must NOT advance the ack until the datagram passes md5, or a corrupt datagram gets acked and its
        // content is lost (the server, single-in-flight lockstep, thinks it was delivered and moves on). On an
        // md5-fail we return WITHOUT advancing, so the server resends it. No contiguity check (that would stall
        // on the legit zone-in sequence reset, e.g. 176->1) — we simply follow the last VALIDATED sid.
        ushort sid = BinaryPrimitives.ReadUInt16LittleEndian(pkt);

        _bf.DecipherBuffer(pkt, PH);
        var bodyMd5 = MD5.HashData(pkt.AsSpan(PH, pkt.Length - PH - 16));
        if (!bodyMd5.AsSpan().SequenceEqual(pkt.AsSpan(pkt.Length - 16))) { Log.Always($"    [md5-fail] sid={sid} len={pkt.Length} — datagram DROPPED, ack held so the server RESENDS it"); return; }
        if (sid != 0) _serverId = sid;   // validated -> safe to ack
        if (Dbg) Log.Info($"    [decrypted-ok] sid={sid} len={pkt.Length}");
        uint bits = BinaryPrimitives.ReadUInt32LittleEndian(pkt.AsSpan(pkt.Length - 20));
        var dec = _dec.Decompress(pkt.AsSpan(PH), bits);

        int off = 0;
        var ids = new List<string>();   // sub-packet boundary trace for the Dbg-gated [in sid=] line below
        while (off + 4 <= dec.Length)
        {
            ushort hdr = BinaryPrimitives.ReadUInt16LittleEndian(dec.AsSpan(off));
            var (id, words) = SubPacket.Parse(hdr);
            if (words == 0)
            {
                if (Dbg && dec.Length - off > 8) Log.Info($"      [split-stop words=0 @{off}/{dec.Length} tailrem={dec.Length - off}]");
                break;
            }
            int len = words * 4;
            if (off + len > dec.Length)
            {
                // id==0 here is the BENIGN 4-byte end-of-frame trailer (00 80 00 00 = hdr 0x8000) — expected
                // padding. A NON-zero id overrunning is a genuine framing desync (Dbg-gated one-liner).
                if (Dbg && id != 0) Log.Info($"      [split-stop overrun @{off} id=0x{id:x3} len={len} rem={dec.Length - off}]");
                break;
            }
            // 0x0B GP_SERV_COMMAND_LOGOUT: LogoutState@body0 == 2 (ZONECHANGE) -> re-zone after this packet.
            if (id == 0x00B && off + 5 <= dec.Length && dec[off + 4] == 2) _pendingZoneChange = true;
            ids.Add($"@{off}:0x{id:x3}.{words}w");
            PacketParsers.Dispatch(id, dec.AsSpan(off, len), State);
            off += len;
        }
        if (Dbg && ids.Count > 0) Log.Info($"      [in sid={sid} {dec.Length}B] {string.Join(",", ids)}");
    }

    // ---- outbound: drain queue -> frame -> compress -> size -> md5 -> encrypt ----
    void SendLoop()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (_running)
        {
            Thread.Sleep(400); // ~client cadence
            if (!State.InZone || _zoning) continue; // don't send while unzoned or mid re-zone handshake
            // Resend 0x00C gameok for the first few in-zone cycles to beat startup ack-instability
            // (the server only flushes the queued char data once our ack is in sync). Reset on each zone.
            if (++_gameOkCycles <= 4) Enqueue(BuildGameOk());
            // Once the char stream has flushed, request local-player status to get SKILLS (0x062) etc.
            if (_gameOkCycles == 3 && !_statusRequested) { _statusRequested = true; Enqueue(BuildStatusRequest()); }
            SendQueued((uint)sw.ElapsedMilliseconds);
        }
    }

    public void Enqueue(byte[] subPacket)
    {
        lock (_sendLock) _outQueue.Add([subPacket]);
    }

    // Add several sub-packets under one lock so SendQueued can't drain the queue between them — they
    // land in the same frame, consecutively (after the leading 0x015). Lets ordered pairs like the
    // 0x084->0x085 vendor-sell satisfy the server's PacketGuard "arriving in correct order" check.
    public void EnqueueAtomic(params byte[][] subPackets)
    {
        lock (_sendLock) _outQueue.Add(subPackets);
    }

    void SendQueued(uint timeNow)
    {
        // always include a position/keepalive 0x015 so the session never times out
        var batch = new List<byte[]> { BuildPos() };
        int bodyLen = batch[0].Length, groups = 0;
        lock (_sendLock)
        {
            foreach (var g in _outQueue)
            {
                int len = g.Sum(sp => sp.Length);
                if (groups > 0 && bodyLen + len > MaxFrameBody) break;   // first group always goes (no sub-packet is that big)
                batch.AddRange(g); bodyLen += len; groups++;
            }
            _outQueue.RemoveRange(0, groups);
        }

        // assemble sub-packets into a body, stamping each with our sequence at [2:4]
        var body = new List<byte>();
        foreach (var sp in batch)
        {
            _clientId++;
            BinaryPrimitives.WriteUInt16LittleEndian(sp.AsSpan(2), _clientId);
            body.AddRange(sp);
        }
        var bodyArr = body.ToArray();
        if (Dbg)
        {
            var ids = new List<string>();
            int o = 0; while (o + 4 <= bodyArr.Length) { ushort h = BinaryPrimitives.ReadUInt16LittleEndian(bodyArr.AsSpan(o)); var (sid2, wd) = SubPacket.Parse(h); if (wd == 0) break; ids.Add($"0x{sid2:x3}"); o += wd * 4; }
            Log.Info($"    [send] subs=[{string.Join(",", ids)}] clientId={_clientId} ack={_serverId}");
        }

        // out buffer: [28 header][compressed + 4B size][16B md5]
        var comp = new byte[bodyArr.Length * 2 + 32];
        int bits = _comp.Compress(bodyArr, comp);
        // Server's byte length = zlib_compressed_size(bits) = (bits+7)/8 — the out[0]=1
        // header byte is already INCLUDED in this count (do NOT add +1, or the size field,
        // md5, and cipher boundaries shift by one and the server silently drops the packet).
        int compBytes = (bits + 7) / 8;
        int sizeFieldPos = compBytes;
        var outPkt = new byte[PH + compBytes + 4 + 16];
        Array.Copy(comp, 0, outPkt, PH, compBytes);
        BinaryPrimitives.WriteUInt32LittleEndian(outPkt.AsSpan(PH + sizeFieldPos), (uint)bits);
        // header
        BinaryPrimitives.WriteUInt16LittleEndian(outPkt.AsSpan(0), _clientId);
        BinaryPrimitives.WriteUInt16LittleEndian(outPkt.AsSpan(2), _serverId);
        BinaryPrimitives.WriteUInt32LittleEndian(outPkt.AsSpan(8), timeNow);
        // md5 over [compressed + size], then encipher payload region
        int payloadLen = compBytes + 4;
        MD5.HashData(outPkt.AsSpan(PH, payloadLen)).CopyTo(outPkt, PH + payloadLen);
        int cypher = ((payloadLen + 16) / 4) & ~1;
        _bf.EncipherBuffer(outPkt, PH, cypher * 4);
        try { Tx(outPkt); } catch { }
    }

    byte[] BuildPos()
    {
        // 0x015 GP_CLI_COMMAND_POS. Server expects PacketSize[0x015]=0x10 → SmallPD_Size=16 →
        // 8 words = 32 bytes (NOT 28; the server validates the exact size or rejects "Bad packet size").
        // CRITICAL field order (0x015_pos.cpp process: newY=z@8, newZ=y@12, "Not a typo"):
        // the server reads the VERTICAL (loc.p.y) from @8 and horizontal-z (loc.p.z) from @12.
        // So @8 must carry our vertical (State.Y) and @12 our horizontal (State.Z). Swapping these
        // put the bot's height = its Z coord -> hundreds of yalms in the air (clipping walls).
        var p = new byte[32];
        SubPacket.WriteHeader(p, 0x015);
        BinaryPrimitives.WriteSingleLittleEndian(p.AsSpan(4), State.X);   // -> loc.p.x
        BinaryPrimitives.WriteSingleLittleEndian(p.AsSpan(8), State.Y);   // -> loc.p.y (VERTICAL)
        BinaryPrimitives.WriteSingleLittleEndian(p.AsSpan(12), State.Z);  // -> loc.p.z (horizontal)
        p[20] = (byte)State.Rotation;                       // dir
        p[21] = (byte)(State.Moving ? 0x06 : 0x04);         // flags: GroundMode(0x04) + RunMode(0x02) when moving
        return p;
    }

}
