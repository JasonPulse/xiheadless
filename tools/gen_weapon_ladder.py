#!/usr/bin/env python3
# Regenerates Game/Generated/WeaponLadder.cs from the LSB server's item_equipment / item_weapon / item_basic
# SQL (READ-ONLY reference). For every (job, weapon skill): the AH-buyable NQ weapons that job can wear, levels
# 1-75, kept as a rung only when its damage per delay beats the previous rung by RungGain. Brains merge the
# ladder into their gear table (GearRoutines.WithWeaponLadder); the existing AH buy pass then picks the best
# wearable tier the bot can afford. Hand-written tables stopped at lv12-27 while the fleet reached 30-47
# (Nutha, SAM 34 on a lv12 Uchigatana +1: 16 kills, 101 deaths in a week, user 2026-12-31).
# Usage: python3 tools/gen_weapon_ladder.py [path-to-xiserver/sql]
import re, sys, os
sql = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/Code/Lua/Personal/xiserver/sql')
RungGain = 1.10                 # a new rung must hit >= 10% harder per delay than the last one
MaxLevel = 75
MeleeSkills = range(1, 13)      # H2H .. Staff
RangedSkills = (25, 26)         # Archery, Marksmanship
SlotMain, SlotRange = 0x01, 0x04

consts, basic = {}, {}
for line in open(os.path.join(sql, 'item_basic.sql'), errors='replace'):
    m = re.match(r"SET @(\w+)\s*=\s*(\d+);", line)
    if m: consts[m.group(1)] = int(m.group(2)); continue
    m = re.search(r"VALUES \((\d+),\d+,'([^']*)','[^']*',[@\w]+,\d+,(\d+),@?(\w+),(\d+)\)", line)
    if not m: continue
    ah = consts.get(m.group(4), int(m.group(4)) if m.group(4).isdigit() else None)
    basic[int(m.group(1))] = (ah, int(m.group(3)), int(m.group(5)))

equip = {}
for line in open(os.path.join(sql, 'item_equipment.sql'), errors='replace'):
    m = re.search(r"VALUES \((\d+),'([^']*)',(\d+),(\d+),(\d+),\d+,\d+,\d+,(\d+),", line)
    if m: equip[int(m.group(1))] = (m.group(2), int(m.group(3)), int(m.group(4)), int(m.group(5)), int(m.group(6)))

weapons = []   # (skill, level, dps, item, name, jobs, slot, sell)
for line in open(os.path.join(sql, 'item_weapon.sql'), errors='replace'):
    m = re.search(r"VALUES \((.*)\);", line)
    if not m: continue
    f = [x.strip().strip("'") for x in m.group(1).split(',')]
    item, skill, delay, dmg = int(f[0]), int(f[2]), int(f[9]), int(f[10])
    if item not in equip or item not in basic or delay <= 0 or dmg <= 0: continue
    name, lvl, ilvl, jobs, slot = equip[item]
    ah, flags, sell = basic[item]
    if ilvl or not 1 <= lvl <= MaxLevel: continue
    if ah == 0 or flags & 0x4040: continue           # the AH can never hold it (same rule as NoAuction)
    if re.search(r"\+\d$", name): continue           # NQ only: the HQ tiers are rarely listed
    if sell == 0: continue                           # NPC-unsellable = a special drop, priced off-book on the AH
    weapons.append((skill, lvl, dmg / delay, item, name, jobs, slot, sell))

ladders = {}
for job in range(1, 23):
    bit = 1 << (job - 1)
    for skill in list(MeleeSkills) + list(RangedSkills):
        want = SlotRange if skill in RangedSkills else SlotMain
        cands = sorted((w for w in weapons if w[0] == skill and w[5] & bit and w[6] & want),
                       key=lambda w: (w[1], -w[2]))
        rungs, best = [], 0.0
        for w in cands:
            if w[2] >= best * RungGain:
                rungs.append(w); best = w[2]
        if rungs: ladders[(job, skill)] = (rungs, 'Ranged' if want == SlotRange else 'Main')

dst = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Game', 'Generated', 'WeaponLadder.cs')
with open(dst, 'w') as f:
    f.write("namespace XiHeadless.Game;\n\n")
    f.write("/// GENERATED from xiserver sql/item_equipment + item_weapon + item_basic by tools/gen_weapon_ladder.py. Do not hand-edit.\n")
    f.write("/// Per (job, weapon skill): AH-buyable NQ weapons the job can wear, lv1-75, each rung >= 10% more damage per delay.\n")
    f.write("public static class WeaponLadder\n{\n")
    f.write("    static readonly Dictionary<(byte job, byte skill), (ushort item, byte slot, byte lvl)[]> All = new()\n    {\n")
    for (job, skill), (rungs, slot) in sorted(ladders.items()):
        f.write(f"        [({job}, {skill})] = new (ushort, byte, byte)[]\n        {{\n")
        for w in rungs:
            f.write(f"            ({w[3]}, EquipSlot.{slot}, {w[1]}),   // {w[4]} dmg/delay {w[2]*1000:.0f}, npc {w[7]}g\n")
        f.write("        },\n")
    f.write("    };\n\n")
    f.write("    /// The ladder for `job` fighting with `skill` (LSB skill ids), lowest rung first; empty when none.\n")
    f.write("    public static (ushort item, byte slot, byte lvl)[] For(byte job, byte skill) =>\n")
    f.write("        All.TryGetValue((job, skill), out var l) ? l : Array.Empty<(ushort, byte, byte)>();\n}\n")
print(f"wrote {len(ladders)} ladders -> {dst}")
