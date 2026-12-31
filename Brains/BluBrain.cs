namespace XiHeadless.Brains;

/// BLUE MAGE life path (PldBrain's 3-phase shape — brain = config only):
///   1. Prereq sub: WAR to 30 as MAIN (BLU/WAR per the roster).
///   2. Unlock: "An Empty Vessel" (QuestDefs.Unlock[Blu], Aht Urhgan Whitegate + Aydeewa Subterrane).
///      TODO(BLOCKED): Whitegate is a ToAU boat destination — the zone graph has no overland edge to it,
///      so QuestRunner cannot route there on foot; the phase is coded but will fail at travel until ship
///      routing / teleport support exists. The quest also ends with a per-player RANDOM item trade
///      (Siren's Tear 576 / Valkurm Sunsand 503 / Dangruf Stone 553) the step model can't branch on.
///   3. Seesaw: level BLU main / WAR sub (JobLeveling switches whenever WAR < ceil(BLU/2)).
/// Gear: network-gnomes BLU guide lv1-30 bracket (sword + light DD), ids verified vs the server DB.
public sealed class BluBrain(
    IPerception p, INavigation nav, ICombat combat, IMagic magic, IZoning zoning, IGear gear, IAuctionHouse ah,
    IDelivery delivery, IInventory inv, IShop shop, IJobChange jobs, IQuests quests, ITradeNpc trade, IEvents events, IChat chat, ILifecycle lifecycle, IParty party) : IBrain
{
    const byte SwordSkill = 3;
    const byte GreatAxeSkill = 6;             // WAR prereq/sub phases ride the proven Great Axe kit
    const string AhZone = "Windurst Woods";   // home-nation AH (char is Windurst)

    // Divination-trade candidates (one is assigned at random) — never sell any of them.
    static readonly ushort[] VesselItems = { 576, 503, 553 };

    // Ascending by level so later (better) pieces override earlier ones in the same slot.
    static readonly (ushort item, byte slot, byte lvl)[] Gear = GearRoutines.WithWeaponLadder(new (ushort item, byte slot, byte lvl)[]
    {
        (16610, EquipSlot.Main, 1),    // Wax Sword +1
        (12526, EquipSlot.Head, 1),    // Copper Hairpin +1
        (12568, EquipSlot.Body, 7),    // Leather Vest
        (12696, EquipSlot.Hands, 7),   // Leather Gloves
        (12824, EquipSlot.Legs, 7),    // Leather Trousers
        (15351, EquipSlot.Feet, 7),    // Bounding Boots
        (16625, EquipSlot.Main, 13),   // Scimitar +1
        (12799, EquipSlot.Hands, 14),  // Battle Gloves
        (13522, EquipSlot.Ring1, 14),  // Courage Ring
        (13240, EquipSlot.Waist, 15),  // Warrior's Belt +1
        (13826, EquipSlot.Head, 16),   // Bone Mask +1
        (13716, EquipSlot.Body, 16),   // Bone Harness +1
        (12912, EquipSlot.Legs, 16),   // Bone Subligar +1
        (16621, EquipSlot.Main, 18),   // Flame Sword
        (13061, EquipSlot.Neck, 21),   // Spike Necklace
        (13326, EquipSlot.Ear1, 21),   // Beetle Earring +1
        (14314, EquipSlot.Legs, 21),   // Garrison Hose
        (15224, EquipSlot.Head, 24),   // Empress Hairpin
        (14260, EquipSlot.Legs, 25),   // Republic Subligar
        (13609, EquipSlot.Back, 28),   // Wolf Mantle +1
        (16806, EquipSlot.Main, 30),   // Centurion's Sword
    }, Job.Blu, SwordSkill);

    // Full arc (sub WAR->30, unlock, seesaw BLU/WAR) via the shared JobLifecycle — brain = config only.
    // TODO(BLOCKED): "An Empty Vessel" is in Aht Urhgan Whitegate, a ToAU boat destination with no overland
    // edge in the zone graph — the stealth-trek attempt fails there, so the unlock will fail gracefully
    // (hold + level WAR) until ship routing / teleport support exists. The quest also ends with a per-player
    // RANDOM item trade the step model can't branch on.
    public Task RunAsync(CancellationToken ct)
    {
        _ = RequestBlueSpellsAsLevels(ct);   // non-blocking: GM-grant + set each blue spell at its learn level
        return new JobLifecycle(p, nav, combat, zoning, gear, ah, delivery, inv, shop, jobs, quests, trade, events,
            new JobLifecycle.Config
            {
                MainJob = Job.Blu, SubJob = Job.War, Advanced = true,
                UnlockSteps = QuestDefs.Unlock[Job.Blu],   // "An Empty Vessel"
                StealthUnlock = true, UnlockTrekZone = "Aht_Urhgan_Whitegate", UnlockTrekZoneId = 50,
                GrindCfgFor = GrindCfg, Tag = "blu",
            }, lifecycle: lifecycle, chat: chat, magic: magic, party: party).RunAsync(ct);
    }

    // Blue magic = GM-granted (like SMN avatars) then SET before it's castable. Mirrors SmnBrain's avatar loop:
    // off the combat thread, when the BLU main reaches a spell's NATURAL learn level (SpellLevels, not an
    // arbitrary cadence — never hold a spell before you'd fight the mobs that teach it), request it ONCE via
    // the GM. Whenever the best set for our level changes (a level-up, a grant landing), clear the occupied slots
    // and set it fresh: setting into an occupied slot replaces it, but a spell already set in ANOTHER slot is
    // refused, so a reshuffle without the clear would empty slots. A login whose server set (0x044) already
    // matches sends nothing: every set packet puts the whole set on a 60s recast, and re-applying at each login
    // left Drusho unable to cast through its first fight (2026-12-30).
    async Task RequestBlueSpellsAsLevels(CancellationToken ct)
    {
        var requested = new HashSet<Spell>();
        Spell[]? applied = null;
        int unknownPasses = 0;
        try
        {
            while (!ct.IsCancellationRequested)
            {
                await Task.Delay(30_000, ct);
                if (p.World.MainJob != Job.Blu) continue;   // only the BLU main phase (not the WAR sub/prereq)
                byte lvl = p.World.MainJobLevel;
                foreach (var spell in Game.BlueSpells.Learn)
                    if (Game.SpellLevels.For((ushort)spell, Job.Blu) is { } at && at <= lvl && !magic.Known(spell)
                        && requested.Add(spell))
                        await GmGrant.RequestSpell(p, chat, ((ushort)spell).ToString(), "blu", ct);
                var want = Game.BlueSpells.SetFor(lvl, magic.Known);
                if (applied is not null && want.SequenceEqual(applied)) continue;
                // The server's set arrives in 0x044 at login; give it one pass, then treat every slot as possibly set.
                if (p.World.BlueSet is not { } cur && ++unknownPasses < 2) continue;
                cur = p.World.BlueSet ?? Enumerable.Repeat((ushort)Spell.Pollen, 20).ToArray();
                var wantSlots = want.Select(sp => (ushort)sp).Concat(Enumerable.Repeat((ushort)0, 20 - want.Length));
                bool same = cur.SequenceEqual(wantSlots);
                if (!same)
                {
                    for (byte slot = 0; slot < 20; slot++) if (cur[slot] != 0) magic.SetBlueSpell(cur[slot], slot, set: false);
                    for (byte slot = 0; slot < want.Length; slot++) magic.SetBlueSpell((ushort)want[slot], slot);
                }
                applied = want;
                Log.Info($"[blu] blue set{(same ? " already on the server" : "")} (lvl {lvl}, {want.Length}/{Game.BlueSpells.Slots(lvl)} slots): {string.Join(", ", want)}");
            }
        }
        catch (OperationCanceledException) { }
    }

    LevelGrind.Config GrindCfg(byte job) => new()
    {
        HomeNation = Nation.Windurst,
        AhZone = AhZone,
        BuyItems = GearRoutines.BuyList(Gear).ToArray(),
        GearTable = Gear,
        Keep = GearRoutines.KeepSet(Gear, new ushort[] { 1126, 1127 }.Concat(VesselItems).ToArray()),
        Equip = Equip,
        WepSkillForLevel = _ => job == Job.War ? GreatAxeSkill : SwordSkill,
        ConMin = 1, ConMax = 3,
        CleanPullNeighborCon = 3,
        RestHpTrigger = 70, RestHpTarget = 90,
        RestMpPct = job == Job.Blu ? 40 : 0,     // BLU casts — rest MP back too
        Tag = "blu",
    };

    async Task Equip(CancellationToken ct)
    {
        (byte slot, ushort item)? phase = p.World.MainJob == Job.War ? (EquipSlot.Main, WarBrain.Weapon20) : null;
        var (n, total) = await GearRoutines.EquipByLevel(gear, p, Gear, ct, phase);
        Log.Info($"[blu] equipped {n}/{total} (job {p.World.MainJob} lvl {p.World.MainJobLevel}, sword={gear.SkillLevel(SwordSkill)})");
    }
}
