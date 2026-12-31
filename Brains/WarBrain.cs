namespace XiHeadless.Brains;

/// WAR leveling brain. The grind loop lives in the reusable LevelGrind routine; this class only supplies
/// WAR-specific job logic: the gear set (Great Axe + Leather), the weapon-skill the equipped weapon trains,
/// the job abilities to pop, and the con band. Gear guide (network-gnomes WAR guide, lv1-18 bracket).
public sealed class WarBrain(IPerception p, INavigation nav, ICombat combat, IMagic magic, IZoning zoning, IGear gear, IAuctionHouse ah, IDelivery delivery, IInventory inv, IShop shop, IJobChange jobs, IChat chat, ILifecycle lifecycle, IParty party, IEvents events) : IBrain
{
    const Nation HomeNation = Nation.Windurst; // selects the HuntZones leveling path (the bot is a Windurst char)
    const string AhZone = "Windurst Woods";  // where we buy gear (has the AH)
    const byte WepSkill = 6;                  // Great Axe — the WS auto-pick reads this skill
    public const ushort Weapon = 16704;              // Butterfly Axe (Great Axe, lv5)
    public const ushort EarlyWeapon = 16534;         // Onion Sword (lv1) — used until we can wield the axe at lv5
    public const ushort Weapon20 = 16714;            // Neckchopper (Great Axe, lv20 on this server) — the 21/24-bracket weapon

    // Non-weapon gear (item id, slot, level — levels verified against item_equipment.sql; the level lets the
    // sell path offload superseded tiers). The main-hand weapon is chosen by level in Equip() so we never send
    // two main-hand equips in one pass. EquipSet applies each piece; the server ignores any above our level.
    public static readonly (ushort item, byte slot, byte lvl)[] Armor =
    {
        (12440, EquipSlot.Head, 7),   // Leather Bandana (lv7)
        (12568, EquipSlot.Body, 7),   // Leather Vest    (lv7)
        (12696, EquipSlot.Hands, 7),  // Leather Gloves  (lv7)
        (12824, EquipSlot.Legs, 7),   // Leather Trousers(lv7)
        (13081, EquipSlot.Neck, 7),   // Leather Gorget  (lv7)
        (13014, EquipSlot.Feet, 7),   // Leaping Boots   (lv7)
        (17280, EquipSlot.Ranged, 14), // Boomerang       (lv14)
        (13380, EquipSlot.Ear1, 10),   // Hope Earring    (lv10)
        (13194, EquipSlot.Waist, 15),  // Warrior's Belt  (lv15)
        (13522, EquipSlot.Ring1, 14),  // Courage Ring    (lv14)
    };

    // The 21-bracket set (levels VERIFIED against this server's item_equipment.sql — Beetle is lv21 here).
    // Listed after Armor in the equip pass so these replace the lv7 pieces the moment they're wearable.
    public static readonly (ushort item, byte slot, byte lvl)[] Armor21 =
    {
        (12455, EquipSlot.Head, 21),   // Beetle Mask     (lv21)
        (12583, EquipSlot.Body, 21),   // Beetle Harness  (lv21)
        (12711, EquipSlot.Hands, 21),  // Beetle Mittens  (lv21)
        (12835, EquipSlot.Legs, 21),   // Beetle Subligar (lv21)
        (12967, EquipSlot.Feet, 21),   // Beetle Leggings (lv21)
        (13061, EquipSlot.Neck, 21),   // Spike Necklace  (lv21)
    };

    /// The WHOLE WAR set with levels (weapons by level + Armor + Armor21): drives the buy list, the keep set and
    /// the level-aware sell (superseded tiers become sellable). The buy list used to stop at the lv7 leather, so
    /// a WAR 32 never bought the Beetle set or the Neckchopper its own equip pass wears.
    public static readonly (ushort item, byte slot, byte lvl)[] WarGear =
        GearRoutines.WithWeaponLadder(
            new (ushort item, byte slot, byte lvl)[] { (EarlyWeapon, EquipSlot.Main, 1), (Weapon, EquipSlot.Main, 5), (Weapon20, EquipSlot.Main, 20) }
                .Concat(Armor).Concat(Armor21).ToArray(), Job.War, WepSkill);

    // Full arc via the shared JobLifecycle: WAR is a basic job (no unlock) — level it from 1 with a MNK sub
    // kept at half via the seesaw (MNK = hand-to-hand, so the sub needs no extra weapon). The level-gated
    // nursery (West/East Sarutabaruta -> Tahrongi -> nation path) + baby phase + safe recovery come for free.
    public Task RunAsync(CancellationToken ct) =>
        new JobLifecycle(p, nav, combat, zoning, gear, ah, delivery, inv, shop, jobs, null, null, events,
            new JobLifecycle.Config
            {
                MainJob = Job.War, SubJob = Job.Mnk, Advanced = false,
                GrindCfgFor = GrindCfg, Tag = "war",
            }, lifecycle: lifecycle, chat: chat, magic: magic, party: party).RunAsync(ct);

    LevelGrind.Config GrindCfg(byte job)
    {
        // WAR phase pops its kit; the MNK sub phase just melees (hand-to-hand, no abilities).
        Func<uint, int, CancellationToken, Task> abils = job == Job.War ? UseAbilities : (_, _, _) => Task.CompletedTask;
        return new LevelGrind.Config
        {
            HomeNation = HomeNation,
            AhZone = AhZone,
            BuyItems = GearRoutines.BuyList(WarGear).ToArray(),   // cheap-first (ascending by level)
            Keep = GearRoutines.KeepSet(WarGear, 1126, 1127),
            GearTable = WarGear,
            Equip = Equip,
            // WS off the ACTUALLY-equipped weapon's skill: MNK sub = hand-to-hand (1); WAR = Onion Sword
            // (sword, 3) until lv5, then Butterfly Axe (Great Axe, 6) once it's on.
            WepSkillForLevel = lvl => job == Job.Mnk ? (byte)1 : lvl >= 5 ? WepSkill : (byte)3,
            ConMin = 1, ConMax = 4,   // IncrediblyEasy..EvenMatch
            UseAbilities = abils,
            RestHpTrigger = 50, RestHpTarget = 75, RestMpPct = 0,   // no cure on WAR/MNK — HP rest only
            Tag = "war",
        };
    }

    Task Equip(CancellationToken ct) => EquipWarSet(gear, p, ct, "war");

    /// The ONE WAR gear set (level-picked weapon + Armor + Armor21) — static + parameterized so SubjobBrain
    /// equips the SAME set (its old EquipWarSet was a near-verbatim fork of this method).
    public static async Task EquipWarSet(IGear gear, IPerception p, CancellationToken ct, string tag = "war")
    {
        // One main-hand weapon: the best great axe on the WAR ladder we own at this level, else the Onion Sword.
        ushort weapon = GearRoutines.BestOwned(WarGear, EquipSlot.Main, p.World.MainJobLevel, i => gear.HasItem(i)) ?? EarlyWeapon;
        var set = new List<(byte slot, uint item)> { (EquipSlot.Main, weapon) };
        set.AddRange(Armor.Select(g => (g.slot, (uint)g.item)));
        set.AddRange(Armor21.Select(g => (g.slot, (uint)g.item)));   // after Armor: replaces lv7 pieces once wearable
        int n = await gear.EquipSet(set, ct);
        Log.Info($"[{tag}] equipped {n}/{set.Count} (lvl {p.World.MainJobLevel}, wep={weapon} sword={gear.SkillLevel(3)} ga={gear.SkillLevel(6)})");
    }

    // WAR job abilities — reused by the leveling brain (via cfg.UseAbilities) AND the subjob farm's KillTarget,
    // so the WAR fights with its KIT instead of pure auto-attack (the "only ever auto-attacks" bug the user saw).
    // static + ICombat-parameterized so SubjobBrain calls the SAME rotation — no duplicate. combat.UseAbility
    // gates each on job/level/recast, so calling every tick is safe: off-cooldown ones return instantly (no-op),
    // a firing one costs its 600ms GCD. Used STRATEGICALLY by con: the long-recast buffs aren't burned on trash.
    public static async Task UseWarAbilities(ICombat combat, uint mob, int con, int hpp, bool provoke, CancellationToken ct)
    {
        // Provoke (lv5, 30s recast) is HATE management, NOT a damage button — fire it ONLY when asked: at the
        // START of a fight (grab initial hate) or when a mob has switched to the HEALER (yank it back). The
        // caller decides; spamming it every recast (the old bug) wasted GCDs and did nothing once we had hate.
        if (provoke && await combat.UseAbility(Ability.Provoke, mob, ct)) Log.Info("[war] Provoke");  // lv5
        // Offensive buffs (Berserk +att, Aggressor +acc, Warcry party att): only on a real fight —
        // DecentChallenge+ (con >= 3). Trivial mobs don't need them and the 5-min recast is better saved.
        if (con >= 3)
        {
            if (await combat.UseAbility(Ability.Berserk, mob, ct)) Log.Info("[war] Berserk");      // lv15
            if (await combat.UseAbility(Ability.Aggressor, mob, ct)) Log.Info("[war] Aggressor");  // lv45
            if (await combat.UseAbility(Ability.Warcry, mob, ct)) Log.Info("[war] Warcry");        // lv35 (best in a party)
        }
        // Mighty Strikes (2hr, ~1h recast): TRUE emergency only — low HP AND a genuine threat (con >= 3), so
        // it's never wasted on trash or thrown away in a hopeless fight against something we shouldn't fight.
        if (con >= 3 && hpp is > 0 and < 25 && await combat.UseAbility(Ability.MightyStrikes, mob, ct))
            Log.Info("[war] Mighty Strikes (2hr emergency)");
    }

    // LevelGrind callback — delegates to the shared rotation with our live HP. Solo: no healer to protect, so
    // no Provoke (auto-attack damage holds hate fine); the offensive buffs + WS are what matter.
    Task UseAbilities(uint mob, int con, CancellationToken ct) => UseWarAbilities(combat, mob, con, p.World.Hpp, provoke: false, ct);
}
