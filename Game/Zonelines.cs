namespace XiHeadless.Game;

/// One zone-line doorway: walk to (TriggerX,TriggerZ) in the From zone, send 0x5E
/// with RectId, and the server moves you to the To zone. The trigger point is the
/// arrival position of the REVERSE line (where you land in From when coming from To),
/// which is on the navmesh by construction. Values verified from sql/zonelines.sql.
public readonly record struct ZoneLine(uint RectId, ushort From, ushort To, float TriggerX, float TriggerY, float TriggerZ);

/// Whole-world zone-connectivity graph, generated from the server SQL (see ZoneGraph / `gengraph`).
/// BFS finds a multi-hop route; names resolve so a brain can just GoTo("Windurst Woods").
public static class Zonelines
{
    public static readonly ZoneLine[] All = ZoneGraph.Lines;

    const ushort MiscAh = 0x200;       // ZONEMISC MISC_AH bit: zone allows auction-house use
    const ushort MiscMogMenu = 0x20;   // ZONEMISC MISC_MOGMENU: Explorer/Nomad Moogle (job change w/o Mog House)
    const ushort MiscMount = 0x04;     // ZONEMISC MISC_MOUNT: chocobo/mount allowed (outdoor field zones)

    // Canonical name (and a spaces<->underscores, case-insensitive variant) -> zone id.
    static readonly Dictionary<string, ushort> _byName = BuildNames();
    static readonly Dictionary<ushort, (string name, ushort misc)> _info =
        ZoneGraph.Zones.ToDictionary(z => z.id, z => (z.name, z.misc));

    static Dictionary<string, ushort> BuildNames()
    {
        var m = new Dictionary<string, ushort>(StringComparer.OrdinalIgnoreCase);
        foreach (var z in ZoneGraph.Zones) { m[z.name] = z.id; m[z.name.Replace('_', ' ')] = z.id; }
        return m;
    }

    /// Resolve a zone name ("Windurst Woods" or "Windurst_Woods", any case) to its id, or null.
    public static ushort? Resolve(string name) => _byName.TryGetValue(name.Trim(), out var id) ? id : null;
    public static string Name(ushort id) => _info.TryGetValue(id, out var i) ? i.name : id.ToString();
    // Towns whose AH works even though zone_settings lacks MISC_AH (the bit gates the client's /ah MENU,
    // not the packets — Mhaura 0x5428 has no bit yet its AH NPC serves fine; Selbina/Kazham likewise).
    static readonly HashSet<ushort> AhTowns = new() { 248, 249, 250 };
    public static bool HasAuctionHouse(ushort id) => AhTowns.Contains(id) || (_info.TryGetValue(id, out var i) && (i.misc & MiscAh) != 0);
    // True if the zone has an Explorer/Nomad Moogle, so job change works without entering a Mog House.
    public static bool HasMogMenu(ushort id) => _info.TryGetValue(id, out var i) && (i.misc & MiscMogMenu) != 0;

    /// Outdoor field zone where a chocobo can be mounted (server gates the 0x1A Mount on MISC_MOUNT). Towns and
    /// dungeons return false — attempting to mount there is rejected server-side.
    public static bool HasMount(ushort id) => _info.TryGetValue(id, out var i) && (i.misc & MiscMount) != 0;

    static readonly Dictionary<ushort, List<ZoneLine>> _byFrom = Build();

    static Dictionary<ushort, List<ZoneLine>> Build()
    {
        var m = new Dictionary<ushort, List<ZoneLine>>();
        foreach (var z in All)
        {
            if (!m.TryGetValue(z.From, out var list)) m[z.From] = list = new();
            list.Add(z);
        }
        return m;
    }

    /// Zone lines crossed walking from -> to (0 if already there, int.MaxValue if unreachable).
    public static int Hops(ushort from, ushort to) => Route(from, to)?.Count ?? int.MaxValue;

    /// The candidate the fewest zone lines from `from` (0 if none is reachable). Ties keep the earlier candidate.
    public static ushort Nearest(ushort from, IEnumerable<ushort> candidates)
    {
        ushort best = 0; int bestHops = int.MaxValue;
        foreach (var c in candidates)
            if (Hops(from, c) is var h && h < bestHops) { best = c; bestHops = h; }
        return best;
    }

    static readonly ushort[] _ahZones = ZoneGraph.Zones.Select(z => z.id).Where(id => id != 0 && HasAuctionHouse(id)).ToArray();

    /// The AH town for a trip from `from`: `preferred` (the brain's home AH, known safe ground) unless another AH
    /// town is at least 2 zone lines closer. Every AH shares one listing, so a Rolanberry bot shops in Lower Jeuno
    /// (1 zone) instead of riding 5 zones to its nation's AH and back (Leria, 2026-12-01).
    public static string NearestAh(ushort from, string preferred)
    {
        ushort best = Nearest(from, _ahZones);
        if (best == 0 || Resolve(preferred) is { } pref && Hops(from, pref) - Hops(from, best) < 2) return preferred;
        return Name(best);
    }

    /// BFS the zone graph from -> to, returning the sequence of zone-lines to traverse
    /// (each hop walked + zoned in order). Empty if already there; null if unreachable.
    public static List<ZoneLine>? Route(ushort from, ushort to)
    {
        if (from == to) return new();
        var prev = new Dictionary<ushort, ZoneLine>();
        var seen = new HashSet<ushort> { from };
        var q = new Queue<ushort>();
        q.Enqueue(from);
        while (q.Count > 0)
        {
            var cur = q.Dequeue();
            if (!_byFrom.TryGetValue(cur, out var edges)) continue;
            foreach (var e in edges)
            {
                if (!seen.Add(e.To)) continue;
                prev[e.To] = e;
                if (e.To == to)
                {
                    var path = new List<ZoneLine>();
                    for (ushort z = to; z != from; z = prev[z].From) path.Add(prev[z]);
                    path.Reverse();
                    return path;
                }
                q.Enqueue(e.To);
            }
        }
        return null;
    }
}
