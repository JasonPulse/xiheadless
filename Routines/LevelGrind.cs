namespace XiHeadless.Routines;

/// The job-agnostic grind loop — solo leveling AND party farming run THIS one implementation. Gear up
/// (optional AH buy), reach the hunt zone, then loop: pick a target by CON, close, fight (the shared
/// KillRoutine — weapon skills + abilities + clean engagement), rest, roam on. Movement between fights is
/// FREE ROAM (RoamController): committed hops steered by con — no camp anchors, no per-zone geometry.
///
/// Everything job-specific (gear, abilities, con band, rest targets) comes via Config; everything
/// party-specific comes via the optional party hooks (Reunion, PartyDuty, BeforePull, PullLeash,
/// PreferTarget) so a duo farm brain is just a Config, not a forked loop.
public sealed class LevelGrind(
    IPerception p, INavigation nav, ICombat combat, IZoning zoning, IGear gear,
    IAuctionHouse ah, IDelivery delivery, IInventory inv, IShop shop, LevelGrind.Config cfg)
{
    public sealed class Config
    {
        public Nation HomeNation;                 // selects the HuntZones leveling path (path mode)
        public string AhZone = "";                // MISC_AH zone to buy gear in (only used if BuyItems set)
        public ushort[] BuyItems = Array.Empty<ushort>();   // gear to buy from the AH (empty = skip the buy phase)
        public HashSet<ushort> Keep = new();      // items we never sell when freeing bag space
        public (ushort item, byte slot, byte lvl)[]? GearTable;   // set to the brain's leveling gear table -> the sell-keep is level-aware (superseded tiers become sellable on upgrade)
        public Func<IEnumerable<int>>? GearLevels;   // every level the char plays GearTable at (null = the current main level)
        public Func<CancellationToken, Task> Equip = _ => Task.CompletedTask;  // re-run on level-up
        public Func<byte, byte> WepSkillForLevel = _ => 1;  // skill id of the weapon equipped at this level
        public int ConMin = 2, ConMax = 2;        // con band to engage
        public bool Upkeep;                       // Upkeep day (gear + skill-ups): the solo ceiling drops one tier
        // SENTINEL defaults (shared statics, not fresh lambdas): JobLifecycle reference-compares against
        // these to know a brain wired NO kit, and injects the generic JobKits rotation for the job.
        public static readonly Func<uint, int, CancellationToken, Task> NoAbilities = (_, _, _) => Task.CompletedTask;
        public static readonly Func<CancellationToken, Task<bool>> NoHeal = _ => Task.FromResult(false);
        public Func<uint, int, CancellationToken, Task> UseAbilities = NoAbilities;
        public int RestHpTrigger = 50;            // rest after a kill if HP% below this...
        public int RestHpTarget = 75;             // ...up to this HP%
        public int RestMpPct = 0;                 // also recover MP to this % (mages); 0 = HP-only (melee)
        public bool SkipMeleeSkillup = false;     // casters (>lv10) level by CASTING — melee weapon skill never gates their prey (set by JobKits.Apply)
        public bool Ranged = false;               // RNG/COR fight by SHOOTING — the fight loop fires Shoot on cadence (set by JobKits.Apply)
        public ushort AmmoQuiver = 0;             // ranged jobs: buy a 12-stack of THIS quiver/pouch (each opens to 99 arrows)
        public ushort AmmoArrow = 0;              // ...the arrow/bolt/bullet it yields — opened on demand + equipped (AmmoRoutines)
        public ushort ToolStack = 0;              // NIN: a consumable spell reagent (Shihei) bought as a stack in the session-start buy phase, held not equipped
        public int ToolCount = 0;                 // how many of ToolStack to keep on hand
        public bool SellJunkWhenFull = false;     // vendor round-trip when the bag fills (off: trips cost grind time)
        public int SellAtItems = 25;
        // In-place bag clearing (inv.SellAllJunk) for farms where drops must keep landing but a vendor trip
        // would strand the party (e.g. the duo in Buburimu). Checked before SellJunkWhenFull; rate-limited.
        public Func<CancellationToken, Task>? OnBagFull;
        public string[] SkipMobNames = CombatRoutines.SleepLockMobs;   // universal hazards only — the sanctioned sleep-lock pair by default
        public Func<CancellationToken, Task> OnSetup = _ => Task.CompletedTask;     // one-time, after zone-in
        public static readonly Func<uint, CancellationToken, Task> NoPull = (_, _) => Task.CompletedTask;
        public Func<uint, CancellationToken, Task> Pull = NoPull;   // ranged opener (WHM Dia, DRK Bio)
        public Func<CancellationToken, Task<bool>> EmergencyHeal = NoHeal;
        public Func<CancellationToken, Task> PostKillHeal = _ => Task.CompletedTask;
        public Func<uint, CancellationToken, Task<bool>>? LedgePull;   // ranged hate yank for ledge mobs (WAR Provoke)
        // Pet jobs: get the pet out BEFORE a pull, never mid-fight (BST charm). Arg = how far it may walk for one
        // (0 = only what's in reach: a party member holding camp). True = it acted (charmed, or a resisted charm
        // put that mob on us), so the caller re-loops.
        public Func<float, CancellationToken, Task<bool>>? PetUp;

        // ---- FIXED-ZONE mode (party item farms): grind THIS zone instead of the nation's leveling path.
        // Zone ENTRY is owned by Reunion when set (the duo crosses together); never a solo march.
        public string FixedZone = "";
        public ushort FixedZoneId;

        // ---- Party hooks (all optional; defaults = solo behavior unchanged) ----
        public Reunion? Reunion;                                    // split/reunite owner, polled at loop top
        public Func<CancellationToken, Task<bool>>? PartyDuty;      // pre-target duty (peel a mob off the healer); true = acted, re-loop
        public Func<CancellationToken, Task<bool>>? BeforePull;     // tether/ready-check right before engaging; false = abort this pull
        public float PullLeash = 0f;                                // >0: only select targets within this range (don't outrun the healer)
        public Func<(float x, float z)?>? GuardSpot;                // a spot that must also be threat-free before a pull (the healer's position)
        public Func<Entity, bool>? PreferTarget;                    // priority targets (item droppers): engaged first, allowed below
                                                                    // ConMin (we want the DROP), bypasses the NM skip (explicit ask) —
                                                                    // but NEVER the too-tough gate (con > ConMax still skips)
        public float RoamHop = 150f;                                // roam step length (short ~22y in a party so the healer keeps up)
        public string[] SeedNames = Array.Empty<string>();          // dropper names whose spawn clusters seed the roam memory at ANY level
        public Func<string[]>? NeededDroppers;                      // dropper names STILL NEEDED (subset of SeedNames); null = all of SeedNames
        public int CleanPullNeighborCon = 5;                        // reject pulls with a neighbor conning >= this (solo fragile brains: use ConMax)
        public bool CommitDropperTreks = false;                     // opt-in: dropper steers MARCH (no ordinary pulls until arrival)
        public bool PreferredOnly = false;                          // opt-in farm endgame: engage ONLY preferred targets (droppers);
                                                                    // ordinary exp mobs are ignored entirely (forced fights still happen)
        public ushort TravelVia;                                    // opt-in: route hunt-zone returns THROUGH this zone (0 = direct). Which zone line you enter by decides which mobs you spawn next to — a lvl-1 entering West Saruta by the east gate walks the goblin belt; entering from Windurst lands on the bee ground.
        public Func<ushort, CancellationToken, Task>? BeforeHuntTravel; // runs before every return to the hunt zone (arg = its id), e.g. re-home the revive point near it
        public Func<CancellationToken, Task>? RecoveryTravel;       // opt-in: brain OWNS the hunt-zone return (revive far away, cross hostile ground). Called instead of the default travel; must leave the bot IN the hunt zone. For a baby whose home point is unreachable-safely (crystal relocation is unreliable) — e.g. switch to a strong job, walk, switch back.
        public Func<bool>? Done;                                    // optional exit condition (e.g. all farm items collected)
        public Func<CancellationToken, Task>? OnKill;               // after each confirmed kill (e.g. log farm-item tallies)
        public string Tag = "bot";                                  // log prefix

        /// The fight hooks for THIS job's kit: every fight (solo, party, fight-back on a walk) builds them here.
        /// The copies used to be hand-built per caller and drifted: party fights and every walk defense dropped
        /// Ranged, so an RNG never fired a shot on a Party day (Rosia: 0 kills, 93 deaths, 2026-12-20).
        public KillRoutine.Hooks KillHooks() => new()
        {
            UseAbilities = UseAbilities, EmergencyHeal = EmergencyHeal, LedgePull = LedgePull, Ranged = Ranged, Tag = Tag,
        };
    }

    readonly HashSet<uint> _skip = new();
    int _kills, _tooWeak;
    long _lastBagClearMs, _lastSkipClearMs;
    int _noSellFloor = -1;   // bag-fill level proven all-unsellable (Keep gear): don't re-trek to a vendor until drops grow past it — a broke MNK with a 22-Keep bag looped 59x selling 0, never hunting (2026-08-14)
    byte _lastHpp = 100;   // to detect "HP dropped while not engaged" = something aggroed us
    float _trackX, _trackZ; double _walkedSinceFight;   // distance-between-pulls metric (wandering waste, per user)
    long _lastKillMs;                                    // hunger clock: dry spells force a deep trek
    long _lastSkillUpLogMs;                              // throttle for the skill-up-mode log line
    string? _lastSteerTarget;                            // last dropper-seek species — a fruitless repeat yields its turn
    int _dryTreks;                                       // consecutive hunger treks with no kill — escalates trek DISTANCE
    long _campUntilMs;                                   // camp window after a needed-dropper kill (wait out repops)
    bool _hadNeeded;                                     // edge-detect: needed set just went empty -> release stale priority ground
    readonly Dictionary<string, long> _dropperKillMs = new();   // PER-SPECIES dropper-seek clocks. A single shared
                                                         // clock was reset by ANY dropper kill — plentiful Dhalmels
                                                         // fed it forever and the Rarab clusters were never trekked
                                                         // (41 kills, zero Rarab engagements in one overnight log).

    void Log(string m) => XiHeadless.Log.Auto($"[{cfg.Tag}] {m}");

    // Level-aware sell-keep: with a GearTable, superseded gear tiers become sellable so old gear is
    // offloaded on upgrade (else the bag pins every tier -> the stuck-MNK clog). The extras = the non-gear
    // keepables (seals/quest items) so those always survive. No table -> the static cfg.Keep as before.
    System.Collections.Generic.IReadOnlySet<ushort> SellKeep()
    {
        if (cfg.GearTable is not { } t) return cfg.Keep;
        var keepExtras = cfg.Keep.Except(t.Select(g => g.item)).ToArray();
        var keep = new HashSet<ushort>();
        foreach (int lvl in cfg.GearLevels?.Invoke() ?? new[] { (int)p.World.MainJobLevel })
            keep.UnionWith(GearRoutines.KeepForLevel(t, lvl, keepExtras, inv.Has));
        return keep;
    }
    Task<int> SellJunk(CancellationToken c) => ShopRoutines.SellNearby(shop, nav, zoning, inv, p, SellKeep(), c);

    // Last travelling gear trip this process (job, time): a Party day buys before the fleet day, and its solo
    // fallback re-enters RunAsync for the same job minutes later; that second trip to the AH would buy nothing.
    static (byte job, long ms) _lastGearTrip;

    /// The AH gear pass: buy the table's pieces, equip them, stock ammo/tools/travel powders. travel=true rides
    /// to the nearest AH first (grind start). Party days never call it: gear and skill-ups are Upkeep-day work
    /// (user 2026-12-16). travel=false only shops if already standing in an AH town (after a sell trip, with
    /// fresh drop money).
    public async Task BuyGear(bool travel, CancellationToken ct)
    {
        if (cfg.BuyItems.Length == 0) return;
        if (!Game.Zonelines.HasAuctionHouse(zoning.CurrentZone))
        {
            if (!travel) return;
            if (_lastGearTrip.job == p.World.MainJob && Environment.TickCount64 - _lastGearTrip.ms < 30 * 60_000) return;
            string ahTown = Game.Zonelines.NearestAh(zoning.CurrentZone, cfg.AhZone);
            Log($"traveling to {ahTown} for gear");
            await zoning.GoTo(ahTown, ct);
        }
        if (travel) _lastGearTrip = (p.World.MainJob, Environment.TickCount64);
        // GIL RESERVE (user 2026-10-07: a player in their 20s counts as broke yet still has 10,000g+): gear
        // only spends gil ABOVE the reserve, with the exemptions at the budget line below; spell scrolls and
        // consumables are exempt too. Bots used to spend every gil on gear the moment they
        // had it (Raedra: 9,934 -> 94 on one buy pass), leaving the fleet at a few hundred gil.
        long reserve = GilReserve(CharLevel());
        // Scrolls/consumables first, then the wearable tiers BEST FIRST (once one lands, the tiers below it drop
        // out of the keep set and are skipped: buy the best piece listed, never climb every tier), then the
        // future pieces cheapest first.
        int lvlNow = p.World.MainJobLevel;
        var tierOf = (cfg.GearTable ?? Array.Empty<(ushort item, byte slot, byte lvl)>())
            .GroupBy(g => g.item).ToDictionary(g => g.Key, g => (int)g.Min(x => x.lvl));
        var buyOrder = cfg.BuyItems.OrderBy(i => !tierOf.TryGetValue(i, out var l) ? (0, 0) : l <= lvlNow ? (1, -l) : (2, l));
        foreach (var item in buyOrder)
        {
            if (ct.IsCancellationRequested) return;
            // Never re-buy a piece we've outgrown: the level-aware keep (current best + future tiers) is the
            // buy filter too. Raedra sold its leather after the Beetle upgrade and its buy list asked for the
            // leather again the next session (2026-10-16).
            if (cfg.GearTable?.Any(g => g.item == item) == true && !SellKeep().Contains(item)) continue;
            // The reserve guards upgrades and pieces bought ahead. Exempt: a weapon wearable now (the biggest power
            // step) and a wearable piece for a slot we have nothing in. Without the empty-slot exemption every bot
            // under 10k skipped even a 270-gil hairpin, so Gralou and Nekia (WHM 25/26, 145-188 gil) fought naked
            // and died 40+ times a session (2026-12-15). Future weapons now wait on the reserve like future armor.
            var entry = cfg.GearTable?.FirstOrDefault(g => g.item == item) ?? default;
            bool wearableNow = entry.item != 0 && entry.lvl <= lvlNow;
            bool slotEmpty = wearableNow
                && !cfg.GearTable!.Any(g => g.slot == entry.slot && g.lvl <= lvlNow && inv.Has(g.item));
            bool exempt = entry.item == 0 || (wearableNow && (entry.slot == EquipSlot.Main || slotEmpty));
            uint budget = exempt ? uint.MaxValue : (uint)Math.Max(0L, (long)p.World.Gil - reserve);
            await ShopRoutines.BuyItem(ah, p, inv, item, cfg.Keep, SellJunk, ct, budget);
        }
        // Put the new pieces ON now, before anything sells: the funding sale that follows (powders) ran
        // while the old leather was still worn, so the superseded set couldn't be sold.
        await cfg.Equip(ct);
        // Ranged jobs: buy a full 12-stack of quivers (each opens to 99 arrows = ~1,188/session, ~1 bag
        // slot until opened). AmmoRoutines opens them on demand in the loop. Reuses BuyAtLeast (powders).
        if (cfg.AmmoQuiver != 0)
            await ShopRoutines.BuyAtLeast(ah, p, inv, cfg.AmmoQuiver, 12, cfg.Keep, SellJunk, ct);
        // NIN reagent (Shihei) stocked here in the RELIABLE session-start buy, not only the post-sell pass: that
        // fires after a bag-full sell at an AH, which a death-spiralling NIN never reaches, so Utsusemi never
        // came online and it died 36x (Mesae, user 2026-09-16). Same BuyAtLeast path as ammo.
        if (cfg.ToolStack != 0 && cfg.ToolCount > 0)
            await ShopRoutines.BuyAtLeast(ah, p, inv, cfg.ToolStack, cfg.ToolCount, cfg.Keep, SellJunk, ct);
        // Travel stock (powders) only for characters that can't ride yet; a few, within the reserve.
        if (StealthRoutines.NeedsTravelStock(p))
            await StealthRoutines.EnsureStock(ah, p, inv, StealthRoutines.TravelStock, cfg.Keep, SellJunk, ct, reserve);
    }

    public async Task RunAsync(CancellationToken ct)
    {
        await Task.Delay(3000, ct);
        // Gil + inventory stream in over the first few seconds after zone-in; wait for gil before any
        // buy phase or every bid reads 0 ("out of budget") and we buy nothing.
        for (int i = 0; i < 30 && p.World.Gil == 0 && !ct.IsCancellationRequested; i++) await Task.Delay(500, ct);
        Log($"char='{p.World.MyName}' job={p.World.MainJob}/{p.World.SubJob} lvl={p.World.MainJobLevel} gil={p.World.Gil} zone={zoning.CurrentZone}");

        // If we logged in KO'd, homepoint FIRST — otherwise we'd walk the corpse around before the loop's
        // Dead check runs.
        if (combat.Dead)
        {
            Log("logged in KO'd — homepointing to revive before grinding");
            await combat.Homepoint(ct);
            await Task.Delay(5000, ct);
        }

        // Logged in inside the Mog House (zone 0)? Step out — every travel needs a real source zone.
        if (zoning.CurrentZone == 0)
        {
            Log("inside the Mog House (zone 0) — exiting to the city");
            await delivery.ExitMogHouse(ct);
            await Task.Delay(2500, ct);
        }

        await cfg.OnSetup(ct);

        // 1) Gear up from the AH, then carry it to the hunt zone.
        await BuyGear(travel: true, ct);

        // 2) Reach the hunt zone. Path mode travels solo; fixed-zone mode with a Reunion defers entry to the
        //    rally protocol below (the duo crosses TOGETHER — a solo march into a party zone is the old desync).
        bool fixedMode = cfg.FixedZoneId != 0;
        var hunter = fixedMode ? null : new Hunter(nav, p, cfg.HomeNation);
        ushort ZoneNow() => fixedMode ? cfg.FixedZoneId : hunter!.TargetZone();
        string ZoneNowName() => fixedMode ? cfg.FixedZone : hunter!.TargetZoneName();
        if (!fixedMode && zoning.CurrentZone != ZoneNow() && zoning.CurrentZone != 0)
        {
            await zoning.ToZone(ZoneNow(), ct);
            await hunter!.GoToCamp(ct, c => StealthRoutines.PrepareTravel(nav, inv, p, c), zoning.Defend);   // arrival hint only: walk off the sparse zone-in ledge toward mob density
        }
        await cfg.Equip(ct);

        // Free-roam controller: shares its con cache with target selection, steers hops away from known
        // con>=5 mobs and toward in-band prey. This replaces camp anchors entirely. Prey memory persists
        // per zone across sessions (learned at runtime — the anti-hardcoding way to "know the camps").
        var roamCfg = new RoamController.Config
        {
            HopLength = cfg.RoamHop, ConMin = cfg.ConMin, ConMax = SoloConMax(), Tag = cfg.Tag,
            MemoryFile = $"/tmp/xibot_prey_{ZoneNow()}.mem",
            CommitPriorityTreks = cfg.CommitDropperTreks,
            AvoidNames = cfg.SkipMobNames,   // sleep-lock mobs: steer around their aggro radius, don't just skip-target
        };
        var roam = new RoamController(nav, p, combat, roamCfg);

        var killHooks = cfg.KillHooks();

        // Seed the roam memory from GENERATED spawn data for this zone: clusters of mobs in our engage band
        // (mob level ≈ [char-5, char-1] cons ~2-4) plus the brain's droppers at any level. Re-seeded on every
        // level-up as the band shifts — the dynamic, all-zones answer to "where are the camps" with zero
        // hardcoding; live /check cons at engage time still decide every fight.
        void SeedFromSpawnData()
        {
            // Band floors: at lvl 1 the naive [lvl-5, lvl-1] band is EMPTY (no lv<=0 mobs exist), leaving only
            // stale persistent memory to steer — a fresh BLM was led to mid-zone lv10+ camps and found nothing
            // it could legally fight for an hour. [max(1,..), max(2,..)] seeds the gate-side lv1-2 clusters.
            roam.SeedMemory(Game.SpawnClusters.For(ZoneNow(),
                System.Math.Max(1, p.World.MainJobLevel - 5), System.Math.Max(2, p.World.MainJobLevel - 1), cfg.SeedNames));
            if (cfg.SeedNames.Length > 0)
                // Needed droppers only — the raw SeedNames pool trekked a lv23 duo toward Bogy (lv23-25) ground.
                roam.SetPriority(Game.SpawnClusters.ForNames(ZoneNow(), cfg.NeededDroppers?.Invoke() ?? cfg.SeedNames));
        }
        SeedFromSpawnData();

        // Shared safe-rest: step DIRECTLY AWAY from any threat first (never sit where an aggressive wanderer
        // can catch us seated), bail to the fight loop the instant anything is attacking us. Called post-kill
        // AND from the loop top whenever HP is under the rest line (rest used to be post-kill only, so an
        // interrupted rest let the loop chain pulls at 37% HP — that killed the lv4 THF twice).
        async Task RestSafely(CancellationToken c)
        {
            for (int s = 0; s < 3 && !c.IsCancellationRequested; s++)
            {
                if (p.AttackersOn(p.World.MyId) > 0) break;   // being chased — fight now, don't shuffle
                // 40y (was 25y): the deadly window is fight-end-at-low-HP -> seated; patrollers 25-40y out
                // kept wandering in mid-rest and killing the resting bot (three THF deaths, same shape).
                if (await roam.RestThreat(40f, c) is not { } rt) break;
                Log("rest spot unsafe — stepping away before sitting");
                if (!RestRoutines.StepAway(nav, p, rt.X, rt.Z, 30f)) await roam.StepAsync(c);
                for (int t = 0; t < 30 && nav.IsMoving && !c.IsCancellationRequested; t++) await Task.Delay(400, c);
            }
            if (p.AttackersOn(p.World.MyId) > 0) { Log("aggro caught us before resting — fighting first"); return; }
            Log($"resting (HP {p.World.Hpp}% MP {p.World.Mpp}%)");
            nav.Stop();
            if (await combat.Rest(cfg.RestHpTarget, cfg.RestMpPct, null, c)) Log($"rested to HP {p.World.Hpp}% MP {p.World.Mpp}%");
            else Log($"rest interrupted (add on us?) — back to the loop (HP {p.World.Hpp}%)");
        }

        Log($"hunting in {ZoneNowName()} ({ZoneNow()}) — free roam, hop={cfg.RoamHop}y");

        byte lastLevel = p.World.MainJobLevel;
        _trackX = p.World.X; _trackZ = p.World.Z;
        while (!ct.IsCancellationRequested)
        {
            // Distance-between-pulls metric: accumulate actual ground covered each tick. High values between
            // fights = the roam is wandering, not hunting — the number that makes it visible.
            {
                float ddx = p.World.X - _trackX, ddz = p.World.Z - _trackZ;
                _walkedSinceFight += Math.Sqrt(ddx * ddx + ddz * ddz);
                _trackX = p.World.X; _trackZ = p.World.Z;
            }
            if (cfg.Done is { } done && done()) { Log("goal reached — grind complete"); nav.Stop(); return; }

            // Ranged upkeep: keep an arrow stack equipped (open a quiver when low) — between fights, idle here.
            if (cfg.Ranged) await AmmoRoutines.EnsureArrows(inv, gear, p, cfg.AmmoQuiver, cfg.AmmoArrow, cfg.Tag, ct);

            // ANY split (our death, partner dead/zoned, RALLY chat, forced) → the shared reunion protocol.
            if (cfg.Reunion is { } ru && ru.SplitDetected())
            {
                nav.Stop();
                await ru.RunAsync(ct);
                _lastHpp = p.World.Hpp;
                continue;
            }

            if (p.World.MainJobLevel > lastLevel)
            {
                Log($"LEVEL UP -> {p.World.MainJobLevel}, re-equipping");
                roamCfg.ConMax = SoloConMax();   // the solo ceiling drops to Decent Challenge at 20
                lastLevel = p.World.MainJobLevel;
                _skip.Clear();   // re-judge everything by con at the new level
                await cfg.Equip(ct);
                SeedFromSpawnData();   // the engage band moved — newly-viable populations enter the map
            }

            // Dead (KO'd): homepoint to revive (the core handler also drives this), then loop back to travel.
            if (combat.Dead)
            {
                nav.Stop();
                Log("KO'd — returning to home point to revive");
                await combat.Homepoint(ct);
                await Task.Delay(5000, ct);
                continue;
            }

            // Out of the hunt zone (revived / sell trip / advancing legs). With a Reunion the duo must enter
            // TOGETHER — force a rally instead of marching in solo.
            if (zoning.CurrentZone != ZoneNow() && zoning.CurrentZone != 0)
            {
                if (cfg.Reunion is { } ru2) { Log($"out of {ZoneNowName()} — forcing a rally so the duo re-enters together"); ru2.Force(); continue; }
                if (cfg.BeforeHuntTravel is { } bht) await bht(ZoneNow(), ct);
                // RecoveryTravel hook: a fragile bot whose home point is across a hostile zone (baby BLM
                // revives in Mhaura, must cross Buburimu) can't survive the return as its grind job and the
                // crystal home-point relocation proved unreliable. When set, the brain owns the whole return
                // (e.g. switch to a strong job, walk, switch back) and we skip the default travel entirely.
                if (cfg.RecoveryTravel is { } recov)
                {
                    Log($"out of {ZoneNowName()} — delegating return to the brain's RecoveryTravel");
                    await recov(ct);
                    _tooWeak = 0;
                    await cfg.Equip(ct);
                    if (hunter != null && zoning.CurrentZone == ZoneNow()) await hunter.GoToCamp(ct, c => StealthRoutines.PrepareTravel(nav, inv, p, c), zoning.Defend);
                    continue;
                }
                // TravelVia: enter the hunt zone from the SAFE side. This leg goes to the waypoint zone;
                // the loop comes back around and the next leg crosses waypoint -> hunt zone.
                ushort dest = cfg.TravelVia != 0 && zoning.CurrentZone != cfg.TravelVia ? cfg.TravelVia : ZoneNow();
                Log(dest == ZoneNow() ? $"traveling to hunt zone {ZoneNowName()} ({ZoneNow()})"
                                      : $"traveling to hunt zone {ZoneNowName()} via zone {dest} (safe-side entry)");
                // Every leg is protected travel (BotHost's BeforeLeg: ride, else Sneak/Invis standing still at each
                // zone line). Restock the powders first if we're out and the revive town has an AH: a bare crossing
                // from a far home point was a level-1 death loop (revive at Mhaura -> cross Buburimu -> die).
                if (StealthRoutines.NeedsTravelStock(p) && !StealthRoutines.HasPowders(inv) && Game.Zonelines.HasAuctionHouse(zoning.CurrentZone))
                {
                    Log("stealth stock empty — restocking at the local AH before the crossing");
                    await StealthRoutines.EnsureStock(ah, p, inv, StealthRoutines.TravelStock, cfg.Keep, SellJunk, ct, GilReserve(CharLevel()));
                }
                await zoning.ToZone(dest, ct);
                _tooWeak = 0;
                await cfg.Equip(ct);
                if (hunter != null) await hunter.GoToCamp(ct, c => StealthRoutines.PrepareTravel(nav, inv, p, c), zoning.Defend);
                continue;
            }

            // Bag filling with drops: clear IN PLACE when the brain provides a way (party farms mustn't leave
            // the zone), else optionally bank them at a vendor.
            // Only trek/clear when the bag has grown BEYOND a known-unsellable floor — a bag full of Keep gear
            // (nothing sellable) otherwise re-triggers forever, selling 0 each time (the stuck-MNK loop). If a
            // clear frees nothing, record this fill as the floor; new drops (slot count rises past it) re-arm it.
            // SELL IN BATCHES: count what would actually SELL, not every item. The old total-item count was
            // mostly keep-gear, so each new drop re-crossed the line and sent the bot to town to sell ONE
            // item (Griasha: 47 vendor trips in one session, 1-2 items each). Go when a batch has built up,
            // or when the bag is genuinely nearly full (usable size from 0x01C).
            int sellable = inv.CountSellable(SellKeep());
            int free = p.World.InventoryMax > 0 ? p.World.InventoryMax - CountItems() : int.MaxValue;
            bool bagFull = sellable > 0 && CountItems() > _noSellFloor
                && (sellable >= SellBatch || free <= 3 || (p.World.InventoryMax == 0 && CountItems() >= cfg.SellAtItems));
            if (cfg.OnBagFull is { } clearInPlace && bagFull && p.World.NowMs - _lastBagClearMs > 60_000)
            {
                int before = CountItems();
                Log($"bag at {before} items — clearing junk in place to keep room for drops");
                _lastBagClearMs = p.World.NowMs;
                await clearInPlace(ct);
                if (CountItems() >= before) _noSellFloor = before;   // nothing freed -> all Keep, back off
                continue;
            }
            if (cfg.SellJunkWhenFull && bagFull)
            {
                int before = CountItems();
                Log($"bag at {before} items — selling drops at nearest vendor for gil");
                nav.Stop();
                int sold = await SellJunk(ct);
                await BuyGear(travel: false, ct);   // fresh drop money: shop if this vendor town has the AH
                if (sold <= 0) _noSellFloor = before;   // sold nothing -> don't re-trek until real drops arrive
                continue;
            }

            // HUNGER: a dry spell means this ground can't feed us — trek to a deeper seed. Checked at loop
            // top (NOT only when no target is visible): standing in a pocket of findable-but-unkillable
            // con-5s skipped every mob each loop and the old empty-branch check never ticked.
            if (_lastKillMs == 0) _lastKillMs = p.World.NowMs;
            // CAMP a producing dropper ground: a needed-species kill extends the hunger window past the
            // ~5-min repop, so the farm waits for respawns instead of trekking away after clearing 1-2
            // spawns (the whole run managed FIVE Rarab kills because every visit self-evicted at 150s).
            long hungerWindow = p.World.NowMs < _campUntilMs ? 420_000 : 150_000;
            if (p.World.NowMs - _lastKillMs > hungerWindow)
            {
                // ESCALATE after 3 fruitless treks: nearest-first kept shuffling adjacent guarded spots
                // (night-skeleton pocket) — from the 3rd dry trek on, jump to the FARTHEST known ground.
                _dryTreks++;
                // ZONE-RESET after 6: far treks can't escape a DISCONNECTED MESH POCKET (live fleet NIN in
                // S.Gustaberg: every mob 30-50y away "couldn't close", every trek re-rolled inside the same
                // pocket, for an hour). Hop through the nearest zone line — the re-entry point is on-mesh by
                // construction and outside the pocket; the existing wrong-zone handling (RecoveryTravel /
                // Hunter.TargetZone) owns the walk back to the hunt ground.
                if (_dryTreks >= 6 && Game.Zonelines.All.FirstOrDefault(z => z.From == zoning.CurrentZone) is { To: not 0 } exitLine)
                {
                    Log($"still dry after {_dryTreks} treks — zone-resetting via {Game.Zonelines.Name(exitLine.To)} (mesh-pocket escape)");
                    await zoning.ToZone(exitLine.To, ct);
                    _dryTreks = 0;
                    _lastKillMs = p.World.NowMs;
                    continue;
                }
                Log($"hunt is dry here (150s, no kill) — forcing a deep trek{(_dryTreks >= 3 ? " [FAR — escaping fruitless ground]" : "")}");
                roam.ForceTrek(far: _dryTreks >= 3);
                _lastKillMs = p.World.NowMs;
            }
            // DROPPER-SEEK (farms only): good exp ground held the duo for HOURS with zero Rarab kills —
            // the hunger clock never fires while ordinary kills flow. If no PREFERRED-target kill lands
            // within the window, trek onward regardless; the cooldown rotation reaches the dropper clusters.
            string[] neededNow = cfg.SeedNames.Length > 0 ? (cfg.NeededDroppers?.Invoke() ?? cfg.SeedNames) : Array.Empty<string>();
            if (cfg.SeedNames.Length > 0)
            {
                var needed = neededNow;
                // NOTHING farmable right now (e.g. only a NOCTURNAL dropper left, and it's day): clear the
                // stale priority pool — hunger treks otherwise marched between EMPTY day-time Bogy clusters
                // forever (three frozen checks, zero kills). Ordinary hunting resumes below until night.
                if (needed.Length == 0 && _hadNeeded) { Log("no dropper species farmable right now — releasing priority ground until one returns"); roam.SetPriority(Array.Empty<(float, float)>()); }
                _hadNeeded = needed.Length > 0;
                foreach (var n in needed) _dropperKillMs.TryAdd(n, p.World.NowMs);
                var starved = needed.Where(n => p.World.NowMs - _dropperKillMs[n] > 600_000).ToArray();
                if (starved.Length > 0)
                {
                    // Steer toward the NEAREST starved species' ground (user: farm what's close first — no
                    // dying on long marches to the far Rarab camps while cup/robe are still missing; when the
                    // tail is the LAST need, Rarab is the only starved species and the steering aims there).
                    // The trek hunts normally en route — steering, not a forced march.
                    var byDist = starved
                        .OrderBy(n => Game.SpawnClusters.ForNames(ZoneNow(), new[] { n })
                            .Select(c => { float dx = c.x - p.World.X, dz = c.z - p.World.Z; return dx * dx + dz * dz; })
                            .DefaultIfEmpty(float.MaxValue).Min())
                        .ToArray();
                    // ALTERNATE when the same species re-fires without producing a kill: nocturnal Bogy is
                    // empty by day, stays starved, and being nearest it won EVERY steer — the far Rarab
                    // ground never got a turn (livelock). A fruitless steer yields the next pick to #2.
                    var target = byDist[0] == _lastSteerTarget && byDist.Length > 1 ? byDist[1] : byDist[0];
                    _lastSteerTarget = target;
                    Log($"10 min without a kill of: {string.Join("/", starved)} — steering to {target} ground");
                    roam.SetPriority(Game.SpawnClusters.ForNames(ZoneNow(), new[] { target }));
                    roam.ForceTrek();
                    foreach (var n in starved) _dropperKillMs[n] = p.World.NowMs;   // re-arm all for the travel time
                }
            }

            // Party duty (e.g. a mob is beating on the healer — peel it) outranks our own hunting.
            if (cfg.PartyDuty is { } duty && await duty(ct)) { _lastHpp = p.World.Hpp; continue; }

            // Aggro defense: HP dropped while not engaged = something jumped us. You can't run from FFXI
            // hate — fight the ACTUAL attacker (0x028 tracking), falling back to the nearest mob in range.
            bool underAttack = !combat.Dead && p.World.ServerStatus != 1 && p.World.Hpp > 0
                && (p.World.Hpp < _lastHpp || p.AttackersOn(p.World.MyId) > 0);
            _lastHpp = p.World.Hpp;
            long now = p.World.NowMs;

            // NEVER choose a new fight below the rest line. Rest was post-kill only, so an interrupted or
            // skipped rest let the loop chain pulls at 37% HP — a lv4 THF picked a con-2 at 37% and died.
            // Gate on !Engaged && no attackers too: `underAttack` is false while ENGAGED (its ServerStatus!=1
            // guard means "jumped while idle"), so an engaged+hit+low-HP bot fell through here, called
            // RestSafely, which bails instantly ("aggro caught us"), and the loop spun with NO await — 38k
            // times/sec (MNK, 2026-07-29). If we're fighting or being hit, drop to the combat path, not rest.
            if (!underAttack && !combat.Engaged && p.AttackersOn(p.World.MyId) == 0
                && !combat.Dead && p.World.Hpp > 0 && p.World.Hpp < cfg.RestHpTrigger)
            {
                await RestSafely(ct);
                continue;
            }
            // NO post-homepoint weakness on this server (user 2026-07-23): weakness only follows a healer
            // Raise, and no Raise path exists yet. The old 5-min hold here cost Gibra ~50 min over 10 deaths.
            // Low HP after a revive is already handled by the RestHpTrigger gate above.

            Entity? mob;
            bool preferred = false;
            bool NotObject(Entity e) => CombatRoutines.NotObject(e);   // shared: never fight chests/books/???s
            bool LeashOk(Entity e) => cfg.PullLeash <= 0f || p.DistanceTo(e.X, e.Z) <= cfg.PullLeash;
            bool BaseOk(Entity e) => e.IsMob && e.Hpp > 0 && e.Y < 100 && NotObject(e)
                && (p.World.PetIndex == 0 || e.Index != p.World.PetIndex)   // a just-charmed pet still reads as a mob until its flags update
                && !cfg.SkipMobNames.Any(n => e.Name.Contains(n, StringComparison.OrdinalIgnoreCase))
                && !_skip.Contains(e.Id)
                // con=-1 is INVALID (no /check reply — an object, or a mob out of check range/LoS): never a
                // valid target, so drop it from selection and let the loop keep roaming/looking (user rule).
                // Uses the durable con cache (survives the 120s _skip.Clear, clears only on level-up), so a bot
                // among invalid entities enters roam instead of spinning pick->con=-1->skip forever (Laedo/Vosou
                // burned whole 0-kill sessions on this, 2026-08-26).
                && roam.KnownCon(e.Id) != -1
                && (now - e.LastSeenMs) < 20000;
            if (underAttack)
            {
                // The fallback had NO object filter and the WAR "fought" a Treasure_Casket for 15 seconds
                // while the real attacker killed the healer.
                // Even under attack, NEVER engage a sleep-lock mob (Saplin/Mandragora) — fighting back just
                // feeds the sleep→death; a THF died engaging an aggro'd Strolling_Saplin here. Excluding it
                // lets the loop pick a real attacker or fall through to disengage/rest.
                bool NotSleepLock(Entity e) => !cfg.SkipMobNames.Any(n => e.Name.Contains(n, StringComparison.OrdinalIgnoreCase));
                mob = p.Nearest(e => e.IsMob && e.Hpp > 0 && e.Y < 100 && NotSleepLock(e)
                        && p.World.Attackers.TryGetValue(e.Id, out var a) && a.target == p.World.MyId && now - a.ms <= 6000)
                    ?? p.Nearest(e => e.IsMob && e.Hpp > 0 && e.Y < 100 && NotObject(e) && NotSleepLock(e)
                        && (now - e.LastSeenMs) < 10000 && p.DistanceTo(e.X, e.Z) <= 16f);
            }
            else
            {
                // Priority targets first (item droppers — the point of a farm). They may bypass the NM name
                // skip (the brain explicitly asked for this mob) but never the too-tough con gate.
                mob = cfg.PreferTarget is { } pref
                    ? p.Nearest(e => BaseOk(e) && pref(e) && LeashOk(e) && p.DistanceTo(e.X, e.Z) <= 50f)
                    : null;
                preferred = mob is not null;
                // PreferredOnly (farm endgame, user call): ONLY droppers are worth engaging — but when NO
                // needed species is farmable right now (nocturnal-only need during day), ordinary hunting
                // resumes rather than idling. A dropper march is COMMITTED either way.
                if (!preferred && ((cfg.PreferredOnly && neededNow.Length > 0) || roam.OnDropperTrek)) { mob = null; }
                else
                // Con is the SOLE arbiter (BaseOk's con band) — the Quadav and NmNames name-blocks that used
                // to sit here violated the hard rule and are gone (a lost fight recovers via the death path).
                mob ??= p.Nearest(e => BaseOk(e) && LeashOk(e) && p.DistanceTo(e.X, e.Z) <= 50f);
            }

            if (mob is null)
            {
                // Re-judge skipped mobs only PERIODICALLY — clearing on every empty pick instantly resurrected
                // the just-skipped con-5 dropper and the loop thrashed pick→skip→clear→pick forever.
                if (p.World.NowMs - _lastSkipClearMs > 120_000) { _skip.Clear(); _lastSkipClearMs = p.World.NowMs; }
                // STICK TOGETHER while roaming (user rule: never pull OR ADVANCE until the party is good).
                // Without this gate the WAR out-roamed the casting/resting WHM hop by hop until the healer
                // fell out of view range (the dist=166 stale-tether). Same gate as pulls: it walks toward
                // the partner and waits out rests; on timeout it forces a rally and we re-loop.
                // HALT any in-flight trek when the gate fails — a committed long leg otherwise keeps walking
                // through the gate-check latency and leaves a casting healer behind (user-observed).
                if (cfg.BeforePull is { } roamGate && !await roamGate(ct)) { if (nav.IsMoving) nav.Stop(); continue; }
                await roam.StepAsync(ct);   // free roam: steered by con, never parked at a camp
                await Task.Delay(1000, ct);
                continue;
            }
            nav.Stop();

            int fightCon = 4;   // aggro/unknown mobs are treated as a real threat (EvenMatch) for ability decisions
            if (underAttack)
            {
                Log($"UNDER ATTACK (HP {p.World.Hpp}%) — fighting 0x{mob.Id:X} '{mob.Name}' regardless of con");
            }
            else
            {
                fightCon = await roam.ConsiderCached(mob.Id, ct);
                int floor = preferred ? 0 : cfg.ConMin;   // droppers are worth killing below the exp band
                // SKILL-UP MODE (root cause: a lvl-12 RDM with sword 0 — leveled bare-fisted in the broken-
                // equip era — whiffed in-band mobs until adds killed it, 12 deaths/session). When the
                // equipped weapon's skill lags far under level (cap ~= level*3; trigger at < level*2), take
                // EASY PREY like a real player skilling up: accuracy is skill-driven, low cons still give
                // skill-ups, and the mode self-clears as the skill catches the trigger line.
                int wepSkillNow = gear.SkillLevel(CombatRoutines.MeleeSkillInHand(p.World, cfg.WepSkillForLevel, p.World.MainJobLevel));
                if (!preferred && !cfg.SkipMeleeSkillup && wepSkillNow < p.World.MainJobLevel * 2 && p.World.MainJobLevel >= 5)
                {
                    // Mild lag keeps the con-1 floor (Easy Prey = skill-ups AND a trickle of XP). But SEVERE lag,
                    // skill below the character level (a DRK leveled on its WAR sub sits at scythe 4 at lvl 18),
                    // out-cons every mob it could skill on, so con-1 leaves it with nothing to hit: it must take
                    // Too Weak (con-0) to swing at all and grind the skill up. Zero XP, but the skill climbs to
                    // level*2, the mode clears, and normal leveling resumes with a usable weapon (Laedo, DRK 18,
                    // scythe 4: 2560 con-0 skips, 0 kills, 1.2M yalms of roaming, user 2026-09-16).
                    floor = wepSkillNow < p.World.MainJobLevel ? 0 : 1;
                    if (p.World.NowMs - _lastSkillUpLogMs > 120_000)
                    { _lastSkillUpLogMs = p.World.NowMs; Log($"SKILL-UP mode: weapon skill {wepSkillNow} << lvl {p.World.MainJobLevel}*2 — taking easy prey until the blade catches up"); }
                }
                // NOTE: no unarmed con cap — the band is the SAME for everyone (user rule). A con<=1 "prey"
                // cap is an EMPTY band for a fresh char (no mob can be below level 1, so a lvl-1 sees
                // everything at con>=3) — three mages stood targetless a whole session under it. Unhittable
                // INDIVIDUALS are handled downstream (zero-damage kite -> unkillable give-up -> entity skip).
                if (fightCon < floor || fightCon > SoloConMax())
                {
                    Log($"skip 0x{mob.Id:X} '{mob.Name}' con={fightCon} (want {floor}-{SoloConMax()}{(preferred ? ", dropper" : "")})");
                    _skip.Add(mob.Id);
                    // Sustained TOO-WEAK cons = we've out-levelled this zone -> advance a leg (path mode only).
                    if (!preferred && fightCon >= 0 && fightCon < cfg.ConMin)
                    {
                        if (++_tooWeak >= 6 && hunter != null && hunter.ForceAdvance()) { _tooWeak = 0; Log($"mobs too weak — advancing toward {hunter.TargetZoneName()}"); }
                    }
                    else _tooWeak = 0;
                    continue;
                }
                _tooWeak = 0;
                // Clean-pull gate: don't start a fight inside a known con>=5 mob's aggro envelope (add-cascade).
                // Skip the target too (con-based: its NEIGHBOR is too tough — not a failure blacklist; cleared
                // on level-up/empty-view) so Nearest moves on instead of re-picking the same dirty mob forever.
                if (!await roam.CleanPull(mob, cfg.GuardSpot?.Invoke(), ct, cfg.CleanPullNeighborCon)) { _skip.Add(mob.Id); await roam.StepAsync(ct); await Task.Delay(1500, ct); continue; }
                Log($"target 0x{mob.Id:X} '{mob.Name}' con={fightCon}{(preferred ? " [dropper]" : "")} hpp={mob.Hpp} dist={p.DistanceTo(mob.X, mob.Z):F0}");
            }

            // Start every fight near-full: rest first when low (nothing's on us yet; Rest bails if an add is).
            if (!underAttack && (p.World.Hpp < 70 || (cfg.RestMpPct > 0 && p.World.Mpp < cfg.RestMpPct)))
            { nav.Stop(); await combat.Rest(90, cfg.RestMpPct, null, ct); }

            // Party ready-check (tether): never pull until the healer is close + topped. Skipped when we're
            // already being hit — never stand still while beaten.
            if (!underAttack && cfg.BeforePull is { } gate && !await gate(ct)) continue;

            // Pet first (BST): a petless pet job gets its pet before this pull, then re-picks a target.
            if (!underAttack && cfg.PetUp is { } petUp && await petUp(40f, ct)) continue;

            // Ranged opener (WHM Dia, BLM Stone, DRK Bio): walk into casting range FIRST, then cast. The pull
            // only fired when the target already stood within ~18y; the rest were walked into melee unopened,
            // so a BLM pulled 7 of ~100 fights and started each one being clawed (Droben, 2026-12-15).
            if (!underAttack && !ReferenceEquals(cfg.Pull, Config.NoPull))
            {
                if (p.DistanceTo(mob.X, mob.Z) > PullApproach)
                {
                    nav.Follow(mob.Id);
                    for (int i = 0; i < 80 && !ct.IsCancellationRequested; i++)
                    {
                        if (mob.Hpp == 0 || combat.Dead || (p.World.NowMs - mob.LastSeenMs) > 20000
                            || p.DistanceTo(mob.X, mob.Z) <= PullApproach) break;
                        await Task.Delay(250, ct);
                    }
                    nav.Stop();
                }
                await cfg.Pull(mob.Id, ct);
            }

            // Close to melee. Bail if we die en route or lose the target.
            nav.Follow(mob.Id);
            for (int i = 0; i < 80 && !ct.IsCancellationRequested; i++)
            {
                if (mob.Hpp == 0 || combat.Dead || (p.World.NowMs - mob.LastSeenMs) > 20000 || p.DistanceTo(mob.X, mob.Z) <= 2.0f) break;
                await Task.Delay(250, ct);
            }
            if (combat.Dead) continue;
            nav.Stop();
            if (mob.Hpp == 0 || (p.World.NowMs - mob.LastSeenMs) > 20000) { Log("target lost during approach"); continue; }
            float reach = p.DistanceTo(mob.X, mob.Z);
            if (reach > 3.5f) { Log($"couldn't close ({reach:F0}y) — skipping 0x{mob.Id:X}"); _skip.Add(mob.Id); continue; }

            // Fight — the ONE shared kill loop (WS + abilities + ledge handling). Always to the death:
            // you can't outrun hate, and a dropper's roll needs a finished kill.
            Log($"walked {_walkedSinceFight:F0}y since last fight");
            _walkedSinceFight = 0;
            // Droppers fight at con>=3 for ABILITY decisions: Bull_Dhalmel is an NM that cons 2 at WAR 23 but
            // hits far above it — the con-gated kit (Berserk/Mighty Strikes) sat unused while the WAR bled out
            // 46%->0 against its 89%->73%. A farm target is by definition a fight worth the full kit.
            bool killed = await KillRoutine.Fight(combat, p, nav, gear, mob, preferred ? Math.Max(fightCon, 3) : fightCon, killHooks, breakOffHpp: 0, ct);

            if (killed) { _lastKillMs = p.World.NowMs; _dryTreks = 0; }
            else if (mob.Hpp > 0)
            {
                // Fight broke off with the mob alive (KillRoutine's unkillable give-up, or death). Skip THIS
                // entity for a while — entity-id based and periodically cleared, NOT a name list (con rule).
                Log($"fight broke off with '{mob.Name}' alive — skipping 0x{mob.Id:X} for now");
                _skip.Add(mob.Id);
            }
            if (killed)
                foreach (var n in cfg.SeedNames.Where(n => mob.Name.Contains(n, StringComparison.OrdinalIgnoreCase)))
                {
                    _dropperKillMs[n] = p.World.NowMs;   // THIS species is producing here — only its own clock resets
                    // Still needed? CAMP this ground through the repop cycle instead of self-evicting.
                    if ((cfg.NeededDroppers?.Invoke() ?? cfg.SeedNames).Contains(n))
                    {
                        _campUntilMs = p.World.NowMs + 600_000;
                        Log($"'{n}' ground is producing — camping for repops (~10 min)");
                    }
                }
            if (killed && cfg.OnKill is { } onKill) await onKill(ct);
            if (killed && !combat.Dead) await cfg.PostKillHeal(ct);
            if (killed && !combat.Dead && (p.World.Hpp < cfg.RestHpTrigger || (cfg.RestMpPct > 0 && p.World.Mpp < cfg.RestMpPct)))
                await RestSafely(ct);
            // Range the zone instead of camping: relocate to fresh ground every few kills.
            if (killed && (++_kills % 4) == 0) { Log("roaming to fresh hunting ground"); await roam.StepAsync(ct); }
            await Task.Delay(1000, ct);
        }
    }

    // Occupied main-inventory (container 0) slots, gil-slot 0 excluded — drives the "bag full, go sell" trip.
    int CountItems() => inv.CountSlots();
    const int SellBatch = 10;   // sellable items worth one vendor trip

    // SOLO CON CEILING (user 2026-10-16): from about lv20 an Even Match is a losing solo fight without massive gear,
    // so a solo grinder tops out at Decent Challenge there. Server scale (charutils EMobDifficulty): 0 TooWeak,
    // 1 IncrediblyEasyPrey, 2 EasyPrey, 3 DecentChallenge, 4 EvenMatch, 5 Tough. Party pulls use PartyGrind's band.
    // UPKEEP days (user 2026-12-31) are gear and skill-up days, not exp days: one tier easier than a Solo day, so
    // Easy Prey at lv20+ (upkeep bots were picking Decent Challenge skinks in Sauromugue and dying to them).
    const int DecentChallenge = 3;
    int SoloConMax()
    {
        int max = p.World.MainJobLevel >= 20 ? Math.Min(cfg.ConMax, DecentChallenge) : cfg.ConMax;
        return cfg.Upkeep ? Math.Max(cfg.ConMin, max - 1) : max;
    }

    /// The CHARACTER's level for wealth purposes: its highest job, not the job it's playing right now. A SMN 37
    /// levelling its sub as BLM 1 had a reserve of 0 and spent 14,814 -> 4,056 gil (Grobro, week of 2026-10-09).
    const float PullApproach = 15f;   // inside every brain's spell-pull range (SpellPull 18y, WHM Dia 20y)
    int CharLevel() => Math.Max((int)p.World.MainJobLevel, p.World.JobLevels.Values.DefaultIfEmpty(0).Max());

    /// Gil a character keeps in hand rather than spend on armor: ramps 1,000 per level from 10, 10,000 from 20.
    public static long GilReserve(int lvl) => lvl <= 10 ? 0 : Math.Min(10_000L, (lvl - 10) * 1_000L);
}
