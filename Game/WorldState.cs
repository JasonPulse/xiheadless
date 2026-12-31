namespace XiHeadless.Game;

/// Live game state, updated by inbound packet handlers. The brain reads this.
public sealed class WorldState
{
    public uint MyId;
    public ushort MyIndex;      // our own targid (ActIndex from the 0x00A zone-in) — to target self-buff job abilities
    public string MyName = "";
    public EntityLook MyLook;   // self appearance (race/face/equipment) from the 0x0A zone-in GrapIDTbl — for rendering the local PC
    public ushort ZoneId;
    public float X, Y, Z;       // X/Z horizontal plane, Y vertical (height)
    public byte Rotation;       // 0-255 heading
    public bool Moving;         // set by the navigator; drives the 0x015 RunMode flag
    public long NowMs;          // monotonic clock (set by the runtime each update) for entity aging
    public long LastInboundMs;  // stamped on EVERY inbound datagram — the server-silence watchdog reads this
                                // (UDP has no disconnect: a server crash/restart just goes quiet)
    public long RevivedMs;      // last home-point revive (NO weakness on this server — only a healer Raise weakens)
    public ushort HomePointZone; // zone the last home-point warp landed in (set by the 0x00A parse); 0 = no death yet this session
    public long SelfGroupListMs; // last 0x0DD group_list entry about SELF — the server refreshes the roster on
                                 // leave/disband, so a self entry NOT followed by a member's re-listing means
                                 // that member left the party (disband detection, event-driven)
    public int MaxHp, MaxMp;    // from 0x061 clistatus: the real maximum, gear and food included
    public int BaseMaxHp, BaseMaxMp; // from 0x01b job_info: health.maxhp, the maximum before any bonus
    public uint Hp, Mp, Tp;     // current absolute values (from 0x0DF group_attr); TP 0-3000
    public uint Gil;            // gil balance (from the item-65535 entry in 0x01F/0x020)
    public byte MainJob, MainJobLevel, SubJob, SubJobLevel;
    // Level attained on EVERY job (0x1B job_lev[16]) — the main/sub seesaw reads this to decide which job
    // needs leveling (a sub must sit at ceil(main/2), and subs never earn exp directly).
    public readonly Dictionary<byte, int> JobLevels = new();
    public ushort ExpNow, ExpNext;   // exp into current level / exp needed to ding (from 0x061 CLISTATUS)
    public byte NationId = 255;      // 0=San d'Oria 1=Bastok 2=Windurst (0x061 @80; 255 = not yet received)
    public ushort BindZone;          // home-point zone (0x061 BindZoneNo @74)
    public readonly ushort[] Stats = new ushort[7]; // STR,DEX,VIT,AGI,INT,MND,CHR (base)
    public byte Hpp, Mpp;       // HP%/MP% (0x037 / 0x0DF)
    public byte ServerStatus;   // animation/status (idle, engaged, dead, ...) from 0x037
    public byte VisibleGmLevel; // flags0 bits 29-31 of 0x037 — nonzero once !togglegm applied (GM icon shown)
    // Active status-effect ids from 0x037. USHORT, not byte: the packet splits an id across two places,
    // the low byte in BufStatus[32] and two high bits per slot in BufStatusBits, so ids of 256 and above
    // (every Corsair roll, every Puppetmaster maneuver, Aftermath, the en-spell II line) only come out
    // right when both halves are recombined. 0 = none, 255 = empty slot, as the server writes EFFECT_NONE.
    public ushort[] StatusIcons = new ushort[32];
    public bool IsMounted => System.Array.IndexOf(StatusIcons, (ushort)252) >= 0;   // EFFECT_MOUNTED (252) — on a chocobo
    public bool IsSneaked => System.Array.IndexOf(StatusIcons, (ushort)71) >= 0;    // EFFECT_SNEAK (71)
    public bool IsInvisible => System.Array.IndexOf(StatusIcons, (ushort)69) >= 0;  // EFFECT_INVISIBLE (69)
    public byte[] KnownSpellBits = System.Array.Empty<byte>(); // 0x0AA bitmap; bit N = spell N known
    public byte[] UsableWsBits = System.Array.Empty<byte>();   // 0x0AC bitmap; bit N = weapon skill N usable now
    public ushort[]? BlueSet;   // 0x044 (BLU): blue spell id per set slot (0 = empty); null until the server sends one
    public uint CurrentTargetId; // last target we engaged/acted on (for disengage etc.)
    public bool InZone;         // true once 0x00A zone-in parsed
    // Every worn piece: equip slot kind -> (container, inventory slot), from 0x050 (cleared by 0x04F). The junk
    // seller skips worn pieces instead of marking them unsellable forever.
    public readonly Dictionary<byte, (byte container, byte slot)> Equipped = new();
    public bool IsEquipped(byte container, byte slot)
    {
        foreach (var v in Equipped.Values.ToArray()) if (v.container == container && v.slot == slot) return true;
        return false;
    }
    public bool MainHandEquipped;   // 0x050 equip_list, EquipKind 0: inventory slot != 0 = a weapon is on

    // Job-ability recast tracking (client-side): NowMs when each ability was last fired. Combat.AbilityReady
    // compares against AbilityInfo.Recast (seconds); the server enforces the real recast, so this only has
    // to be approximately right. No entry = never used = ready.
    public readonly Dictionary<Ability, long> AbilityUsedMs = new();

    // Party invite (0x0DC GROUP_SOLICIT_REQ): set when another PC invites us to a party; the invitee
    // answers with 0x074. Cleared on accept.
    public volatile bool PartyInvitePending;
    public string PartyInviterName = "";

    // Other party members seen via 0x0DD group_list (key = char id). A non-empty fresh roster confirms a
    // party formed; it's also the basis for party healing/assist. Self is tracked via the HP/MP fields above.
    public readonly Dictionary<uint, PartyMember> PartyMembers = new();
    // Last PARTY chat line received per sender name (0x017 Kind=4) — the fleet's cross-process message bus.
    // Party chat is relayed cross-zone by the server, so two bots can coordinate (e.g. the Reunion RALLY
    // handshake) even when neither can see the other's entity. Includes our own echoed lines — filter by name.
    public readonly Dictionary<string, (string msg, long ms)> PartyChat = new(StringComparer.OrdinalIgnoreCase);

    // Shouts (Kind 1) — the ZONE-WIDE channel: party recruitment (PartyFinder LFM/LFP) rides shouts, like
    // real players. Last shout per sender; includes our own echo — filter by name.
    public readonly Dictionary<string, (string msg, long ms)> Shouts = new(StringComparer.OrdinalIgnoreCase);

    // Tells (Kind 3) — the PARTYLESS coordination channel: a relogged tank with no party can't party-chat,
    // so the REFORM handshake (stale-roster recovery) rides tells. Keyed by sender, latest message wins.
    public readonly Dictionary<string, (string msg, long ms)> Tells = new(StringComparer.OrdinalIgnoreCase);

    // Full chat log (ALL kinds) for a graphical client's chat window. Bounded ring. The receive
    // thread appends; UI readers should snapshot defensively (it can race like Entities).
    public readonly List<ChatLine> ChatLog = new();
    public void AddChat(byte kind, string sender, string msg, long ms)
    {
        ChatLog.Add(new ChatLine(kind, sender, msg, ms));
        if (ChatLog.Count > 256) ChatLog.RemoveRange(0, ChatLog.Count - 256);
    }

    // Combat feedback stream for a graphical client: floating damage/heal/miss numbers over the target.
    // Kind: 0=damage, 1=heal, 2=miss. Monotonic Seq lets a renderer spawn only NEW events. Additive —
    // bots ignore this; the receive thread appends (snapshot defensively). Bounded ring.
    public readonly record struct CombatFxEvent(uint Target, int Amount, byte Kind, long Ms, long Seq);
    public readonly List<CombatFxEvent> CombatFx = new();
    private long _combatFxSeq;
    public void AddCombatFx(uint target, int amount, byte kind, long ms)
    {
        CombatFx.Add(new CombatFxEvent(target, amount, kind, ms, ++_combatFxSeq));
        if (CombatFx.Count > 128) CombatFx.RemoveRange(0, CombatFx.Count - 128);
    }

    // Active NPC event/cutscene/menu (from 0x32/0x34). Needed to respond (0x5B EVENTEND).
    public bool EventActive;
    public uint EventNpcId;
    public ushort EventNpcIndex;
    public ushort EventId;
    public DateTime LastEventDrivenUtc;   // when a brain capability last deliberately drove an event (so the auto-completer doesn't stomp it)

    // Quest log (from 0x056 MISSION::OTHER). Keyed by the LogType "Port" (QuestOffer::* = active/accepted
    // bitmaps 0x50-0x88+, QuestComplete::* = completed bitmaps 0x90-0xC8+). Each value is a 256-bit (32-byte)
    // bitmap: quest N -> byte[N/8] bit (N%8). Sent per area on zone-in. Lets the bot READ real quest state
    // (accepted/completed) instead of guessing — e.g. confirm the subjob quest before attempting it.
    public readonly Dictionary<ushort, byte[]> QuestLog = new();

    // /check (con) result, filled by the 0x029 reply to a 0x0DD check (Consider).
    public uint ConTargetId;     // mob we're awaiting a con for
    public int ConDifficulty;    // 0=TooWeak,1=IncrediblyEasy,2=EasyPrey,3=DecentChallenge,4=EvenMatch,5=Tough,6=VeryTough,7=IncrediblyTough; -1=pending
    public byte ConMobLevel;

    // Last synthesis result (0x06F COMBINE_ANS). SynthResult: -1=none/pending since reset, else the
    // SynthesisResult code (0=Success,1=Failed,2=Interrupted,6=SkillTooLow,13=MustWaitLonger,14=InterruptedCritical).
    // The crafter resets it to -1 before each synth and waits for the server to set it.
    public volatile int SynthResult = -1;
    public ushort SynthItemNo;   // result item id (on success)
    public byte SynthCount;      // result quantity

    // Last delivery-box (0x04B GP_SERV_COMMAND_PBX_RESULT) reply, encoded as (command << 8) | slot.
    // The server only replies to a Set when it SUCCEEDS (a failed insert/bad receiver sends nothing),
    // so Delivery uses this to confirm a send and find a free outgoing slot. -1 = none since reset.
    public volatile int DboxAck = -1;

    // The last delivery-box reply as (command << 8 | slot) << 8 | Result, so the waiter can see a REFUSAL
    // for the action it asked about rather than only a success. Result 0x01 is success; anything else is
    // an error message id.
    public volatile int DboxResult = -1;

    // Skill levels (0x062 skill_base[64]); skill id -> level. Masks the capped (0x8000) bit.
    // Encoding differs by type: combat/magic (1-45) are raw skill points; CRAFT skills (48-57) are
    // packed as (level<<5 | rank), so we shift them down to whole craft levels. SkillLevel returns the
    // brain-meaningful value for either (e.g. raw 32 for Smithing => level 1, not 32).
    public readonly ushort[] Skills = new ushort[64]; // [1]=H2H,[3]=Sword,[5]=Axe,[36]=Elemental,[50]=Smithing,...
    public int SkillLevel(int id)
    {
        if (id < 0 || id >= 64) return 0;
        int v = Skills[id] & 0x7FFF;
        return id is >= 48 and <= 57 ? v >> 5 : v;   // craft = level<<5 | rank; others = raw points
    }
    // Cumulative skill-up amount this session, per skill id, in 0.1-level units (from 0x029 SKILL_GAIN).
    // 0x062 only resends the integer level on a level cross, so this is how we see fine-grained gains.
    public readonly int[] SkillGains = new int[64];
    // Inventory: (container,slot) -> itemId (from 0x01F item list). Lets us find an item to equip.
    public readonly Dictionary<(byte container, byte slot), ushort> Inventory = new();
    public int InventoryMax;   // usable main-bag slots (0x01C ItemNum2[0] - 1); 0 = not yet received
    // Parallel (container,slot) -> stack quantity, so we can drop a whole stack to free a slot.
    public readonly Dictionary<(byte container, byte slot), ushort> InventoryQty = new();

    // Last Auction House bid result (0x04C). 0 = none/pending since reset; else the server Result byte:
    // 0x01 = bought, 0xC5 = no listing at/below bid, 0xE5 = inventory full OR rare item already owned.
    public volatile int AucResult;
    public ushort AucResultItem;

    // Shop-sell appraisal (0x03D GP_SERV_COMMAND_SHOP_SELL, the reply to a 0x084 SHOP_SELL_REQ). The
    // server ONLY replies — with the base price, and stages the item for sale — if the item is sellable
    // (not NOSALE). No reply => unsellable. -1 = none/pending since reset.
    public volatile int SellAppraisePrice = -1;
    public byte SellAppraiseSlot;
    // NPC shop inventory (0x03C shop_list): shop slot index -> (item id, unit price). Buying references
    // the slot index (the server ignores the packet's ShopNo). Cleared by IShop before each OpenShop.
    public readonly Dictionary<byte, (ushort itemId, uint price)> Shop = new();

    /// True if the bot has learned the given spell (from the 0x0AA magic-data bitmap).
    public bool KnowsSpell(ushort spellId)
    {
        int i = spellId >> 3;
        return i < KnownSpellBits.Length && (KnownSpellBits[i] & (1 << (spellId & 7))) != 0;
    }

    /// True if the server lists this weapon skill as usable right now (from the 0x0AC command-data bitmap).
    public bool CanUseWs(ushort wsId)
    {
        int i = wsId >> 3;
        return i < UsableWsBits.Length && (UsableWsBits[i] & (1 << (wsId & 7))) != 0;
    }

    public readonly Dictionary<uint, Entity> Entities = new();

    /// Resolve a UniqueNo (entity id) to the server's ActIndex/targid — the field the server uses to target
    /// actions/spells (0x01a_action.cpp: PAI->Engage(ActIndex)), NOT UniqueNo. Passing targid 0 makes the
    /// action a SILENT NO-OP (the historic Cast/Engage bug). Ourself -> MyIndex; a tracked entity with a
    /// nonzero Index -> that Index; else fall back to (id & 0xFFF) (targid = id & 0xFFF for FFXI entities).
    /// Server heading byte from (ax,az) to (bx,bz), matching worldAngle() in common/utils.cpp exactly.
    /// The server's melee check (charentity.cpp: !facing(loc.p, PTarget->loc.p, 64)) answers
    /// "Unable to see <target>." and refuses the attack unless loc.p.rotation points at the target, so this
    /// has to be the server's formula and not a plain atan2, which comes out about 30 degrees off.
    public static byte HeadingTo(float ax, float az, float bx, float bz)
    {
        if (ax == bx && az == bz) return 0;
        byte angle = (byte)(int)(System.MathF.Atan((bz - az) / (bx - ax)) * -(128f / System.MathF.PI));
        return (byte)(ax > bx ? angle + 128 : angle);
    }

    /// Turn to face an entity we know about, so the next action passes the server's facing check.
    public void FaceEntity(uint entityId)
    {
        if (Entities.TryGetValue(entityId, out var e)) Rotation = HeadingTo(X, Z, e.X, e.Z);
    }

    public ushort TargidOf(uint id) =>
        id == MyId ? MyIndex :
        Entities.TryGetValue(id, out var e) && e.Index != 0 ? e.Index :
        (ushort)(id & 0xFFF);

    // Who is ATTACKING us / our party, learned from 0x028 action packets (the combat actions the bot was
    // previously blind to — it could only see HP% fall, never the attacker count). Key = the mob's actor id,
    // value = (the id it actioned: our MyId or a party member, + NowMs of that action). IPerception ages this
    // out. Lets the bot SEE "2 mobs are on it" and "a mob is on the healer" instead of guessing.
    public readonly Dictionary<uint, (uint target, long ms)> Attackers = new();
    // Last CONFIRMED heal from the 0x028 action packet (msg 7 = "<target> recovers <amount> HP") — the ground
    // truth a healer checks after casting, as opposed to its own "I cast Cure" decision log.
    public (uint actor, uint target, int amount, long ms) LastHeal;
    // Our PET, from 0x068 pet_sync (pushed to the master only, on charm/call, every pet update, and with index 0
    // when it is released or dies). PetIndex 0 = no pet. PetTarget = the id the pet is attacking (0 = idle).
    public ushort PetIndex;
    public byte PetHpp;
    public uint PetTarget;
    // Our last Charm's verdict from 0x028 (136 = charmed, 137 = resisted, 127 = can't be charmed: the server
    // binds it instead), so a BST learns which mobs take a charm.
    public (uint target, int message, long ms) LastCharm;

    // A browsed player-bazaar's inventory (s2c 0x105 per item, after our c2s 0x105 list request):
    // bazaar slot index -> (item id, unit price, stack count). Cleared by the buyer before each Browse.
    public readonly Dictionary<byte, (ushort item, uint price, uint num)> BazaarList = new();

    public override string ToString() =>
        $"id=0x{MyId:X} zone={ZoneId} pos=({X:F1},{Y:F1},{Z:F1}) rot={Rotation} " +
        $"HP%={Hpp} status={ServerStatus} maxHP={MaxHp} maxMP={MaxMp} " +
        $"job={MainJob}/{MainJobLevel} sub={SubJob}/{SubJobLevel} gil={Gil} entities={Entities.Count}";
}

/// A fellow party member, learned from 0x0DD group_list. Carries vitals for healing/assist decisions.
public sealed class PartyMember
{
    public uint Id;
    public byte Hpp, Mpp;
    // 0x0DD ZoneNo: 0 = the member is in OUR zone (vitals above are live); nonzero = the member is in THAT
    // other zone (the server then zeroes the HP fields, so Hpp==0 must NOT be read as "dead" — check Zone
    // first). This is the authoritative cross-zone partner location; entity views only cover ~50y.
    public ushort Zone;
    public long LastSeenMs;
}

public sealed class Entity
{
    public uint Id;
    public ushort Index;
    public string Name = "";
    public float X, Y, Z;       // X/Z horizontal, Y vertical
    public byte Rotation;
    public byte Hpp;
    public long LastSeenMs;     // for aging out stale entities
    public uint ClaimId;        // mob's claim owner (0x00E UPDATE_STATUS @0x2C, m_OwnerID); 0 = unclaimed

    // Type/allegiance, learned from a 0x00E carrying UPDATE_HP (persists across pos-only updates).
    public byte Allegiance;     // 0x00E @0x29: 0=MOB, 1=PLAYER, 2-4=town NPC nation, 5-6=beastmen
    public byte NamePrefix;     // @0x27: bit 0x08 set => owned by a PC (pet/trust/fellow)
    public bool TypeKnown;      // true once an UPDATE_HP packet set the type fields

    /// An attackable wild monster: allegiance MOB, not a PC-owned pet/trust.
    public bool IsMob => TypeKnown && Allegiance == 0 && (NamePrefix & 0x08) == 0;

    /// Visual "look" (model), from UPDATE_LOOK @0x30. For a graphical client to pick the 3D model.
    public EntityLook Look;
}

/// The FFXI entity "look" (look_t @ body 0x30). Type 0 (STANDARD) = a single <see cref="ModelId"/>
/// (mobs/simple NPCs). Type 1 (EQUIPPED) / 7 (CHOCOBO) = race+face + 8 equipment model ids (PCs,
/// town NPCs). Other types (2 door, 3 elevator, 4 ship) have no renderable creature model.
public struct EntityLook
{
    public ushort Type;      // MODELTYPE: 0 standard,1 equipped,2 door,3 elevator,4 ship,6 automaton,7 chocobo
    public ushort ModelId;   // STANDARD only: the mob/NPC model id
    public byte Face, Race;  // EQUIPPED
    public ushort Head, Body, Hands, Legs, Feet, Main, Sub, Ranged; // EQUIPPED slot model ids
    public bool Known;
}

/// One line of chat for a client chat window. Kind (FFXI channel): 1=Shout, 3=Tell, 4/15=Party,
/// 5=Linkshell, 6=Say(area), 26=Emote, 0=Say, others=system/misc. Sender empty for system lines.
public readonly record struct ChatLine(byte Kind, string Sender, string Message, long Ms);
