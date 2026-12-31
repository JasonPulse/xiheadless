#!/usr/bin/env python3
# Regenerates Game/Generated/SpellTimes.cs from the LSB server's spell_list.sql (READ-ONLY reference):
# each spell's MP cost and base recast, so IMagic.Ready can skip a spell still on recast (and know the MP of
# spells the older Spells.Info table never covered, e.g. all blue magic), plus cast time for post-cast waits.
# Usage: python3 tools/gen_spell_times.py [path-to-spell_list.sql]
import re, sys, os
sql = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/Code/Lua/Personal/xiserver/sql/spell_list.sql')
rows = []
for line in open(sql, errors='replace'):
    m = re.match(r"INSERT INTO `spell_list` VALUES \((.*)\);", line)
    if not m: continue
    f = m.group(1).split(',')
    sid, mp, cast, recast = int(f[0]), int(f[9]), int(f[10]), int(f[11])
    if mp or recast: rows.append((sid, mp, cast, recast))
dst = os.path.join(os.path.dirname(__file__), '..', 'Game', 'Generated', 'SpellTimes.cs')
with open(dst, 'w') as out:
    out.write("namespace XiHeadless.Game;\n\n")
    out.write("/// GENERATED from xiserver sql/spell_list.sql by tools/gen_spell_times.py, do not hand-edit.\n")
    out.write("/// Per spell id: MP cost, base cast time and base recast in ms (before Fast Cast / haste).\n")
    out.write("public static class SpellTimes\n{\n")
    out.write("    public static readonly Dictionary<ushort, (ushort mp, ushort castMs, uint recastMs)> All = new()\n    {\n")
    for sid, mp, cast, recast in sorted(rows):
        out.write(f"        [{sid}] = ({mp}, {cast}, {recast}),\n")
    out.write("    };\n\n")
    out.write("    /// How long to hold after sending `spell` before the next action: its cast time plus a second for the\n")
    out.write("    /// finish animation. A fixed wait shorter than the cast sent the next spell mid-cast, and the server refused it.\n")
    out.write("    public static int WaitMs(Spell spell) => All.TryGetValue((ushort)spell, out var t) ? t.castMs + 1000 : 3000;\n")
    out.write("}\n")
print(f"wrote {len(rows)} spells -> {dst}")
