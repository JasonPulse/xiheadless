namespace XiHeadless.Routines;

/// Ranged-ammo upkeep. On this server a QUIVER/POUCH is USABLE and unpacks into ONE 99-stack of arrows
/// (bone_quiver.lua: giveItem{BONE_ARROW,99}); the quiver item itself stacks to 12. So a RNG carries one
/// 12-quiver stack (~1 bag slot) and opens a quiver whenever the equipped arrow runs low — ~1,188 arrows a
/// session (user: ~400/2h) from ~2 slots, instead of a dozen loose stacks. Reused by RNG (arrows) and COR
/// (bullet pouches). Movement/AH stay in their own layers — this only opens + re-equips.
public static class AmmoRoutines
{
    const int RefillBelow = 12;   // open the next quiver when the equipped stack drops under this

    /// Keep arrows in the ammo slot: if we're low AND hold a quiver, USE one (0x037 → +99 arrows); then equip
    /// arrows whenever the ammo slot doesn't hold them. Also does the FIRST unpack (a fresh RNG owns quivers, no loose arrows yet). No-op for
    /// non-ranged configs (quiver/arrow 0) or when out of quivers (the fight loop falls back to melee).
    public static async Task EnsureArrows(IInventory inv, IGear gear, IPerception p,
                                          ushort quiver, ushort arrow, string tag, CancellationToken ct)
    {
        if (quiver == 0 || arrow == 0) return;
        bool opened = false;
        ushort qslot = inv.SlotOf(quiver);
        if (inv.CountOf(arrow) < RefillBelow && qslot != 0)   // low and holding a quiver: unpack the next 99
        {
            Log.Info($"[{tag}] arrows low ({inv.CountOf(arrow)}) — opening a quiver ({inv.CountOf(quiver)} left)");
            inv.UseItem(0, (byte)qslot);                 // unpacks one 99-stack into the bag
            await Task.Delay(1500, ct);                  // let the arrows land before equipping
            opened = true;
        }
        // The AMMO SLOT must hold arrows, not just the bag. When the equipped stack runs out the server empties
        // the slot, and the full stack opened earlier sat unequipped: Rosia (RNG 34) carried 99 Bone Arrows with
        // nothing in the ammo slot, never shot, and meleed with its axe (0 kills, 93 deaths, 2026-12-20).
        if (inv.CountOf(arrow) > 0 && (opened || !AmmoEquipped(p, arrow)))
        {
            if (!opened) Log.Info($"[{tag}] ammo slot empty — equipping arrows ({inv.CountOf(arrow)} in the bag)");
            await gear.EquipItem(arrow, Capabilities.EquipSlot.Ammo, ct);
        }
    }

    // True if the ammo slot holds `arrow` (the equip record points at a main-bag slot still holding that item).
    static bool AmmoEquipped(IPerception p, ushort arrow) =>
        p.World.Equipped.TryGetValue(Capabilities.EquipSlot.Ammo, out var e)
        && p.World.Inventory.TryGetValue((e.container, e.slot), out var id) && id == arrow;
}
