namespace XiHeadless.Brains;

/// WHM solo leveling — SELF-FUNDING loop (the RMT grant API isn't on the server yet, and bots should earn
/// their own keep). It buys what it can afford upfront (with whatever gil it has — a one-time seed, or none),
/// then grinds, SELLS DROPS for gil on vendor trips, and keeps buying upgrades from that drop money as it can
/// afford + reach the level: a real CLUB (a wand does ~1 dmg), Dia (pull+DoT) & Cure scrolls, then better
/// gear. It grinds with Dia-pull, club melee, Cure-self when low. Per the network-gnomes WHM guide.
public sealed class WhmBrain(
    IPerception p, INavigation nav, ICombat combat, IMagic magic, IZoning zoning, IGear gear,
    IAuctionHouse ah, IDelivery delivery, IInventory inv, IShop shop, IJobChange jobs,
    IQuests quests, ITradeNpc trade, IEvents events, IChat chat, ILifecycle lifecycle, IParty party) : IBrain
{
    const Nation HomeNation = Nation.Windurst;
    const string AhZone = "Windurst Woods";
    const byte ClubSkill = 11;

    const ushort AshClub      = 17024; // lv1 club (4 dmg)
    const ushort ChestnutClub = 17025; // lv16 club (9 dmg) — melee upgrade
    const ushort BrassHairpin = 12529; // head, lv10 (+MP)
    const ushort BattleGloves = 12799; // hands, lv14

    // 18-38 bracket per the network-gnomes WHM guide — every id + level VERIFIED against this server's
    // item_equipment.sql. Bought self-funded via Restock as level + gil allow; equipped in the level pass.
    const ushort SilverHairpin = 12495; // head lv20 (+MP)
    const ushort BaronsSaio    = 14447; // body lv20 (INT/MND)
    const ushort BaronsSlops   = 15405; // legs lv20 (hMP)
    const ushort GarrisonHose  = 14314; // legs lv21 (TP alt; slops preferred for heal role)
    const ushort PixieMace     = 17414; // club lv24 (acc+5)
    const ushort HolyPhial     = 13073; // neck lv26
    const ushort DevoteesMitts = 14024; // hands lv27 (cure enhancement)
    const ushort SeersTunic    = 14424; // body lv29
    const ushort SeersPumps    = 15313; // feet lv29 (MP/MND)
    const ushort MelampusStaff = 18605; // staff lv29 (cure potency)
    const ushort PeacockCharm  = 13056; // neck lv33 (acc)
    const ushort HolyMaul      = 17080; // club lv38 (MND+3)

    public async Task RunAsync(CancellationToken ct)
    {
        // LIFE GOAL at 18+ (user architecture: the subjob quest is a PHASE of every job brain, not a brain):
        // accept the quest if new, or run the trade-completion the moment this character holds its item set.
        // Idempotent per session; the grind below proceeds regardless.
        await Task.Delay(4000, ct);
        // LIFE GOAL at 18+ (the subjob-slot quest is a PHASE of this brain): accept if new, or run the
        // trade-completion once this character holds its item set. Idempotent; the grind proceeds regardless.
        var sjq = new SubjobQuest(p, nav, zoning, quests, trade, combat, gear, inv, ah, shop, events);
        if (p.World.MainJobLevel >= 18 && (!sjq.Accepted() || sjq.HasItems()))
            await sjq.Advance(ct);

        // Full arc via the shared JobLifecycle: WHM is a basic job, leveled SOLO + self-funding (no seesaw
        // partner — SubJob 0). BuildCfg keeps every WHM-specific hook (Dia pull, Cure
        // self-heal/post-kill heal); JobLifecycle adds the level-gated nursery + baby phase + safe recovery.
        await new JobLifecycle(p, nav, combat, zoning, gear, ah, delivery, inv, shop, jobs, quests, trade, events,
            new JobLifecycle.Config
            {
                MainJob = Job.Whm, SubJob = Job.Blm, MainTarget = 0,   // /BLM: the solo-WHM sub (Stone nukes, Drain sustain, Sleep) — was subless (user 2026-08-04)
                GrindCfgFor = _ => BuildCfg(), Tag = "whm",
            }, lifecycle: lifecycle, chat: chat, magic: magic, party: party).RunAsync(ct);
    }

    LevelGrind.Config BuildCfg() => new()
    {
        HomeNation = HomeNation,
        AhZone = AhZone,
        // The shared gear-table buy (session start, Party days, after sell trips), like every other brain. The old
        // hand ladder only shopped after a full-bag sell and wanted 2,500-5,000 gil per 270-785 gil piece, so a
        // dying WHM never bought armor (Gralou/Nekia: 1 item at lvl 25/26). Scrolls are appended by JobKits.
        BuyItems = GearRoutines.BuyList(GearTable).ToArray(),
        GearTable = GearTable,
        Keep = Keep,
        Equip = Equip,
        WepSkillForLevel = _ => ClubSkill,
        ConMin = 2, ConMax = 4,                                // lvl-1 cons everything EvenMatch; cap at 4
        SellJunkWhenFull = true, SellAtItems = 18,             // SELL DROPS to fund upgrades (no grants)
        Pull = Pull,
        EmergencyHeal = EmergencyHeal,
        PostKillHeal = PostKillHeal,
        RestHpTrigger = 55, RestHpTarget = 85, RestMpPct = 25, // rest mostly for HP; post-kill Cure handles the rest
        Tag = "whm",
    };

    // (item, slot, min level) — ascending per slot, so the best wearable OWNED piece wins per slot
    // (EquipSet skips unowned; the server ignores over-level). The old hand-rolled inv.Has ladder is gone.
    static readonly (ushort item, byte slot, byte lvl)[] GearTable = GearRoutines.WithWeaponLadder(new (ushort item, byte slot, byte lvl)[]
    {
        (AshClub, EquipSlot.Main, 1),
        (BrassHairpin, EquipSlot.Head, 10),
        (BattleGloves, EquipSlot.Hands, 14),
        (ChestnutClub, EquipSlot.Main, 16),
        (SilverHairpin, EquipSlot.Head, 20),
        (BaronsSaio, EquipSlot.Body, 20),
        (BaronsSlops, EquipSlot.Legs, 20),
        (PixieMace, EquipSlot.Main, 24),
        (HolyPhial, EquipSlot.Neck, 26),
        (DevoteesMitts, EquipSlot.Hands, 27),
        (SeersTunic, EquipSlot.Body, 29),
        (SeersPumps, EquipSlot.Feet, 29),
        (MelampusStaff, EquipSlot.Main, 29),
        (PeacockCharm, EquipSlot.Neck, 33),
        (HolyMaul, EquipSlot.Main, 38),
    }, Job.Whm, ClubSkill);
    // Declared AFTER GearTable: static initializers run in source order.
    static readonly HashSet<ushort> Keep = GearRoutines.KeepSet(GearTable, 1126, 1127,
        // Rare/EX quest items are still droppable — never sell/drop them on solo vendor trips either.
        QuestDefs.WildRabbitTail, QuestDefs.CupOfDhalmelSaliva, QuestDefs.BloodyRobe);

    async Task Equip(CancellationToken ct)
    {
        var (n, total) = await GearRoutines.EquipByLevel(gear, p, GearTable, ct);
        Log.Info($"[whm] equipped {n}/{total} (lvl {p.World.MainJobLevel}, club skill {gear.SkillLevel(ClubSkill)})");
    }

    // Pull with the Dia line from range (also a DoT) — the shared selector-driven spell pull.
    Task Pull(uint mobId, CancellationToken ct) => MagicRoutines.SpellPull(magic, p, SpellLine.Dia, mobId, ct, range: 20f, tag: "whm");

    // After a kill (mob dead -> no cast interruption), Cure self up toward full FAST instead of slow /heal
    // regen. The shared EmergencyCure picks the best affordable tier; stop if MP gets low.
    async Task PostKillHeal(CancellationToken ct)
    {
        for (int i = 0; i < 4 && !ct.IsCancellationRequested; i++)
            if (!await MagicRoutines.EmergencyCure(magic, p, ct, hppBelow: 85, minMpp: 20, tag: "whm")) break;
    }

    // Self-Cure when getting low. Trigger at 60% (not 40%): a cast takes ~2.5s and ANY hit during it can
    // interrupt the spell, so curing only at critical HP means it's usually interrupted and we die anyway.
    Task<bool> EmergencyHeal(CancellationToken ct) => MagicRoutines.EmergencyCure(magic, p, ct, hppBelow: 60, tag: "whm");
}
