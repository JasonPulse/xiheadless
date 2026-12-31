namespace XiHeadless.Capabilities;

public sealed class Magic(ISession s) : IMagic
{
    public void Cast(Spell spell, uint target)
    {
        // The server resolves a spell's target by ActIndex (targid), NOT char id — passing index 0 makes the cast
        // a SILENT NO-OP (exactly like combat). This was the bug: every Cure was logged but never actually cast.
        // WorldState.TargidOf resolves self (MyIndex) / tracked-entity index / &0xFFF fallback in one place.
        ushort idx = s.State.TargidOf(target);
        s.State.CurrentTargetId = target;
        // A mounted char can't cast (a RDM healer arrived at camp on its chocobo and every Cure fizzled). Get off first.
        ActionPacket.GetOffMount(s);
        s.Enqueue(ActionPacket.Build(ActionPacket.CastMagic, target, idx, (uint)spell));
        if (SpellTimes.All.TryGetValue((ushort)spell, out var t)) StartRecast((ushort)spell, t.recastMs);
    }

    // Local recast clock: the server never sends spell recasts (the retail client times them from spell data),
    // and a cast sent during recast fails with no MP spent. Without it Ready() said yes every tick, so the kit
    // re-sent its top spell through the whole recast and never fell through to the next: Drusho fired Grand
    // Slam every 3s, healers sent each Cure ~3x per landing (2026-12-30). Base recast, no Fast Cast: a slightly
    // late retry, never an early one.
    readonly Dictionary<ushort, long> _readyAtMs = new();
    void StartRecast(ushort id, long ms)
    {
        long at = s.State.NowMs + ms;
        if (!_readyAtMs.TryGetValue(id, out var cur) || cur < at) _readyAtMs[id] = at;
    }
    bool OffRecast(Spell sp) => !_readyAtMs.TryGetValue((ushort)sp, out var at) || s.State.NowMs >= at;
    public bool Known(Spell spell) => s.State.KnowsSpell((ushort)spell);

    // 0x102 GP_CLI_COMMAND_EXTENDED_JOB (blu_data_t): hdr(4) SpellId@4 unk@5 pad@6-7 JobIndex@8
    // SupportJobFlg@9 pad@10-11 Spells[20]@12-31 unused[132]@32-163 => 164B = 41 words, exactly PacketSize[0x102]
    // (0x52 half-words); the old 168B was silently dropped, so no BLU ever set a spell. Blue spell ids are
    // 512+ and ride the packet offset by 0x200 (server: "spells in this packet are offsetted by 0x200").
    // SET: SpellId = id-0x200 AND Spells[slot] = id-0x200. UNSET: SpellId = 0, Spells[slot] = id-0x200.
    // Requires BLU main or sub (server-enforced); the LEARNING itself comes via the GM !addspell grant.
    public void SetBlueSpell(ushort blueSpellId, byte slot, bool set = true)
    {
        if (blueSpellId < 0x200 || slot >= 20) { Log.Info($"[magic] SetBlueSpell refused: id {blueSpellId} / slot {slot}"); return; }
        var p = new byte[164];
        SubPacket.WriteHeader(p, 0x102);
        byte off = (byte)(blueSpellId - 0x200);
        p[4] = set ? off : (byte)0;   // SpellId: non-zero = add
        p[8] = 16;                    // JobIndex = JOB_BLU
        p[9] = (byte)(s.State.MainJob == 16 ? 0 : 1);   // SupportJobFlg: BLU is our sub, not main
        p[12 + slot] = off;           // the slot being played with
        s.Enqueue(p);
        // Server: any set change puts the whole set on a 60s recast. Stamp the spells being set too; the 0x044 reply
        // that confirms them arrives after this.
        foreach (var id in (s.State.BlueSet ?? []).Append(set ? blueSpellId : (ushort)0)) if (id != 0) StartRecast(id, 60_000);
        Log.Info($"[magic] {(set ? "set" : "unset")} blue spell {blueSpellId} slot {slot}");
    }
    // known + LEVEL-usable + affordable MP + off its recast. The level gate matters: Known persists
    // across job changes, so a lv17 WHM was "Ready" for Cure III (lv21) and spam-failed every cast
    // (battle-msg 47) while the tank bled out — PartySupport hand-laddered around this for months.
    public bool Ready(Spell spell) => Known(spell) && UsableAtLevel(spell) && OffRecast(spell)
        && (Spells.Info.TryGetValue(spell, out var i) ? i.Mp <= s.State.Mp
            : !SpellTimes.All.TryGetValue((ushort)spell, out var t) || t.mp <= s.State.Mp)
        && (!IsBlue(spell) || BlueSetHas(spell));   // blue magic casts only once SET

    // The server's set (0x044). Known-but-unset blue magic fails at the server, so the kit fired spells that were
    // never in the set (2026-12-30).
    bool BlueSetHas(Spell sp) => s.State.BlueSet is { } set && Array.IndexOf(set, (ushort)sp) >= 0;
    static bool IsBlue(Spell sp) => (ushort)sp is >= 0x200 and < 0x300;

    // Main OR sub job reaches the spell's required level (SpellLevels: server spell_list jobs binary(22)).
    // Spells with no data stay permissive — never brick a cast on a data gap.
    bool UsableAtLevel(Spell sp)
    {
        if (!SpellLevels.HasData((ushort)sp)) return true;
        return (SpellLevels.For((ushort)sp, s.State.MainJob) is { } m && s.State.MainJobLevel >= m)
            || (SpellLevels.For((ushort)sp, s.State.SubJob) is { } su && s.State.SubJobLevel >= su);
    }

    /// Highest READY tier of the line, optionally capped (e.g. maxTier:3 = Cure III cap for MP economy).
    public Spell? BestReady(SpellLine line, byte maxTier = byte.MaxValue)
    {
        if (!Spells.Tiers.TryGetValue(line, out var tiers)) return null;
        for (int i = tiers.Length - 1; i >= 0; i--)
            if (Ready(tiers[i]) && (!Spells.Info.TryGetValue(tiers[i], out var inf) || inf.Tier <= maxTier))
                return tiers[i];
        return null;
    }

    public Spell? Highest(SpellLine line)
    {
        if (!Spells.Tiers.TryGetValue(line, out var tiers)) return null;
        for (int i = tiers.Length - 1; i >= 0; i--) if (Known(tiers[i])) return tiers[i];
        return null;
    }
    public Spell? Lowest(SpellLine line)
    {
        if (!Spells.Tiers.TryGetValue(line, out var tiers)) return null;
        foreach (var t in tiers) if (Known(t)) return t;
        return null;
    }
    // Cast the best/cheapest tier we can actually cast right now (level-gated via Ready).
    public bool CastHighest(SpellLine line, uint target, byte maxTier = byte.MaxValue)
    {
        if (BestReady(line, maxTier) is not { } sp) return false;
        Cast(sp, target);
        return true;
    }
    public bool CastLowest(SpellLine line, uint target)
    {
        if (!Spells.Tiers.TryGetValue(line, out var tiers)) return false;
        foreach (var t in tiers) if (Ready(t)) { Cast(t, target); return true; }
        return false;
    }
}
