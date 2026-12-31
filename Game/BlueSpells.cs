namespace XiHeadless.Game;

/// BLU spell progression. On this server blue magic is GM-GRANTED via !addspell (the same mechanism as SMN
/// avatars — bots can't farm the retail learn-by-being-hit), then equipped with IMagic.SetBlueSpell before it
/// can be cast. GRANT CADENCE = the spell's NATURAL learn level, read from SpellLevels (job BLU): a bot never
/// holds a spell before it has leveled to where it would be fighting the mobs that teach it (user 2026-08-31).
/// BluBrain requests each at its gate level via GmGrant.RequestSpell and SetBlueSpells it; the BLU kit
/// (JobKits) casts the strongest READY set spell, Pollen to self-heal.
public static class BlueSpells
{
    // The spells a BLU is GM-granted, in learn order (a damage-first leveling kit plus Pollen, the self-heal).
    // Grant level is NOT stored here: it comes from SpellLevels.For(spell, Blu) so it always matches the
    // server's own learn level.
    public static readonly Spell[] Learn =
    {
        Spell.FootKick, Spell.Pollen, Spell.SproutSmack, Spell.WildOats, Spell.MetallicBody, Spell.Cocoon,
        Spell.Queasyshroom, Spell.HeadButt, Spell.Bludgeon, Spell.CursedSphere, Spell.BloodDrain,
        Spell.ClawCyclone, Spell.Screwdriver, Spell.BombToss, Spell.GrandSlam, Spell.Uppercut,
    };

    // Set points per spell (server blue_spell_list.set_points).
    static readonly Dictionary<Spell, byte> Points = new()
    {
        [Spell.FootKick] = 2, [Spell.Pollen] = 1, [Spell.SproutSmack] = 2, [Spell.WildOats] = 3,
        [Spell.MetallicBody] = 1, [Spell.Cocoon] = 1, [Spell.Queasyshroom] = 2, [Spell.HeadButt] = 3,
        [Spell.Bludgeon] = 2, [Spell.CursedSphere] = 2, [Spell.BloodDrain] = 2, [Spell.ClawCyclone] = 2,
        [Spell.Screwdriver] = 3, [Spell.BombToss] = 3, [Spell.GrandSlam] = 2, [Spell.Uppercut] = 3,
    };

    // The server's limits for a BLU at `level` (blueutils GetTotalSlots / GetTotalBlueMagicPoints, merits aside).
    // The server enforces only the POINTS when a spell is set; a slot past the level's count is one a real
    // client can't use, so the bot never fills one either.
    public static int Slots(int level) => Math.Clamp((level - 1) / 10 * 2 + 6, 6, 20);
    public static int TotalPoints(int level) => Math.Clamp((level - 1) / 10 * 5 + 10, 0, 55);

    /// The set to equip at `level`, slot order: Pollen first (the kit's self-heal), then damage strongest first,
    /// each only if learned, level-usable, and inside the level's slot count and set points. The old fixed
    /// learn-order set spent the points on lv1-12 spells, so at BLU 35 Screwdriver and Bomb Toss never fit.
    public static Spell[] SetFor(int level, Func<Spell, bool> known)
    {
        var set = new List<Spell>(); int used = 0, slots = Slots(level), points = TotalPoints(level);
        foreach (var sp in DamageByStrength.Prepend(Spell.Pollen))
        {
            if (set.Count >= slots) break;
            if (!known(sp) || SpellLevels.For((ushort)sp, Job.Blu) is not { } lv || lv > level) continue;
            if (used + Points[sp] > points) continue;
            set.Add(sp); used += Points[sp];
        }
        return set.ToArray();
    }

    // Kit cast priority: strongest first (reverse of learn order) so the bot leads with its best READY nuke
    // and falls down the ladder. The utility spells (Pollen heal, Cocoon/MetallicBody buffs) are cast by the
    // kit in their own context, not as damage, so they are NOT in this list.
    public static readonly Spell[] DamageByStrength =
    {
        Spell.Uppercut, Spell.GrandSlam, Spell.BombToss, Spell.Screwdriver, Spell.ClawCyclone,
        Spell.BloodDrain, Spell.CursedSphere, Spell.Bludgeon, Spell.HeadButt, Spell.Queasyshroom,
        Spell.WildOats, Spell.SproutSmack, Spell.FootKick,
    };
}
