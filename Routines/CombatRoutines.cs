namespace XiHeadless.Routines;

// ============================================================================
// Reusable combat building blocks. A brain composes these by CALLING them — it
// is not a rule engine and these are not queued actions. Weapon-skill selection
// lives here; the actual kill loop is KillRoutine, driven by LevelGrind.
// ============================================================================

public static class CombatRoutines
{
    /// The SANCTIONED name exclusions (CLAUDE.md): sleep-lock mobs (Dream Flower / Sleepga chain-lock a
    /// low-DPS melee = con-blind certain death). Everything else is judged by CON alone.
    public static readonly string[] SleepLockMobs = { "Saplin", "Mandragora" };

    /// Non-combat objects that pass IsMob (chests, GoV books, maws, ???s) — never valid combat targets.
    /// (Extracted from LevelGrind; QuestRunner.KillWith once fought a Treasure_Casket for 15 seconds.)
    public static bool NotObject(Entity e) => !e.Name.Contains("Manual") && !e.Name.Contains("Maw")
        && !e.Name.Contains("Footprint") && !e.Name.Contains("Casket", StringComparison.OrdinalIgnoreCase)
        && !e.Name.Contains("Hieroglyphics", StringComparison.OrdinalIgnoreCase);

    /// The skill id of the melee weapon actually IN HAND, for the skill-up checks: read off the same server list
    /// (0x0AC is built from the equipped weapon), falling back to the brain's level guess only before the weapon
    /// has any weapon skill (skill under 5). The guess alone drifted from the hand: WAR sub stints read Great Axe
    /// (0) while swinging a scythe at 51, so Laedo (WAR 17) hunted lv1-6 bees for zero XP; Rosia (RNG 34) read
    /// Dagger (0) with an axe at 94 (2026-12-22).
    public static byte MeleeSkillInHand(WorldState w, Func<byte, byte> brainGuess, byte lvl) =>
        Actions.Ws.Values.Where(ws => ws.Type is not (25 or 26) && w.CanUseWs((ushort)ws.Ws))
            .Select(ws => (byte?)ws.Type).FirstOrDefault() ?? brainGuess(lvl);

    /// The server's isValidSelfTargetWeaponskill list (battleutils.cpp): these only target the user.
    static readonly HashSet<WeaponSkill> SelfTargetWs = [WeaponSkill.Starlight, WeaponSkill.Moonlight, WeaponSkill.Dagan, WeaponSkill.Myrkr];

    /// The strongest weapon skill the SERVER says we can use right now (0x0AC: built from the weapon actually
    /// equipped, our skill and job). Not a brain's "which weapon at this level" guess: Mesae (NIN 29, no katana
    /// on) fired Blade: Teki 34x for nothing, and the logout defense always picked the H2H Combo (2026-11-18).
    /// Archery/Marksmanship WS only for a shooter with ammo on. Null until the server lists one.
    /// Self-target weapon skills (MP/HP restores, no damage) are never picked: the server only accepts them on
    /// ourselves, so fired at the mob they fail every time. Laegru (SCH) and Vaeke (GEO) sent Starlight 400+
    /// times a session at full TP and never landed a weapon skill (2026-12-28).
    public static WeaponSkill? BestWeaponSkill(WorldState w, bool ranged)
    {
        bool shoot = ranged && w.Equipped.ContainsKey(EquipSlot.Ammo);
        return Actions.Ws.Values
            .Where(ws => w.CanUseWs((ushort)ws.Ws) && (shoot || ws.Type is not (25 or 26)) && !SelfTargetWs.Contains(ws.Ws))
            .OrderByDescending(ws => ws.SkillLevel)
            .Select(ws => (WeaponSkill?)ws.Ws)
            .FirstOrDefault();
    }
}
