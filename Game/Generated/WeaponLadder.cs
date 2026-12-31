namespace XiHeadless.Game;

/// GENERATED from xiserver sql/item_equipment + item_weapon + item_basic by tools/gen_weapon_ladder.py. Do not hand-edit.
/// Per (job, weapon skill): AH-buyable NQ weapons the job can wear, lv1-75, each rung >= 10% more damage per delay.
public static class WeaponLadder
{
    static readonly Dictionary<(byte job, byte skill), (ushort item, byte slot, byte lvl)[]> All = new()
    {
        [(1, 1)] = new (ushort, byte, byte)[]
        {
            (16405, EquipSlot.Main, 1),   // cat_baghnakhs dmg/delay 4, npc 29g
            (16391, EquipSlot.Main, 9),   // brass_knuckles dmg/delay 7, npc 180g
            (16701, EquipSlot.Main, 14),   // strike_baghnakhs dmg/delay 10, npc 690g
            (17500, EquipSlot.Main, 15),   // republic_knuckles dmg/delay 11, npc 316g
            (16411, EquipSlot.Main, 30),   // claws dmg/delay 13, npc 1824g
            (16703, EquipSlot.Main, 32),   // impact_knuckles dmg/delay 14, npc 2668g
            (16393, EquipSlot.Main, 38),   // mythril_knuckles dmg/delay 16, npc 2296g
            (16419, EquipSlot.Main, 48),   // patas dmg/delay 24, npc 4160g
            (16420, EquipSlot.Main, 56),   // bone_patas dmg/delay 28, npc 1250g
            (17490, EquipSlot.Main, 66),   // feral_fangs dmg/delay 33, npc 3770g
        },
        [(1, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16449, EquipSlot.Main, 9),   // brass_dagger dmg/delay 27, npc 186g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16455, EquipSlot.Main, 18),   // baselard dmg/delay 43, npc 798g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (17979, EquipSlot.Main, 34),   // federation_kukri dmg/delay 82, npc 3181g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (18001, EquipSlot.Main, 68),   // harpe dmg/delay 167, npc 4538g
        },
        [(1, 3)] = new (ushort, byte, byte)[]
        {
            (16600, EquipSlot.Main, 1),   // wax_sword dmg/delay 27, npc 67g
            (16551, EquipSlot.Main, 7),   // sapara dmg/delay 38, npc 198g
            (16565, EquipSlot.Main, 9),   // spatha dmg/delay 46, npc 372g
            (16572, EquipSlot.Main, 11),   // bee_spatha dmg/delay 56, npc 705g
            (16621, EquipSlot.Main, 18),   // flame_sword dmg/delay 73, npc 1320g
            (16608, EquipSlot.Main, 27),   // gladiator dmg/delay 81, npc 3785g
            (16812, EquipSlot.Main, 34),   // war_sword dmg/delay 109, npc 4766g
            (16567, EquipSlot.Main, 47),   // knights_sword dmg/delay 129, npc 7750g
            (16810, EquipSlot.Main, 50),   // tct.mag._espadon dmg/delay 148, npc 10030g
            (16577, EquipSlot.Main, 60),   // bastard_sword dmg/delay 163, npc 11785g
            (17719, EquipSlot.Main, 73),   // mensur_epee dmg/delay 210, npc 9562g
        },
        [(1, 4)] = new (ushort, byte, byte)[]
        {
            (16606, EquipSlot.Main, 1),   // rusty_greatsword dmg/delay 31, npc 86g
            (16583, EquipSlot.Main, 10),   // claymore dmg/delay 50, npc 544g
            (16929, EquipSlot.Main, 13),   // burning_claymore dmg/delay 63, npc 979g
            (16589, EquipSlot.Main, 20),   // two-hand._sword dmg/delay 77, npc 2367g
            (16947, EquipSlot.Main, 25),   // federation_sword dmg/delay 86, npc 4067g
            (16936, EquipSlot.Main, 31),   // demonic_sword dmg/delay 96, npc 3978g
            (16639, EquipSlot.Main, 36),   // fine_claymore dmg/delay 109, npc 4686g
            (16590, EquipSlot.Main, 41),   // greatsword dmg/delay 121, npc 6758g
            (19150, EquipSlot.Main, 50),   // cobra_claymore dmg/delay 156, npc 2053g
            (18389, EquipSlot.Main, 70),   // crude_sword dmg/delay 171, npc 12600g
        },
        [(1, 5)] = new (ushort, byte, byte)[]
        {
            (16640, EquipSlot.Main, 1),   // bronze_axe dmg/delay 29, npc 79g
            (16641, EquipSlot.Main, 8),   // brass_axe dmg/delay 43, npc 312g
            (16667, EquipSlot.Main, 11),   // light_axe dmg/delay 54, npc 148g
            (16643, EquipSlot.Main, 20),   // battleaxe dmg/delay 72, npc 1363g
            (17940, EquipSlot.Main, 28),   // military_pick dmg/delay 92, npc 3903g
            (16644, EquipSlot.Main, 37),   // mythril_axe dmg/delay 105, npc 5400g
            (16669, EquipSlot.Main, 40),   // cmb.cst._axe dmg/delay 118, npc 6600g
            (16676, EquipSlot.Main, 48),   // viking_axe dmg/delay 130, npc 8960g
            (16645, EquipSlot.Main, 56),   // darksteel_axe dmg/delay 145, npc 10250g
            (17939, EquipSlot.Main, 70),   // kriegsbeil dmg/delay 174, npc 6000g
        },
        [(1, 6)] = new (ushort, byte, byte)[]
        {
            (16704, EquipSlot.Main, 5),   // butterfly_axe dmg/delay 38, npc 168g
            (16713, EquipSlot.Main, 8),   // hellfire_axe dmg/delay 49, npc 1087g
            (16705, EquipSlot.Main, 12),   // greataxe dmg/delay 60, npc 910g
            (16719, EquipSlot.Main, 16),   // moth_axe dmg/delay 67, npc 1697g
            (16714, EquipSlot.Main, 20),   // neckchopper dmg/delay 80, npc 2385g
            (18212, EquipSlot.Main, 28),   // military_axe dmg/delay 97, npc 3903g
            (16708, EquipSlot.Main, 37),   // horror_voulge dmg/delay 123, npc 2464g
            (16710, EquipSlot.Main, 49),   // gigant_axe dmg/delay 145, npc 11120g
            (16726, EquipSlot.Main, 58),   // forsetis_axe dmg/delay 160, npc 7885g
            (16729, EquipSlot.Main, 69),   // berserkers_axe dmg/delay 188, npc 9381g
        },
        [(1, 7)] = new (ushort, byte, byte)[]
        {
            (16768, EquipSlot.Main, 1),   // bronze_zaghnal dmg/delay 29, npc 86g
            (16780, EquipSlot.Main, 10),   // lgn._scythe dmg/delay 55, npc 601g
            (16783, EquipSlot.Main, 14),   // plantreaper dmg/delay 62, npc 1090g
            (16770, EquipSlot.Main, 20),   // zaghnal dmg/delay 73, npc 2090g
            (16784, EquipSlot.Main, 27),   // frostreaper dmg/delay 88, npc 3566g
            (16785, EquipSlot.Main, 37),   // harvester dmg/delay 110, npc 5886g
            (18051, EquipSlot.Main, 46),   // antlion_sickle dmg/delay 139, npc 5445g
            (16787, EquipSlot.Main, 55),   // demonslicer dmg/delay 154, npc 6510g
            (18066, EquipSlot.Main, 69),   // blackjack dmg/delay 180, npc 8168g
        },
        [(1, 8)] = new (ushort, byte, byte)[]
        {
            (16832, EquipSlot.Main, 1),   // harpoon dmg/delay 20, npc 27g
            (16856, EquipSlot.Main, 4),   // obelisk dmg/delay 33, npc 110g
            (16833, EquipSlot.Main, 7),   // bronze_spear dmg/delay 40, npc 220g
            (16834, EquipSlot.Main, 14),   // brass_spear dmg/delay 63, npc 400g
            (16852, EquipSlot.Main, 18),   // ryl.spr._spear dmg/delay 71, npc 1723g
            (18104, EquipSlot.Main, 20),   // fuscina dmg/delay 78, npc 920g
            (18090, EquipSlot.Main, 28),   // military_spear dmg/delay 96, npc 3990g
            (16836, EquipSlot.Main, 36),   // halberd dmg/delay 106, npc 1350g
            (16867, EquipSlot.Main, 41),   // orc_piercer dmg/delay 121, npc 275g
            (16868, EquipSlot.Main, 47),   // heavy_halberd dmg/delay 134, npc 4431g
            (16869, EquipSlot.Main, 53),   // thundercloud dmg/delay 149, npc 12487g
            (16842, EquipSlot.Main, 65),   // golden_spear dmg/delay 167, npc 5460g
            (18074, EquipSlot.Main, 71),   // iron_ram_lance dmg/delay 192, npc 7070g
        },
        [(1, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17034, EquipSlot.Main, 4),   // bronze_mace dmg/delay 20, npc 47g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17035, EquipSlot.Main, 19),   // mace dmg/delay 47, npc 808g
            (17414, EquipSlot.Main, 24),   // pixie_mace dmg/delay 53, npc 2095g
            (17150, EquipSlot.Main, 30),   // ryl.sqr._mace dmg/delay 62, npc 1356g
            (17449, EquipSlot.Main, 34),   // kingdom_mace dmg/delay 73, npc 1537g
            (17037, EquipSlot.Main, 57),   // darksteel_mace dmg/delay 102, npc 4935g
            (17039, EquipSlot.Main, 67),   // platinum_mace dmg/delay 113, npc 3030g
            (18848, EquipSlot.Main, 71),   // brass_jadagna dmg/delay 132, npc 2358g
        },
        [(1, 12)] = new (ushort, byte, byte)[]
        {
            (17088, EquipSlot.Main, 1),   // ash_staff dmg/delay 14, npc 16g
            (17128, EquipSlot.Main, 10),   // lgn._staff dmg/delay 32, npc 156g
            (17542, EquipSlot.Main, 15),   // republic_staff dmg/delay 39, npc 270g
            (17134, EquipSlot.Main, 27),   // dolphin_staff dmg/delay 44, npc 4004g
            (17533, EquipSlot.Main, 32),   // whale_staff dmg/delay 49, npc 1862g
            (17091, EquipSlot.Main, 39),   // oak_staff dmg/delay 57, npc 1218g
            (17135, EquipSlot.Main, 50),   // walrus_staff dmg/delay 71, npc 7416g
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(1, 25)] = new (ushort, byte, byte)[]
        {
            (17152, EquipSlot.Ranged, 1),   // shortbow dmg/delay 14, npc 11g
            (17160, EquipSlot.Ranged, 5),   // longbow dmg/delay 31, npc 123g
            (17167, EquipSlot.Ranged, 10),   // ryl.arc._longbow dmg/delay 44, npc 433g
            (17198, EquipSlot.Ranged, 15),   // kingdom_bow dmg/delay 51, npc 912g
            (17162, EquipSlot.Ranged, 30),   // great_bow dmg/delay 80, npc 3116g
            (17163, EquipSlot.Ranged, 40),   // battle_bow dmg/delay 100, npc 3600g
            (17164, EquipSlot.Ranged, 50),   // war_bow dmg/delay 120, npc 4080g
            (18728, EquipSlot.Ranged, 71),   // cobra_bow dmg/delay 147, npc 7070g
        },
        [(1, 26)] = new (ushort, byte, byte)[]
        {
            (17216, EquipSlot.Ranged, 1),   // light_crossbow dmg/delay 21, npc 45g
            (17223, EquipSlot.Ranged, 10),   // lgn._crossbow dmg/delay 35, npc 301g
            (17217, EquipSlot.Ranged, 12),   // crossbow dmg/delay 42, npc 471g
            (17211, EquipSlot.Ranged, 20),   // almogavar_bow dmg/delay 52, npc 1000g
            (17230, EquipSlot.Ranged, 25),   // power_crossbow dmg/delay 59, npc 2490g
            (17218, EquipSlot.Ranged, 30),   // zamburak dmg/delay 66, npc 1710g
            (17247, EquipSlot.Ranged, 37),   // rikonodo dmg/delay 83, npc 12000g
            (17219, EquipSlot.Ranged, 50),   // arbalest dmg/delay 101, npc 2550g
            (17236, EquipSlot.Ranged, 54),   // leo_crossbow dmg/delay 116, npc 6235g
            (19208, EquipSlot.Ranged, 74),   // grand_crossbow dmg/delay 132, npc 4374g
        },
        [(2, 1)] = new (ushort, byte, byte)[]
        {
            (16405, EquipSlot.Main, 1),   // cat_baghnakhs dmg/delay 4, npc 29g
            (16391, EquipSlot.Main, 9),   // brass_knuckles dmg/delay 7, npc 180g
            (16701, EquipSlot.Main, 14),   // strike_baghnakhs dmg/delay 10, npc 690g
            (17500, EquipSlot.Main, 15),   // republic_knuckles dmg/delay 11, npc 316g
            (16411, EquipSlot.Main, 30),   // claws dmg/delay 13, npc 1824g
            (16703, EquipSlot.Main, 32),   // impact_knuckles dmg/delay 14, npc 2668g
            (16393, EquipSlot.Main, 38),   // mythril_knuckles dmg/delay 16, npc 2296g
            (18350, EquipSlot.Main, 40),   // tourney_patas dmg/delay 19, npc 2000g
            (16419, EquipSlot.Main, 48),   // patas dmg/delay 24, npc 4160g
            (17472, EquipSlot.Main, 50),   // cross-counters dmg/delay 33, npc 2974g
        },
        [(2, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (17465, EquipSlot.Main, 70),   // mighty_cudgel dmg/delay 104, npc 3166g
            (18856, EquipSlot.Main, 74),   // deae_gratia dmg/delay 117, npc 3346g
        },
        [(2, 12)] = new (ushort, byte, byte)[]
        {
            (17088, EquipSlot.Main, 1),   // ash_staff dmg/delay 14, npc 16g
            (17095, EquipSlot.Main, 5),   // ash_pole dmg/delay 27, npc 105g
            (17128, EquipSlot.Main, 10),   // lgn._staff dmg/delay 32, npc 156g
            (17542, EquipSlot.Main, 15),   // republic_staff dmg/delay 39, npc 270g
            (17096, EquipSlot.Main, 16),   // holly_pole dmg/delay 50, npc 423g
            (17536, EquipSlot.Main, 23),   // federation_pole dmg/delay 63, npc 4263g
            (17097, EquipSlot.Main, 30),   // elm_pole dmg/delay 72, npc 760g
            (17098, EquipSlot.Main, 40),   // oak_pole dmg/delay 92, npc 1560g
            (17524, EquipSlot.Main, 45),   // footmans_staff dmg/delay 105, npc 6674g
            (17106, EquipSlot.Main, 56),   // rockmasher dmg/delay 119, npc 8306g
            (17100, EquipSlot.Main, 65),   // ebony_pole dmg/delay 132, npc 4350g
            (17569, EquipSlot.Main, 72),   // iron-splitter dmg/delay 155, npc 3853g
        },
        [(3, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17034, EquipSlot.Main, 4),   // bronze_mace dmg/delay 20, npc 47g
            (17042, EquipSlot.Main, 5),   // bronze_hammer dmg/delay 25, npc 85g
            (17043, EquipSlot.Main, 12),   // brass_hammer dmg/delay 40, npc 463g
            (17048, EquipSlot.Main, 18),   // decurions_hammer dmg/delay 49, npc 875g
            (17453, EquipSlot.Main, 23),   // republic_hammer dmg/delay 59, npc 1040g
            (17045, EquipSlot.Main, 31),   // maul dmg/delay 68, npc 2280g
            (17080, EquipSlot.Main, 38),   // holy_maul dmg/delay 80, npc 3192g
            (17083, EquipSlot.Main, 47),   // time_hammer dmg/delay 96, npc 4417g
            (17046, EquipSlot.Main, 65),   // darksteel_maul dmg/delay 115, npc 6012g
            (17464, EquipSlot.Main, 70),   // purgatory_mace dmg/delay 127, npc 3166g
        },
        [(3, 12)] = new (ushort, byte, byte)[]
        {
            (17088, EquipSlot.Main, 1),   // ash_staff dmg/delay 14, npc 16g
            (17095, EquipSlot.Main, 5),   // ash_pole dmg/delay 27, npc 105g
            (17128, EquipSlot.Main, 10),   // lgn._staff dmg/delay 32, npc 156g
            (17542, EquipSlot.Main, 15),   // republic_staff dmg/delay 39, npc 270g
            (17096, EquipSlot.Main, 16),   // holly_pole dmg/delay 50, npc 423g
            (17536, EquipSlot.Main, 23),   // federation_pole dmg/delay 63, npc 4263g
            (17097, EquipSlot.Main, 30),   // elm_pole dmg/delay 72, npc 760g
            (17098, EquipSlot.Main, 40),   // oak_pole dmg/delay 92, npc 1560g
            (17524, EquipSlot.Main, 45),   // footmans_staff dmg/delay 105, npc 6674g
            (17106, EquipSlot.Main, 56),   // rockmasher dmg/delay 119, npc 8306g
            (17100, EquipSlot.Main, 65),   // ebony_pole dmg/delay 132, npc 4350g
            (17569, EquipSlot.Main, 72),   // iron-splitter dmg/delay 155, npc 3853g
        },
        [(4, 1)] = new (ushort, byte, byte)[]
        {
            (16408, EquipSlot.Main, 70),   // rune_baghnakhs dmg/delay 24, npc 12000g
        },
        [(4, 2)] = new (ushort, byte, byte)[]
        {
            (16447, EquipSlot.Main, 1),   // rusty_dagger dmg/delay 16, npc 12g
            (16454, EquipSlot.Main, 7),   // blind_dagger dmg/delay 21, npc 100g
            (16449, EquipSlot.Main, 9),   // brass_dagger dmg/delay 27, npc 186g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16455, EquipSlot.Main, 18),   // baselard dmg/delay 43, npc 798g
            (16745, EquipSlot.Main, 20),   // decurions_dagger dmg/delay 56, npc 1142g
            (17975, EquipSlot.Main, 25),   // republic_dagger dmg/delay 71, npc 1700g
            (17973, EquipSlot.Main, 34),   // kingdom_dagger dmg/delay 82, npc 2836g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (16461, EquipSlot.Main, 70),   // adaman_kris dmg/delay 120, npc 4672g
            (16452, EquipSlot.Main, 71),   // misericorde dmg/delay 148, npc 4741g
        },
        [(4, 3)] = new (ushort, byte, byte)[]
        {
            (16512, EquipSlot.Main, 13),   // bilbo dmg/delay 49, npc 699g
            (16629, EquipSlot.Main, 19),   // small_sword dmg/delay 58, npc 1290g
            (16513, EquipSlot.Main, 23),   // tuck dmg/delay 66, npc 2146g
            (16516, EquipSlot.Main, 40),   // jr.msk._tuck dmg/delay 93, npc 4500g
            (16808, EquipSlot.Main, 55),   // wis.wiz._bilbo dmg/delay 124, npc 7710g
            (16515, EquipSlot.Main, 65),   // colichemarde dmg/delay 137, npc 9112g
            (17658, EquipSlot.Main, 68),   // tutelary dmg/delay 155, npc 11143g
        },
        [(4, 5)] = new (ushort, byte, byte)[]
        {
            (16647, EquipSlot.Main, 70),   // rune_axe dmg/delay 163, npc 12000g
        },
        [(4, 6)] = new (ushort, byte, byte)[]
        {
            (18206, EquipSlot.Main, 70),   // rune_chopper dmg/delay 175, npc 12000g
        },
        [(4, 7)] = new (ushort, byte, byte)[]
        {
            (18051, EquipSlot.Main, 46),   // antlion_sickle dmg/delay 139, npc 5445g
            (18054, EquipSlot.Main, 57),   // ivory_sickle dmg/delay 160, npc 5355g
            (18066, EquipSlot.Main, 69),   // blackjack dmg/delay 180, npc 8168g
        },
        [(4, 8)] = new (ushort, byte, byte)[]
        {
            (18084, EquipSlot.Main, 70),   // rune_halberd dmg/delay 172, npc 1200g
        },
        [(4, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17050, EquipSlot.Main, 9),   // willow_wand dmg/delay 23, npc 74g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17462, EquipSlot.Main, 20),   // platoon_mace dmg/delay 47, npc 1022g
            (17141, EquipSlot.Main, 32),   // solid_wand dmg/delay 52, npc 1099g
            (17062, EquipSlot.Main, 43),   // bone_rod dmg/delay 59, npc 1122g
            (17415, EquipSlot.Main, 48),   // shellbuster dmg/delay 68, npc 98g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (17465, EquipSlot.Main, 70),   // mighty_cudgel dmg/delay 104, npc 3166g
            (17467, EquipSlot.Main, 72),   // martial_wand dmg/delay 121, npc 1875g
        },
        [(4, 12)] = new (ushort, byte, byte)[]
        {
            (17088, EquipSlot.Main, 1),   // ash_staff dmg/delay 14, npc 16g
            (17095, EquipSlot.Main, 5),   // ash_pole dmg/delay 27, npc 105g
            (17128, EquipSlot.Main, 10),   // lgn._staff dmg/delay 32, npc 156g
            (17542, EquipSlot.Main, 15),   // republic_staff dmg/delay 39, npc 270g
            (17096, EquipSlot.Main, 16),   // holly_pole dmg/delay 50, npc 423g
            (17536, EquipSlot.Main, 23),   // federation_pole dmg/delay 63, npc 4263g
            (17097, EquipSlot.Main, 30),   // elm_pole dmg/delay 72, npc 760g
            (17098, EquipSlot.Main, 40),   // oak_pole dmg/delay 92, npc 1560g
            (17129, EquipSlot.Main, 50),   // musketeers_pole dmg/delay 115, npc 6800g
            (17100, EquipSlot.Main, 65),   // ebony_pole dmg/delay 132, npc 4350g
            (17575, EquipSlot.Main, 72),   // somnus_signa dmg/delay 154, npc 7500g
        },
        [(4, 25)] = new (ushort, byte, byte)[]
        {
            (17158, EquipSlot.Ranged, 73),   // rune_bow dmg/delay 106, npc 12000g
        },
        [(5, 1)] = new (ushort, byte, byte)[]
        {
            (16405, EquipSlot.Main, 1),   // cat_baghnakhs dmg/delay 4, npc 29g
            (16391, EquipSlot.Main, 9),   // brass_knuckles dmg/delay 7, npc 180g
            (16701, EquipSlot.Main, 14),   // strike_baghnakhs dmg/delay 10, npc 690g
            (17500, EquipSlot.Main, 15),   // republic_knuckles dmg/delay 11, npc 316g
            (16703, EquipSlot.Main, 32),   // impact_knuckles dmg/delay 14, npc 2668g
            (16393, EquipSlot.Main, 38),   // mythril_knuckles dmg/delay 16, npc 2296g
            (16394, EquipSlot.Main, 54),   // dst._knuckles dmg/delay 21, npc 3895g
            (18768, EquipSlot.Main, 58),   // poppet_katars dmg/delay 30, npc 4500g
            (17481, EquipSlot.Main, 75),   // kaiser_knuckles dmg/delay 35, npc 4461g
        },
        [(5, 2)] = new (ushort, byte, byte)[]
        {
            (16447, EquipSlot.Main, 1),   // rusty_dagger dmg/delay 16, npc 12g
            (16486, EquipSlot.Main, 7),   // beestinger dmg/delay 27, npc 100g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16455, EquipSlot.Main, 18),   // baselard dmg/delay 43, npc 798g
            (16745, EquipSlot.Main, 20),   // decurions_dagger dmg/delay 56, npc 1142g
            (17975, EquipSlot.Main, 25),   // republic_dagger dmg/delay 71, npc 1700g
            (17973, EquipSlot.Main, 34),   // kingdom_dagger dmg/delay 82, npc 2836g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (17999, EquipSlot.Main, 70),   // taillefers_dagger dmg/delay 144, npc 6000g
        },
        [(5, 3)] = new (ushort, byte, byte)[]
        {
            (16600, EquipSlot.Main, 1),   // wax_sword dmg/delay 27, npc 67g
            (16530, EquipSlot.Main, 7),   // xiphos dmg/delay 35, npc 168g
            (16565, EquipSlot.Main, 9),   // spatha dmg/delay 46, npc 372g
            (16572, EquipSlot.Main, 11),   // bee_spatha dmg/delay 56, npc 705g
            (16621, EquipSlot.Main, 18),   // flame_sword dmg/delay 73, npc 1320g
            (16608, EquipSlot.Main, 27),   // gladiator dmg/delay 81, npc 3785g
            (17673, EquipSlot.Main, 34),   // republic_sword dmg/delay 99, npc 4408g
            (16533, EquipSlot.Main, 45),   // ancient_sword dmg/delay 110, npc 5997g
            (16567, EquipSlot.Main, 47),   // knights_sword dmg/delay 129, npc 7750g
            (16805, EquipSlot.Main, 55),   // ryl.grd._fleuret dmg/delay 153, npc 7710g
            (17719, EquipSlot.Main, 73),   // mensur_epee dmg/delay 210, npc 9562g
        },
        [(5, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17050, EquipSlot.Main, 9),   // willow_wand dmg/delay 23, npc 74g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17141, EquipSlot.Main, 32),   // solid_wand dmg/delay 52, npc 1099g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17136, EquipSlot.Main, 52),   // sloth_wand dmg/delay 72, npc 4222g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (17073, EquipSlot.Main, 70),   // mistilteinn dmg/delay 102, npc 3166g
            (18856, EquipSlot.Main, 74),   // deae_gratia dmg/delay 117, npc 3346g
        },
        [(5, 12)] = new (ushort, byte, byte)[]
        {
            (17088, EquipSlot.Main, 1),   // ash_staff dmg/delay 14, npc 16g
            (17128, EquipSlot.Main, 10),   // lgn._staff dmg/delay 32, npc 156g
            (17542, EquipSlot.Main, 15),   // republic_staff dmg/delay 39, npc 270g
            (17134, EquipSlot.Main, 27),   // dolphin_staff dmg/delay 44, npc 4004g
            (17533, EquipSlot.Main, 32),   // whale_staff dmg/delay 49, npc 1862g
            (17580, EquipSlot.Main, 33),   // military_pole dmg/delay 77, npc 4894g
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(5, 25)] = new (ushort, byte, byte)[]
        {
            (17152, EquipSlot.Ranged, 1),   // shortbow dmg/delay 14, npc 11g
            (17153, EquipSlot.Ranged, 7),   // self_bow dmg/delay 31, npc 134g
            (17196, EquipSlot.Ranged, 15),   // federation_bow dmg/delay 41, npc 332g
            (17154, EquipSlot.Ranged, 24),   // wrapped_bow dmg/delay 53, npc 1320g
            (17155, EquipSlot.Ranged, 36),   // composite_bow dmg/delay 80, npc 1250g
            (17156, EquipSlot.Ranged, 50),   // kaman dmg/delay 89, npc 2465g
            (17157, EquipSlot.Ranged, 58),   // rapid_bow dmg/delay 103, npc 3609g
            (17204, EquipSlot.Ranged, 70),   // mighty_bow dmg/delay 118, npc 3409g
        },
        [(6, 1)] = new (ushort, byte, byte)[]
        {
            (16405, EquipSlot.Main, 1),   // cat_baghnakhs dmg/delay 4, npc 29g
            (16391, EquipSlot.Main, 9),   // brass_knuckles dmg/delay 7, npc 180g
            (16701, EquipSlot.Main, 14),   // strike_baghnakhs dmg/delay 10, npc 690g
            (17500, EquipSlot.Main, 15),   // republic_knuckles dmg/delay 11, npc 316g
            (16703, EquipSlot.Main, 32),   // impact_knuckles dmg/delay 14, npc 2668g
            (16403, EquipSlot.Main, 38),   // poison_katars dmg/delay 16, npc 2260g
            (17487, EquipSlot.Main, 41),   // corrosive_claws dmg/delay 19, npc 3667g
            (16394, EquipSlot.Main, 54),   // dst._knuckles dmg/delay 21, npc 3895g
            (16404, EquipSlot.Main, 63),   // venom_katars dmg/delay 25, npc 3747g
            (16395, EquipSlot.Main, 71),   // diamond_knuckles dmg/delay 30, npc 4223g
            (17481, EquipSlot.Main, 75),   // kaiser_knuckles dmg/delay 35, npc 4461g
        },
        [(6, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16486, EquipSlot.Main, 7),   // beestinger dmg/delay 27, npc 100g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16455, EquipSlot.Main, 18),   // baselard dmg/delay 43, npc 798g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (17979, EquipSlot.Main, 34),   // federation_kukri dmg/delay 82, npc 3181g
            (16757, EquipSlot.Main, 50),   // corsairs_knife dmg/delay 102, npc 6715g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (18001, EquipSlot.Main, 68),   // harpe dmg/delay 167, npc 4538g
        },
        [(6, 3)] = new (ushort, byte, byte)[]
        {
            (16600, EquipSlot.Main, 1),   // wax_sword dmg/delay 27, npc 67g
            (16551, EquipSlot.Main, 7),   // sapara dmg/delay 38, npc 198g
            (16544, EquipSlot.Main, 10),   // ryl.arc._sword dmg/delay 44, npc 435g
            (16552, EquipSlot.Main, 13),   // scimitar dmg/delay 55, npc 923g
            (16621, EquipSlot.Main, 18),   // flame_sword dmg/delay 73, npc 1320g
            (16608, EquipSlot.Main, 27),   // gladiator dmg/delay 81, npc 3785g
            (17673, EquipSlot.Main, 34),   // republic_sword dmg/delay 99, npc 4408g
            (16807, EquipSlot.Main, 40),   // cmb.cst._scimitar dmg/delay 114, npc 6420g
            (16564, EquipSlot.Main, 47),   // flame_blade dmg/delay 127, npc 7750g
            (16814, EquipSlot.Main, 53),   // crescent_sword dmg/delay 149, npc 10175g
            (16563, EquipSlot.Main, 70),   // rune_blade dmg/delay 165, npc 12000g
        },
        [(6, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (18856, EquipSlot.Main, 74),   // deae_gratia dmg/delay 117, npc 3346g
        },
        [(6, 12)] = new (ushort, byte, byte)[]
        {
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(6, 25)] = new (ushort, byte, byte)[]
        {
            (17152, EquipSlot.Ranged, 1),   // shortbow dmg/delay 14, npc 11g
            (17153, EquipSlot.Ranged, 7),   // self_bow dmg/delay 31, npc 134g
            (17196, EquipSlot.Ranged, 15),   // federation_bow dmg/delay 41, npc 332g
            (17154, EquipSlot.Ranged, 24),   // wrapped_bow dmg/delay 53, npc 1320g
            (17155, EquipSlot.Ranged, 36),   // composite_bow dmg/delay 80, npc 1250g
            (17156, EquipSlot.Ranged, 50),   // kaman dmg/delay 89, npc 2465g
            (17157, EquipSlot.Ranged, 58),   // rapid_bow dmg/delay 103, npc 3609g
            (17204, EquipSlot.Ranged, 70),   // mighty_bow dmg/delay 118, npc 3409g
        },
        [(6, 26)] = new (ushort, byte, byte)[]
        {
            (19224, EquipSlot.Ranged, 6),   // musketoon dmg/delay 15, npc 100g
            (17223, EquipSlot.Ranged, 10),   // lgn._crossbow dmg/delay 35, npc 301g
            (17217, EquipSlot.Ranged, 12),   // crossbow dmg/delay 42, npc 471g
            (17211, EquipSlot.Ranged, 20),   // almogavar_bow dmg/delay 52, npc 1000g
            (17230, EquipSlot.Ranged, 25),   // power_crossbow dmg/delay 59, npc 2490g
            (17218, EquipSlot.Ranged, 30),   // zamburak dmg/delay 66, npc 1710g
            (17247, EquipSlot.Ranged, 37),   // rikonodo dmg/delay 83, npc 12000g
            (17219, EquipSlot.Ranged, 50),   // arbalest dmg/delay 101, npc 2550g
            (17236, EquipSlot.Ranged, 54),   // leo_crossbow dmg/delay 116, npc 6235g
            (17246, EquipSlot.Ranged, 71),   // ziskas_crossbow dmg/delay 130, npc 4197g
        },
        [(7, 1)] = new (ushort, byte, byte)[]
        {
            (16385, EquipSlot.Main, 1),   // cesti dmg/delay 2, npc 24g
            (16390, EquipSlot.Main, 5),   // bronze_knuckles dmg/delay 3, npc 61g
            (16391, EquipSlot.Main, 9),   // brass_knuckles dmg/delay 7, npc 180g
            (17500, EquipSlot.Main, 15),   // republic_knuckles dmg/delay 11, npc 316g
            (16703, EquipSlot.Main, 32),   // impact_knuckles dmg/delay 14, npc 2668g
            (16393, EquipSlot.Main, 38),   // mythril_knuckles dmg/delay 16, npc 2296g
            (16394, EquipSlot.Main, 54),   // dst._knuckles dmg/delay 21, npc 3895g
            (16395, EquipSlot.Main, 71),   // diamond_knuckles dmg/delay 30, npc 4223g
            (17481, EquipSlot.Main, 75),   // kaiser_knuckles dmg/delay 35, npc 4461g
        },
        [(7, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16449, EquipSlot.Main, 9),   // brass_dagger dmg/delay 27, npc 186g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16455, EquipSlot.Main, 18),   // baselard dmg/delay 43, npc 798g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (17973, EquipSlot.Main, 34),   // kingdom_dagger dmg/delay 82, npc 2836g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (17628, EquipSlot.Main, 70),   // behemoth_knife dmg/delay 147, npc 4800g
            (18031, EquipSlot.Main, 72),   // amir_jambiya dmg/delay 175, npc 4805g
        },
        [(7, 3)] = new (ushort, byte, byte)[]
        {
            (16600, EquipSlot.Main, 1),   // wax_sword dmg/delay 27, npc 67g
            (16530, EquipSlot.Main, 7),   // xiphos dmg/delay 35, npc 168g
            (16565, EquipSlot.Main, 9),   // spatha dmg/delay 46, npc 372g
            (16572, EquipSlot.Main, 11),   // bee_spatha dmg/delay 56, npc 705g
            (16621, EquipSlot.Main, 18),   // flame_sword dmg/delay 73, npc 1320g
            (16608, EquipSlot.Main, 27),   // gladiator dmg/delay 81, npc 3785g
            (16812, EquipSlot.Main, 34),   // war_sword dmg/delay 109, npc 4766g
            (16567, EquipSlot.Main, 47),   // knights_sword dmg/delay 129, npc 7750g
            (16810, EquipSlot.Main, 50),   // tct.mag._espadon dmg/delay 148, npc 10030g
            (16577, EquipSlot.Main, 60),   // bastard_sword dmg/delay 163, npc 11785g
            (17719, EquipSlot.Main, 73),   // mensur_epee dmg/delay 210, npc 9562g
        },
        [(7, 4)] = new (ushort, byte, byte)[]
        {
            (16606, EquipSlot.Main, 1),   // rusty_greatsword dmg/delay 31, npc 86g
            (16583, EquipSlot.Main, 10),   // claymore dmg/delay 50, npc 544g
            (16929, EquipSlot.Main, 13),   // burning_claymore dmg/delay 63, npc 979g
            (16589, EquipSlot.Main, 20),   // two-hand._sword dmg/delay 77, npc 2367g
            (16947, EquipSlot.Main, 25),   // federation_sword dmg/delay 86, npc 4067g
            (16936, EquipSlot.Main, 31),   // demonic_sword dmg/delay 96, npc 3978g
            (16639, EquipSlot.Main, 36),   // fine_claymore dmg/delay 109, npc 4686g
            (16590, EquipSlot.Main, 41),   // greatsword dmg/delay 121, npc 6758g
            (19150, EquipSlot.Main, 50),   // cobra_claymore dmg/delay 156, npc 2053g
            (18389, EquipSlot.Main, 70),   // crude_sword dmg/delay 171, npc 12600g
        },
        [(7, 8)] = new (ushort, byte, byte)[]
        {
            (16832, EquipSlot.Main, 1),   // harpoon dmg/delay 20, npc 27g
            (16856, EquipSlot.Main, 4),   // obelisk dmg/delay 33, npc 110g
            (16833, EquipSlot.Main, 7),   // bronze_spear dmg/delay 40, npc 220g
            (16834, EquipSlot.Main, 14),   // brass_spear dmg/delay 63, npc 400g
            (16852, EquipSlot.Main, 18),   // ryl.spr._spear dmg/delay 71, npc 1723g
            (18104, EquipSlot.Main, 20),   // fuscina dmg/delay 78, npc 920g
            (18090, EquipSlot.Main, 28),   // military_spear dmg/delay 96, npc 3990g
            (16836, EquipSlot.Main, 36),   // halberd dmg/delay 106, npc 1350g
            (16867, EquipSlot.Main, 41),   // orc_piercer dmg/delay 121, npc 275g
            (16868, EquipSlot.Main, 47),   // heavy_halberd dmg/delay 134, npc 4431g
            (16869, EquipSlot.Main, 53),   // thundercloud dmg/delay 149, npc 12487g
            (16842, EquipSlot.Main, 65),   // golden_spear dmg/delay 167, npc 5460g
            (18074, EquipSlot.Main, 71),   // iron_ram_lance dmg/delay 192, npc 7070g
        },
        [(7, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17034, EquipSlot.Main, 4),   // bronze_mace dmg/delay 20, npc 47g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17035, EquipSlot.Main, 19),   // mace dmg/delay 47, npc 808g
            (17414, EquipSlot.Main, 24),   // pixie_mace dmg/delay 53, npc 2095g
            (17150, EquipSlot.Main, 30),   // ryl.sqr._mace dmg/delay 62, npc 1356g
            (17449, EquipSlot.Main, 34),   // kingdom_mace dmg/delay 73, npc 1537g
            (17037, EquipSlot.Main, 57),   // darksteel_mace dmg/delay 102, npc 4935g
            (17039, EquipSlot.Main, 67),   // platinum_mace dmg/delay 113, npc 3030g
            (18848, EquipSlot.Main, 71),   // brass_jadagna dmg/delay 132, npc 2358g
        },
        [(7, 12)] = new (ushort, byte, byte)[]
        {
            (17424, EquipSlot.Main, 25),   // spiked_club dmg/delay 65, npc 300g
            (17580, EquipSlot.Main, 33),   // military_pole dmg/delay 77, npc 4894g
            (17524, EquipSlot.Main, 45),   // footmans_staff dmg/delay 105, npc 6674g
            (17543, EquipSlot.Main, 60),   // battle_staff dmg/delay 122, npc 679g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
            (17569, EquipSlot.Main, 72),   // iron-splitter dmg/delay 155, npc 3853g
        },
        [(7, 25)] = new (ushort, byte, byte)[]
        {
            (17152, EquipSlot.Ranged, 1),   // shortbow dmg/delay 14, npc 11g
            (17160, EquipSlot.Ranged, 5),   // longbow dmg/delay 31, npc 123g
            (17167, EquipSlot.Ranged, 10),   // ryl.arc._longbow dmg/delay 44, npc 433g
            (17198, EquipSlot.Ranged, 15),   // kingdom_bow dmg/delay 51, npc 912g
            (17162, EquipSlot.Ranged, 30),   // great_bow dmg/delay 80, npc 3116g
            (17163, EquipSlot.Ranged, 40),   // battle_bow dmg/delay 100, npc 3600g
            (17164, EquipSlot.Ranged, 50),   // war_bow dmg/delay 120, npc 4080g
            (18728, EquipSlot.Ranged, 71),   // cobra_bow dmg/delay 147, npc 7070g
        },
        [(8, 1)] = new (ushort, byte, byte)[]
        {
            (16405, EquipSlot.Main, 1),   // cat_baghnakhs dmg/delay 4, npc 29g
            (16391, EquipSlot.Main, 9),   // brass_knuckles dmg/delay 7, npc 180g
            (16701, EquipSlot.Main, 14),   // strike_baghnakhs dmg/delay 10, npc 690g
            (17500, EquipSlot.Main, 15),   // republic_knuckles dmg/delay 11, npc 316g
            (16411, EquipSlot.Main, 30),   // claws dmg/delay 13, npc 1824g
            (16703, EquipSlot.Main, 32),   // impact_knuckles dmg/delay 14, npc 2668g
            (16403, EquipSlot.Main, 38),   // poison_katars dmg/delay 16, npc 2260g
            (17487, EquipSlot.Main, 41),   // corrosive_claws dmg/delay 19, npc 3667g
            (16394, EquipSlot.Main, 54),   // dst._knuckles dmg/delay 21, npc 3895g
            (18768, EquipSlot.Main, 58),   // poppet_katars dmg/delay 30, npc 4500g
            (17481, EquipSlot.Main, 75),   // kaiser_knuckles dmg/delay 35, npc 4461g
        },
        [(8, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16449, EquipSlot.Main, 9),   // brass_dagger dmg/delay 27, npc 186g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (17979, EquipSlot.Main, 34),   // federation_kukri dmg/delay 82, npc 3181g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (17628, EquipSlot.Main, 70),   // behemoth_knife dmg/delay 147, npc 4800g
            (18031, EquipSlot.Main, 72),   // amir_jambiya dmg/delay 175, npc 4805g
        },
        [(8, 3)] = new (ushort, byte, byte)[]
        {
            (16600, EquipSlot.Main, 1),   // wax_sword dmg/delay 27, npc 67g
            (16551, EquipSlot.Main, 7),   // sapara dmg/delay 38, npc 198g
            (16565, EquipSlot.Main, 9),   // spatha dmg/delay 46, npc 372g
            (16572, EquipSlot.Main, 11),   // bee_spatha dmg/delay 56, npc 705g
            (16621, EquipSlot.Main, 18),   // flame_sword dmg/delay 73, npc 1320g
            (16608, EquipSlot.Main, 27),   // gladiator dmg/delay 81, npc 3785g
            (16812, EquipSlot.Main, 34),   // war_sword dmg/delay 109, npc 4766g
            (16567, EquipSlot.Main, 47),   // knights_sword dmg/delay 129, npc 7750g
            (16810, EquipSlot.Main, 50),   // tct.mag._espadon dmg/delay 148, npc 10030g
            (16577, EquipSlot.Main, 60),   // bastard_sword dmg/delay 163, npc 11785g
        },
        [(8, 4)] = new (ushort, byte, byte)[]
        {
            (16606, EquipSlot.Main, 1),   // rusty_greatsword dmg/delay 31, npc 86g
            (16637, EquipSlot.Main, 5),   // deathbringer dmg/delay 43, npc 159g
            (16583, EquipSlot.Main, 10),   // claymore dmg/delay 50, npc 544g
            (16929, EquipSlot.Main, 13),   // burning_claymore dmg/delay 63, npc 979g
            (16589, EquipSlot.Main, 20),   // two-hand._sword dmg/delay 77, npc 2367g
            (16947, EquipSlot.Main, 25),   // federation_sword dmg/delay 86, npc 4067g
            (16936, EquipSlot.Main, 31),   // demonic_sword dmg/delay 96, npc 3978g
            (16639, EquipSlot.Main, 36),   // fine_claymore dmg/delay 109, npc 4686g
            (16590, EquipSlot.Main, 41),   // greatsword dmg/delay 121, npc 6758g
            (19150, EquipSlot.Main, 50),   // cobra_claymore dmg/delay 156, npc 2053g
            (18386, EquipSlot.Main, 70),   // gloom_claymore dmg/delay 171, npc 12600g
        },
        [(8, 5)] = new (ushort, byte, byte)[]
        {
            (16640, EquipSlot.Main, 1),   // bronze_axe dmg/delay 29, npc 79g
            (16641, EquipSlot.Main, 8),   // brass_axe dmg/delay 43, npc 312g
            (16667, EquipSlot.Main, 11),   // light_axe dmg/delay 54, npc 148g
            (16643, EquipSlot.Main, 20),   // battleaxe dmg/delay 72, npc 1363g
            (17940, EquipSlot.Main, 28),   // military_pick dmg/delay 92, npc 3903g
            (16644, EquipSlot.Main, 37),   // mythril_axe dmg/delay 105, npc 5400g
            (16669, EquipSlot.Main, 40),   // cmb.cst._axe dmg/delay 118, npc 6600g
            (16676, EquipSlot.Main, 48),   // viking_axe dmg/delay 130, npc 8960g
            (16645, EquipSlot.Main, 56),   // darksteel_axe dmg/delay 145, npc 10250g
            (17939, EquipSlot.Main, 70),   // kriegsbeil dmg/delay 174, npc 6000g
        },
        [(8, 6)] = new (ushort, byte, byte)[]
        {
            (16704, EquipSlot.Main, 5),   // butterfly_axe dmg/delay 38, npc 168g
            (16713, EquipSlot.Main, 8),   // hellfire_axe dmg/delay 49, npc 1087g
            (16705, EquipSlot.Main, 12),   // greataxe dmg/delay 60, npc 910g
            (16719, EquipSlot.Main, 16),   // moth_axe dmg/delay 67, npc 1697g
            (16714, EquipSlot.Main, 20),   // neckchopper dmg/delay 80, npc 2385g
            (18212, EquipSlot.Main, 28),   // military_axe dmg/delay 97, npc 3903g
            (16708, EquipSlot.Main, 37),   // horror_voulge dmg/delay 123, npc 2464g
            (16710, EquipSlot.Main, 49),   // gigant_axe dmg/delay 145, npc 11120g
            (16725, EquipSlot.Main, 59),   // massive_dst._axe dmg/delay 167, npc 8021g
            (16729, EquipSlot.Main, 69),   // berserkers_axe dmg/delay 188, npc 9381g
        },
        [(8, 7)] = new (ushort, byte, byte)[]
        {
            (16768, EquipSlot.Main, 1),   // bronze_zaghnal dmg/delay 29, npc 86g
            (16780, EquipSlot.Main, 10),   // lgn._scythe dmg/delay 55, npc 601g
            (18956, EquipSlot.Main, 12),   // serpette dmg/delay 61, npc 253g
            (16774, EquipSlot.Main, 18),   // scythe dmg/delay 72, npc 1766g
            (16784, EquipSlot.Main, 27),   // frostreaper dmg/delay 88, npc 3566g
            (16776, EquipSlot.Main, 30),   // mrc.cpt._scythe dmg/delay 97, npc 4370g
            (18037, EquipSlot.Main, 34),   // federation_scythe dmg/delay 106, npc 5030g
            (18046, EquipSlot.Main, 40),   // mutilator dmg/delay 124, npc 2045g
            (18051, EquipSlot.Main, 46),   // antlion_sickle dmg/delay 139, npc 5445g
            (16794, EquipSlot.Main, 53),   // bone_scythe dmg/delay 155, npc 825g
            (18066, EquipSlot.Main, 69),   // blackjack dmg/delay 180, npc 8168g
        },
        [(8, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17030, EquipSlot.Main, 39),   // great_club dmg/delay 71, npc 1126g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (17471, EquipSlot.Main, 70),   // horrent_mace dmg/delay 118, npc 2880g
        },
        [(8, 12)] = new (ushort, byte, byte)[]
        {
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(8, 25)] = new (ushort, byte, byte)[]
        {
            (17152, EquipSlot.Ranged, 1),   // shortbow dmg/delay 14, npc 11g
            (17160, EquipSlot.Ranged, 5),   // longbow dmg/delay 31, npc 123g
            (17167, EquipSlot.Ranged, 10),   // ryl.arc._longbow dmg/delay 44, npc 433g
            (17198, EquipSlot.Ranged, 15),   // kingdom_bow dmg/delay 51, npc 912g
            (17162, EquipSlot.Ranged, 30),   // great_bow dmg/delay 80, npc 3116g
            (17163, EquipSlot.Ranged, 40),   // battle_bow dmg/delay 100, npc 3600g
            (17164, EquipSlot.Ranged, 50),   // war_bow dmg/delay 120, npc 4080g
            (18728, EquipSlot.Ranged, 71),   // cobra_bow dmg/delay 147, npc 7070g
        },
        [(8, 26)] = new (ushort, byte, byte)[]
        {
            (17216, EquipSlot.Ranged, 1),   // light_crossbow dmg/delay 21, npc 45g
            (17223, EquipSlot.Ranged, 10),   // lgn._crossbow dmg/delay 35, npc 301g
            (17217, EquipSlot.Ranged, 12),   // crossbow dmg/delay 42, npc 471g
            (17211, EquipSlot.Ranged, 20),   // almogavar_bow dmg/delay 52, npc 1000g
            (17230, EquipSlot.Ranged, 25),   // power_crossbow dmg/delay 59, npc 2490g
            (17218, EquipSlot.Ranged, 30),   // zamburak dmg/delay 66, npc 1710g
            (17247, EquipSlot.Ranged, 37),   // rikonodo dmg/delay 83, npc 12000g
            (17219, EquipSlot.Ranged, 50),   // arbalest dmg/delay 101, npc 2550g
            (17236, EquipSlot.Ranged, 54),   // leo_crossbow dmg/delay 116, npc 6235g
            (19208, EquipSlot.Ranged, 74),   // grand_crossbow dmg/delay 132, npc 4374g
        },
        [(9, 1)] = new (ushort, byte, byte)[]
        {
            (16405, EquipSlot.Main, 1),   // cat_baghnakhs dmg/delay 4, npc 29g
            (16391, EquipSlot.Main, 9),   // brass_knuckles dmg/delay 7, npc 180g
            (16701, EquipSlot.Main, 14),   // strike_baghnakhs dmg/delay 10, npc 690g
            (17500, EquipSlot.Main, 15),   // republic_knuckles dmg/delay 11, npc 316g
            (16411, EquipSlot.Main, 30),   // claws dmg/delay 13, npc 1824g
            (16703, EquipSlot.Main, 32),   // impact_knuckles dmg/delay 14, npc 2668g
            (16393, EquipSlot.Main, 38),   // mythril_knuckles dmg/delay 16, npc 2296g
            (16419, EquipSlot.Main, 48),   // patas dmg/delay 24, npc 4160g
            (16420, EquipSlot.Main, 56),   // bone_patas dmg/delay 28, npc 1250g
            (17490, EquipSlot.Main, 66),   // feral_fangs dmg/delay 33, npc 3770g
        },
        [(9, 2)] = new (ushort, byte, byte)[]
        {
            (16447, EquipSlot.Main, 1),   // rusty_dagger dmg/delay 16, npc 12g
            (16454, EquipSlot.Main, 7),   // blind_dagger dmg/delay 21, npc 100g
            (16449, EquipSlot.Main, 9),   // brass_dagger dmg/delay 27, npc 186g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16745, EquipSlot.Main, 20),   // decurions_dagger dmg/delay 56, npc 1142g
            (17975, EquipSlot.Main, 25),   // republic_dagger dmg/delay 71, npc 1700g
            (16484, EquipSlot.Main, 45),   // burglars_dagger dmg/delay 82, npc 3003g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (17999, EquipSlot.Main, 70),   // taillefers_dagger dmg/delay 144, npc 6000g
        },
        [(9, 3)] = new (ushort, byte, byte)[]
        {
            (16530, EquipSlot.Main, 7),   // xiphos dmg/delay 35, npc 168g
            (16544, EquipSlot.Main, 10),   // ryl.arc._sword dmg/delay 44, npc 435g
            (16531, EquipSlot.Main, 13),   // brass_xiphos dmg/delay 53, npc 783g
            (16631, EquipSlot.Main, 22),   // kaiser_sword dmg/delay 66, npc 2185g
            (17750, EquipSlot.Main, 25),   // anthos_xiphos dmg/delay 75, npc 421g
            (16516, EquipSlot.Main, 40),   // jr.msk._tuck dmg/delay 93, npc 4500g
            (16558, EquipSlot.Main, 44),   // falchion dmg/delay 119, npc 6900g
            (16814, EquipSlot.Main, 53),   // crescent_sword dmg/delay 149, npc 10175g
            (17655, EquipSlot.Main, 71),   // snr.msk._scimitar dmg/delay 179, npc 7140g
        },
        [(9, 5)] = new (ushort, byte, byte)[]
        {
            (16640, EquipSlot.Main, 1),   // bronze_axe dmg/delay 29, npc 79g
            (16641, EquipSlot.Main, 8),   // brass_axe dmg/delay 43, npc 312g
            (16667, EquipSlot.Main, 11),   // light_axe dmg/delay 54, npc 148g
            (16643, EquipSlot.Main, 20),   // battleaxe dmg/delay 72, npc 1363g
            (17940, EquipSlot.Main, 28),   // military_pick dmg/delay 92, npc 3903g
            (16644, EquipSlot.Main, 37),   // mythril_axe dmg/delay 105, npc 5400g
            (16669, EquipSlot.Main, 40),   // cmb.cst._axe dmg/delay 118, npc 6600g
            (16676, EquipSlot.Main, 48),   // viking_axe dmg/delay 130, npc 8960g
            (16645, EquipSlot.Main, 56),   // darksteel_axe dmg/delay 145, npc 10250g
            (17939, EquipSlot.Main, 70),   // kriegsbeil dmg/delay 174, npc 6000g
        },
        [(9, 7)] = new (ushort, byte, byte)[]
        {
            (16768, EquipSlot.Main, 1),   // bronze_zaghnal dmg/delay 29, npc 86g
            (16780, EquipSlot.Main, 10),   // lgn._scythe dmg/delay 55, npc 601g
            (16783, EquipSlot.Main, 14),   // plantreaper dmg/delay 62, npc 1090g
            (16770, EquipSlot.Main, 20),   // zaghnal dmg/delay 73, npc 2090g
            (16784, EquipSlot.Main, 27),   // frostreaper dmg/delay 88, npc 3566g
            (16785, EquipSlot.Main, 37),   // harvester dmg/delay 110, npc 5886g
            (18051, EquipSlot.Main, 46),   // antlion_sickle dmg/delay 139, npc 5445g
            (16787, EquipSlot.Main, 55),   // demonslicer dmg/delay 154, npc 6510g
            (18066, EquipSlot.Main, 69),   // blackjack dmg/delay 180, npc 8168g
        },
        [(9, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17030, EquipSlot.Main, 39),   // great_club dmg/delay 71, npc 1126g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (18856, EquipSlot.Main, 74),   // deae_gratia dmg/delay 117, npc 3346g
        },
        [(9, 12)] = new (ushort, byte, byte)[]
        {
            (17088, EquipSlot.Main, 1),   // ash_staff dmg/delay 14, npc 16g
            (17128, EquipSlot.Main, 10),   // lgn._staff dmg/delay 32, npc 156g
            (17542, EquipSlot.Main, 15),   // republic_staff dmg/delay 39, npc 270g
            (17134, EquipSlot.Main, 27),   // dolphin_staff dmg/delay 44, npc 4004g
            (17533, EquipSlot.Main, 32),   // whale_staff dmg/delay 49, npc 1862g
            (17091, EquipSlot.Main, 39),   // oak_staff dmg/delay 57, npc 1218g
            (17135, EquipSlot.Main, 50),   // walrus_staff dmg/delay 71, npc 7416g
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(9, 25)] = new (ushort, byte, byte)[]
        {
            (17152, EquipSlot.Ranged, 1),   // shortbow dmg/delay 14, npc 11g
            (17153, EquipSlot.Ranged, 7),   // self_bow dmg/delay 31, npc 134g
            (17196, EquipSlot.Ranged, 15),   // federation_bow dmg/delay 41, npc 332g
            (17154, EquipSlot.Ranged, 24),   // wrapped_bow dmg/delay 53, npc 1320g
            (17155, EquipSlot.Ranged, 36),   // composite_bow dmg/delay 80, npc 1250g
            (17156, EquipSlot.Ranged, 50),   // kaman dmg/delay 89, npc 2465g
            (17157, EquipSlot.Ranged, 58),   // rapid_bow dmg/delay 103, npc 3609g
            (17204, EquipSlot.Ranged, 70),   // mighty_bow dmg/delay 118, npc 3409g
        },
        [(10, 1)] = new (ushort, byte, byte)[]
        {
            (16408, EquipSlot.Main, 70),   // rune_baghnakhs dmg/delay 24, npc 12000g
        },
        [(10, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16486, EquipSlot.Main, 7),   // beestinger dmg/delay 27, npc 100g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16455, EquipSlot.Main, 18),   // baselard dmg/delay 43, npc 798g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (17973, EquipSlot.Main, 34),   // kingdom_dagger dmg/delay 82, npc 2836g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (17628, EquipSlot.Main, 70),   // behemoth_knife dmg/delay 147, npc 4800g
            (18031, EquipSlot.Main, 72),   // amir_jambiya dmg/delay 175, npc 4805g
        },
        [(10, 3)] = new (ushort, byte, byte)[]
        {
            (16600, EquipSlot.Main, 1),   // wax_sword dmg/delay 27, npc 67g
            (16530, EquipSlot.Main, 7),   // xiphos dmg/delay 35, npc 168g
            (16544, EquipSlot.Main, 10),   // ryl.arc._sword dmg/delay 44, npc 435g
            (16531, EquipSlot.Main, 13),   // brass_xiphos dmg/delay 53, npc 783g
            (16621, EquipSlot.Main, 18),   // flame_sword dmg/delay 73, npc 1320g
            (16608, EquipSlot.Main, 27),   // gladiator dmg/delay 81, npc 3785g
            (17673, EquipSlot.Main, 34),   // republic_sword dmg/delay 99, npc 4408g
            (16533, EquipSlot.Main, 45),   // ancient_sword dmg/delay 110, npc 5997g
            (16822, EquipSlot.Main, 49),   // crimson_blade dmg/delay 121, npc 9157g
            (16539, EquipSlot.Main, 59),   // cermet_sword dmg/delay 145, npc 9460g
            (17720, EquipSlot.Main, 65),   // company_fleuret dmg/delay 161, npc 8062g
            (17719, EquipSlot.Main, 73),   // mensur_epee dmg/delay 210, npc 9562g
        },
        [(10, 5)] = new (ushort, byte, byte)[]
        {
            (16647, EquipSlot.Main, 70),   // rune_axe dmg/delay 163, npc 12000g
        },
        [(10, 6)] = new (ushort, byte, byte)[]
        {
            (18206, EquipSlot.Main, 70),   // rune_chopper dmg/delay 175, npc 12000g
        },
        [(10, 8)] = new (ushort, byte, byte)[]
        {
            (18084, EquipSlot.Main, 70),   // rune_halberd dmg/delay 172, npc 1200g
        },
        [(10, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (18856, EquipSlot.Main, 74),   // deae_gratia dmg/delay 117, npc 3346g
        },
        [(10, 12)] = new (ushort, byte, byte)[]
        {
            (17088, EquipSlot.Main, 1),   // ash_staff dmg/delay 14, npc 16g
            (17128, EquipSlot.Main, 10),   // lgn._staff dmg/delay 32, npc 156g
            (17542, EquipSlot.Main, 15),   // republic_staff dmg/delay 39, npc 270g
            (17134, EquipSlot.Main, 27),   // dolphin_staff dmg/delay 44, npc 4004g
            (17533, EquipSlot.Main, 32),   // whale_staff dmg/delay 49, npc 1862g
            (17580, EquipSlot.Main, 33),   // military_pole dmg/delay 77, npc 4894g
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(10, 25)] = new (ushort, byte, byte)[]
        {
            (17158, EquipSlot.Ranged, 73),   // rune_bow dmg/delay 106, npc 12000g
        },
        [(11, 1)] = new (ushort, byte, byte)[]
        {
            (16385, EquipSlot.Main, 1),   // cesti dmg/delay 2, npc 24g
            (16691, EquipSlot.Main, 10),   // ryl.arc._cesti dmg/delay 4, npc 253g
            (16398, EquipSlot.Main, 12),   // burning_cesti dmg/delay 6, npc 333g
            (17496, EquipSlot.Main, 15),   // kingdom_cesti dmg/delay 8, npc 321g
            (17473, EquipSlot.Main, 52),   // torama_cesti dmg/delay 12, npc 3093g
        },
        [(11, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16486, EquipSlot.Main, 7),   // beestinger dmg/delay 27, npc 100g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (17979, EquipSlot.Main, 34),   // federation_kukri dmg/delay 82, npc 3181g
            (16757, EquipSlot.Main, 50),   // corsairs_knife dmg/delay 102, npc 6715g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (17628, EquipSlot.Main, 70),   // behemoth_knife dmg/delay 147, npc 4800g
            (18031, EquipSlot.Main, 72),   // amir_jambiya dmg/delay 175, npc 4805g
        },
        [(11, 3)] = new (ushort, byte, byte)[]
        {
            (16600, EquipSlot.Main, 1),   // wax_sword dmg/delay 27, npc 67g
            (16530, EquipSlot.Main, 7),   // xiphos dmg/delay 35, npc 168g
            (16544, EquipSlot.Main, 10),   // ryl.arc._sword dmg/delay 44, npc 435g
            (16531, EquipSlot.Main, 13),   // brass_xiphos dmg/delay 53, npc 783g
            (16621, EquipSlot.Main, 18),   // flame_sword dmg/delay 73, npc 1320g
            (16608, EquipSlot.Main, 27),   // gladiator dmg/delay 81, npc 3785g
            (17673, EquipSlot.Main, 34),   // republic_sword dmg/delay 99, npc 4408g
            (16558, EquipSlot.Main, 44),   // falchion dmg/delay 119, npc 6900g
            (16814, EquipSlot.Main, 53),   // crescent_sword dmg/delay 149, npc 10175g
            (16563, EquipSlot.Main, 70),   // rune_blade dmg/delay 165, npc 12000g
        },
        [(11, 5)] = new (ushort, byte, byte)[]
        {
            (16640, EquipSlot.Main, 1),   // bronze_axe dmg/delay 29, npc 79g
            (16641, EquipSlot.Main, 8),   // brass_axe dmg/delay 43, npc 312g
            (16667, EquipSlot.Main, 11),   // light_axe dmg/delay 54, npc 148g
            (16643, EquipSlot.Main, 20),   // battleaxe dmg/delay 72, npc 1363g
            (17940, EquipSlot.Main, 28),   // military_pick dmg/delay 92, npc 3903g
            (16644, EquipSlot.Main, 37),   // mythril_axe dmg/delay 105, npc 5400g
            (16669, EquipSlot.Main, 40),   // cmb.cst._axe dmg/delay 118, npc 6600g
            (16676, EquipSlot.Main, 48),   // viking_axe dmg/delay 130, npc 8960g
            (16645, EquipSlot.Main, 56),   // darksteel_axe dmg/delay 145, npc 10250g
            (17939, EquipSlot.Main, 70),   // kriegsbeil dmg/delay 174, npc 6000g
        },
        [(11, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (18856, EquipSlot.Main, 74),   // deae_gratia dmg/delay 117, npc 3346g
        },
        [(11, 12)] = new (ushort, byte, byte)[]
        {
            (17580, EquipSlot.Main, 33),   // military_pole dmg/delay 77, npc 4894g
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(11, 25)] = new (ushort, byte, byte)[]
        {
            (17152, EquipSlot.Ranged, 1),   // shortbow dmg/delay 14, npc 11g
            (17160, EquipSlot.Ranged, 5),   // longbow dmg/delay 31, npc 123g
            (17167, EquipSlot.Ranged, 10),   // ryl.arc._longbow dmg/delay 44, npc 433g
            (17183, EquipSlot.Ranged, 12),   // hunters_longbow dmg/delay 55, npc 886g
            (17184, EquipSlot.Ranged, 29),   // assassins_bow dmg/delay 64, npc 2484g
            (17162, EquipSlot.Ranged, 30),   // great_bow dmg/delay 80, npc 3116g
            (17163, EquipSlot.Ranged, 40),   // battle_bow dmg/delay 100, npc 3600g
            (17164, EquipSlot.Ranged, 50),   // war_bow dmg/delay 120, npc 4080g
            (17187, EquipSlot.Ranged, 55),   // eurytos_bow dmg/delay 145, npc 2678g
        },
        [(11, 26)] = new (ushort, byte, byte)[]
        {
            (17216, EquipSlot.Ranged, 1),   // light_crossbow dmg/delay 21, npc 45g
            (17223, EquipSlot.Ranged, 10),   // lgn._crossbow dmg/delay 35, npc 301g
            (17217, EquipSlot.Ranged, 12),   // crossbow dmg/delay 42, npc 471g
            (17211, EquipSlot.Ranged, 20),   // almogavar_bow dmg/delay 52, npc 1000g
            (17230, EquipSlot.Ranged, 25),   // power_crossbow dmg/delay 59, npc 2490g
            (17218, EquipSlot.Ranged, 30),   // zamburak dmg/delay 66, npc 1710g
            (17247, EquipSlot.Ranged, 37),   // rikonodo dmg/delay 83, npc 12000g
            (17219, EquipSlot.Ranged, 50),   // arbalest dmg/delay 101, npc 2550g
            (17236, EquipSlot.Ranged, 54),   // leo_crossbow dmg/delay 116, npc 6235g
            (17233, EquipSlot.Ranged, 69),   // machine_crossbow dmg/delay 138, npc 4079g
        },
        [(12, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16449, EquipSlot.Main, 9),   // brass_dagger dmg/delay 27, npc 186g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (16484, EquipSlot.Main, 45),   // burglars_dagger dmg/delay 82, npc 3003g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (17628, EquipSlot.Main, 70),   // behemoth_knife dmg/delay 147, npc 4800g
            (18031, EquipSlot.Main, 72),   // amir_jambiya dmg/delay 175, npc 4805g
        },
        [(12, 3)] = new (ushort, byte, byte)[]
        {
            (16551, EquipSlot.Main, 7),   // sapara dmg/delay 38, npc 198g
            (16552, EquipSlot.Main, 13),   // scimitar dmg/delay 55, npc 923g
            (16819, EquipSlot.Main, 28),   // mithran_scimitar dmg/delay 81, npc 4168g
            (16553, EquipSlot.Main, 36),   // tulwar dmg/delay 97, npc 5047g
            (16807, EquipSlot.Main, 40),   // cmb.cst._scimitar dmg/delay 114, npc 6420g
            (16564, EquipSlot.Main, 47),   // flame_blade dmg/delay 127, npc 7750g
            (16814, EquipSlot.Main, 53),   // crescent_sword dmg/delay 149, npc 10175g
            (16563, EquipSlot.Main, 70),   // rune_blade dmg/delay 165, npc 12000g
        },
        [(12, 8)] = new (ushort, byte, byte)[]
        {
            (16832, EquipSlot.Main, 1),   // harpoon dmg/delay 20, npc 27g
            (16856, EquipSlot.Main, 4),   // obelisk dmg/delay 33, npc 110g
            (16833, EquipSlot.Main, 7),   // bronze_spear dmg/delay 40, npc 220g
            (16834, EquipSlot.Main, 14),   // brass_spear dmg/delay 63, npc 400g
            (16852, EquipSlot.Main, 18),   // ryl.spr._spear dmg/delay 71, npc 1723g
            (18104, EquipSlot.Main, 20),   // fuscina dmg/delay 78, npc 920g
            (18090, EquipSlot.Main, 28),   // military_spear dmg/delay 96, npc 3990g
            (16836, EquipSlot.Main, 36),   // halberd dmg/delay 106, npc 1350g
            (16867, EquipSlot.Main, 41),   // orc_piercer dmg/delay 121, npc 275g
            (16868, EquipSlot.Main, 47),   // heavy_halberd dmg/delay 134, npc 4431g
            (16869, EquipSlot.Main, 53),   // thundercloud dmg/delay 149, npc 12487g
            (16842, EquipSlot.Main, 65),   // golden_spear dmg/delay 167, npc 5460g
            (18074, EquipSlot.Main, 71),   // iron_ram_lance dmg/delay 192, npc 7070g
        },
        [(12, 10)] = new (ushort, byte, byte)[]
        {
            (16966, EquipSlot.Main, 8),   // tachi dmg/delay 47, npc 349g
            (16960, EquipSlot.Main, 12),   // uchigatana dmg/delay 57, npc 667g
            (16982, EquipSlot.Main, 16),   // nodachi dmg/delay 67, npc 1354g
            (17820, EquipSlot.Main, 20),   // gunromaru dmg/delay 73, npc 977g
            (16987, EquipSlot.Main, 23),   // okanehira dmg/delay 84, npc 3412g
            (16973, EquipSlot.Main, 34),   // homura dmg/delay 102, npc 2300g
            (16970, EquipSlot.Main, 37),   // hosodachi dmg/delay 119, npc 3240g
            (16991, EquipSlot.Main, 48),   // odenta dmg/delay 140, npc 4362g
            (16974, EquipSlot.Main, 55),   // dotanuki dmg/delay 155, npc 5610g
            (16961, EquipSlot.Main, 70),   // murasame dmg/delay 171, npc 6362g
        },
        [(12, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17030, EquipSlot.Main, 39),   // great_club dmg/delay 71, npc 1126g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (18856, EquipSlot.Main, 74),   // deae_gratia dmg/delay 117, npc 3346g
        },
        [(12, 12)] = new (ushort, byte, byte)[]
        {
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(12, 25)] = new (ushort, byte, byte)[]
        {
            (17152, EquipSlot.Ranged, 1),   // shortbow dmg/delay 14, npc 11g
            (17160, EquipSlot.Ranged, 5),   // longbow dmg/delay 31, npc 123g
            (17167, EquipSlot.Ranged, 10),   // ryl.arc._longbow dmg/delay 44, npc 433g
            (17198, EquipSlot.Ranged, 15),   // kingdom_bow dmg/delay 51, npc 912g
            (17162, EquipSlot.Ranged, 30),   // great_bow dmg/delay 80, npc 3116g
            (17163, EquipSlot.Ranged, 40),   // battle_bow dmg/delay 100, npc 3600g
            (17164, EquipSlot.Ranged, 50),   // war_bow dmg/delay 120, npc 4080g
            (18728, EquipSlot.Ranged, 71),   // cobra_bow dmg/delay 147, npc 7070g
        },
        [(13, 1)] = new (ushort, byte, byte)[]
        {
            (16405, EquipSlot.Main, 1),   // cat_baghnakhs dmg/delay 4, npc 29g
            (16442, EquipSlot.Main, 10),   // fsd._baghnakhs dmg/delay 5, npc 249g
            (16407, EquipSlot.Main, 11),   // brass_baghnakhs dmg/delay 7, npc 338g
            (16701, EquipSlot.Main, 14),   // strike_baghnakhs dmg/delay 10, npc 690g
            (16702, EquipSlot.Main, 20),   // cougar_baghnakhs dmg/delay 11, npc 1356g
            (16411, EquipSlot.Main, 30),   // claws dmg/delay 13, npc 1824g
            (16417, EquipSlot.Main, 36),   // poison_claws dmg/delay 15, npc 2400g
            (17487, EquipSlot.Main, 41),   // corrosive_claws dmg/delay 19, npc 3667g
            (16419, EquipSlot.Main, 48),   // patas dmg/delay 24, npc 4160g
            (16420, EquipSlot.Main, 56),   // bone_patas dmg/delay 28, npc 1250g
            (17490, EquipSlot.Main, 66),   // feral_fangs dmg/delay 33, npc 3770g
        },
        [(13, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16486, EquipSlot.Main, 7),   // beestinger dmg/delay 27, npc 100g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16455, EquipSlot.Main, 18),   // baselard dmg/delay 43, npc 798g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (17979, EquipSlot.Main, 34),   // federation_kukri dmg/delay 82, npc 3181g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (17628, EquipSlot.Main, 70),   // behemoth_knife dmg/delay 147, npc 4800g
            (18031, EquipSlot.Main, 72),   // amir_jambiya dmg/delay 175, npc 4805g
        },
        [(13, 3)] = new (ushort, byte, byte)[]
        {
            (16600, EquipSlot.Main, 1),   // wax_sword dmg/delay 27, npc 67g
            (16530, EquipSlot.Main, 7),   // xiphos dmg/delay 35, npc 168g
            (16544, EquipSlot.Main, 10),   // ryl.arc._sword dmg/delay 44, npc 435g
            (16531, EquipSlot.Main, 13),   // brass_xiphos dmg/delay 53, npc 783g
            (16621, EquipSlot.Main, 18),   // flame_sword dmg/delay 73, npc 1320g
            (16608, EquipSlot.Main, 27),   // gladiator dmg/delay 81, npc 3785g
            (17673, EquipSlot.Main, 34),   // republic_sword dmg/delay 99, npc 4408g
            (16533, EquipSlot.Main, 45),   // ancient_sword dmg/delay 110, npc 5997g
            (16822, EquipSlot.Main, 49),   // crimson_blade dmg/delay 121, npc 9157g
            (16539, EquipSlot.Main, 59),   // cermet_sword dmg/delay 145, npc 9460g
        },
        [(13, 9)] = new (ushort, byte, byte)[]
        {
            (16896, EquipSlot.Main, 1),   // kunai dmg/delay 21, npc 221g
            (16900, EquipSlot.Main, 7),   // wakizashi dmg/delay 35, npc 300g
            (16919, EquipSlot.Main, 13),   // shinobi-gatana dmg/delay 48, npc 933g
            (16917, EquipSlot.Main, 19),   // suzume dmg/delay 58, npc 1032g
            (17776, EquipSlot.Main, 24),   // hibari dmg/delay 68, npc 1032g
            (17775, EquipSlot.Main, 28),   // fukuro dmg/delay 79, npc 2081g
            (19276, EquipSlot.Main, 36),   // midare dmg/delay 88, npc 2570g
            (17787, EquipSlot.Main, 39),   // ohaguro dmg/delay 103, npc 1440g
            (17795, EquipSlot.Main, 48),   // sai dmg/delay 116, npc 2029g
            (18411, EquipSlot.Main, 50),   // buboso dmg/delay 132, npc 3480g
            (18428, EquipSlot.Main, 62),   // kogitsunemaru dmg/delay 150, npc 2300g
            (16904, EquipSlot.Main, 70),   // fudo dmg/delay 172, npc 6100g
        },
        [(13, 10)] = new (ushort, byte, byte)[]
        {
            (16960, EquipSlot.Main, 12),   // uchigatana dmg/delay 57, npc 667g
            (16975, EquipSlot.Main, 26),   // kanesada dmg/delay 86, npc 3300g
            (16962, EquipSlot.Main, 36),   // ashura dmg/delay 107, npc 3250g
            (16974, EquipSlot.Main, 55),   // dotanuki dmg/delay 155, npc 5610g
            (16961, EquipSlot.Main, 70),   // murasame dmg/delay 171, npc 6362g
        },
        [(13, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (18856, EquipSlot.Main, 74),   // deae_gratia dmg/delay 117, npc 3346g
        },
        [(13, 12)] = new (ushort, byte, byte)[]
        {
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(13, 25)] = new (ushort, byte, byte)[]
        {
            (17152, EquipSlot.Ranged, 1),   // shortbow dmg/delay 14, npc 11g
            (17153, EquipSlot.Ranged, 7),   // self_bow dmg/delay 31, npc 134g
            (17196, EquipSlot.Ranged, 15),   // federation_bow dmg/delay 41, npc 332g
            (17154, EquipSlot.Ranged, 24),   // wrapped_bow dmg/delay 53, npc 1320g
            (17155, EquipSlot.Ranged, 36),   // composite_bow dmg/delay 80, npc 1250g
            (17156, EquipSlot.Ranged, 50),   // kaman dmg/delay 89, npc 2465g
            (17157, EquipSlot.Ranged, 58),   // rapid_bow dmg/delay 103, npc 3609g
            (17204, EquipSlot.Ranged, 70),   // mighty_bow dmg/delay 118, npc 3409g
        },
        [(13, 26)] = new (ushort, byte, byte)[]
        {
            (19224, EquipSlot.Ranged, 6),   // musketoon dmg/delay 15, npc 100g
            (17257, EquipSlot.Ranged, 15),   // bandits_gun dmg/delay 23, npc 2000g
            (17259, EquipSlot.Ranged, 27),   // pirates_gun dmg/delay 33, npc 4320g
            (17272, EquipSlot.Ranged, 30),   // military_gun dmg/delay 42, npc 4612g
            (17267, EquipSlot.Ranged, 42),   // negoroshiki dmg/delay 47, npc 12000g
            (17274, EquipSlot.Ranged, 46),   // deluxe_carbine dmg/delay 53, npc 9200g
            (19226, EquipSlot.Ranged, 61),   // blunderbuss dmg/delay 62, npc 3606g
        },
        [(14, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16449, EquipSlot.Main, 9),   // brass_dagger dmg/delay 27, npc 186g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (16484, EquipSlot.Main, 45),   // burglars_dagger dmg/delay 82, npc 3003g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (17628, EquipSlot.Main, 70),   // behemoth_knife dmg/delay 147, npc 4800g
            (18031, EquipSlot.Main, 72),   // amir_jambiya dmg/delay 175, npc 4805g
        },
        [(14, 3)] = new (ushort, byte, byte)[]
        {
            (16600, EquipSlot.Main, 1),   // wax_sword dmg/delay 27, npc 67g
            (16530, EquipSlot.Main, 7),   // xiphos dmg/delay 35, npc 168g
            (16544, EquipSlot.Main, 10),   // ryl.arc._sword dmg/delay 44, npc 435g
            (16531, EquipSlot.Main, 13),   // brass_xiphos dmg/delay 53, npc 783g
            (16621, EquipSlot.Main, 18),   // flame_sword dmg/delay 73, npc 1320g
            (16608, EquipSlot.Main, 27),   // gladiator dmg/delay 81, npc 3785g
            (17673, EquipSlot.Main, 34),   // republic_sword dmg/delay 99, npc 4408g
            (16533, EquipSlot.Main, 45),   // ancient_sword dmg/delay 110, npc 5997g
            (16822, EquipSlot.Main, 49),   // crimson_blade dmg/delay 121, npc 9157g
            (16805, EquipSlot.Main, 55),   // ryl.grd._fleuret dmg/delay 153, npc 7710g
            (17719, EquipSlot.Main, 73),   // mensur_epee dmg/delay 210, npc 9562g
        },
        [(14, 8)] = new (ushort, byte, byte)[]
        {
            (16832, EquipSlot.Main, 1),   // harpoon dmg/delay 20, npc 27g
            (16856, EquipSlot.Main, 4),   // obelisk dmg/delay 33, npc 110g
            (16833, EquipSlot.Main, 7),   // bronze_spear dmg/delay 40, npc 220g
            (19305, EquipSlot.Main, 11),   // pike dmg/delay 57, npc 182g
            (16834, EquipSlot.Main, 14),   // brass_spear dmg/delay 63, npc 400g
            (16852, EquipSlot.Main, 18),   // ryl.spr._spear dmg/delay 71, npc 1723g
            (18104, EquipSlot.Main, 20),   // fuscina dmg/delay 78, npc 920g
            (18090, EquipSlot.Main, 28),   // military_spear dmg/delay 96, npc 3990g
            (16836, EquipSlot.Main, 36),   // halberd dmg/delay 106, npc 1350g
            (18086, EquipSlot.Main, 40),   // behourd_lance dmg/delay 126, npc 2000g
            (16847, EquipSlot.Main, 48),   // mythril_lance dmg/delay 140, npc 2580g
            (18118, EquipSlot.Main, 60),   // dark_mezraq dmg/delay 165, npc 9750g
            (18074, EquipSlot.Main, 71),   // iron_ram_lance dmg/delay 192, npc 7070g
        },
        [(14, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (18856, EquipSlot.Main, 74),   // deae_gratia dmg/delay 117, npc 3346g
        },
        [(14, 12)] = new (ushort, byte, byte)[]
        {
            (17424, EquipSlot.Main, 25),   // spiked_club dmg/delay 65, npc 300g
            (17524, EquipSlot.Main, 45),   // footmans_staff dmg/delay 105, npc 6674g
            (17543, EquipSlot.Main, 60),   // battle_staff dmg/delay 122, npc 679g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
            (17569, EquipSlot.Main, 72),   // iron-splitter dmg/delay 155, npc 3853g
        },
        [(15, 1)] = new (ushort, byte, byte)[]
        {
            (16408, EquipSlot.Main, 70),   // rune_baghnakhs dmg/delay 24, npc 12000g
        },
        [(15, 2)] = new (ushort, byte, byte)[]
        {
            (16447, EquipSlot.Main, 1),   // rusty_dagger dmg/delay 16, npc 12g
            (16454, EquipSlot.Main, 7),   // blind_dagger dmg/delay 21, npc 100g
            (16449, EquipSlot.Main, 9),   // brass_dagger dmg/delay 27, npc 186g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16745, EquipSlot.Main, 20),   // decurions_dagger dmg/delay 56, npc 1142g
            (17975, EquipSlot.Main, 25),   // republic_dagger dmg/delay 71, npc 1700g
            (16484, EquipSlot.Main, 45),   // burglars_dagger dmg/delay 82, npc 3003g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (16461, EquipSlot.Main, 70),   // adaman_kris dmg/delay 120, npc 4672g
            (16452, EquipSlot.Main, 71),   // misericorde dmg/delay 148, npc 4741g
        },
        [(15, 3)] = new (ushort, byte, byte)[]
        {
            (16563, EquipSlot.Main, 70),   // rune_blade dmg/delay 165, npc 12000g
        },
        [(15, 5)] = new (ushort, byte, byte)[]
        {
            (16647, EquipSlot.Main, 70),   // rune_axe dmg/delay 163, npc 12000g
        },
        [(15, 6)] = new (ushort, byte, byte)[]
        {
            (18206, EquipSlot.Main, 70),   // rune_chopper dmg/delay 175, npc 12000g
        },
        [(15, 8)] = new (ushort, byte, byte)[]
        {
            (18084, EquipSlot.Main, 70),   // rune_halberd dmg/delay 172, npc 1200g
        },
        [(15, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17050, EquipSlot.Main, 9),   // willow_wand dmg/delay 23, npc 74g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17462, EquipSlot.Main, 20),   // platoon_mace dmg/delay 47, npc 1022g
            (17141, EquipSlot.Main, 32),   // solid_wand dmg/delay 52, npc 1099g
            (17062, EquipSlot.Main, 43),   // bone_rod dmg/delay 59, npc 1122g
            (17415, EquipSlot.Main, 48),   // shellbuster dmg/delay 68, npc 98g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (17465, EquipSlot.Main, 70),   // mighty_cudgel dmg/delay 104, npc 3166g
            (17467, EquipSlot.Main, 72),   // martial_wand dmg/delay 121, npc 1875g
        },
        [(15, 12)] = new (ushort, byte, byte)[]
        {
            (17088, EquipSlot.Main, 1),   // ash_staff dmg/delay 14, npc 16g
            (17095, EquipSlot.Main, 5),   // ash_pole dmg/delay 27, npc 105g
            (17128, EquipSlot.Main, 10),   // lgn._staff dmg/delay 32, npc 156g
            (17542, EquipSlot.Main, 15),   // republic_staff dmg/delay 39, npc 270g
            (17096, EquipSlot.Main, 16),   // holly_pole dmg/delay 50, npc 423g
            (17536, EquipSlot.Main, 23),   // federation_pole dmg/delay 63, npc 4263g
            (17097, EquipSlot.Main, 30),   // elm_pole dmg/delay 72, npc 760g
            (17098, EquipSlot.Main, 40),   // oak_pole dmg/delay 92, npc 1560g
            (17129, EquipSlot.Main, 50),   // musketeers_pole dmg/delay 115, npc 6800g
            (17100, EquipSlot.Main, 65),   // ebony_pole dmg/delay 132, npc 4350g
            (17576, EquipSlot.Main, 71),   // grim_staff dmg/delay 154, npc 10531g
        },
        [(15, 25)] = new (ushort, byte, byte)[]
        {
            (17158, EquipSlot.Ranged, 73),   // rune_bow dmg/delay 106, npc 12000g
        },
        [(16, 1)] = new (ushort, byte, byte)[]
        {
            (16408, EquipSlot.Main, 70),   // rune_baghnakhs dmg/delay 24, npc 12000g
        },
        [(16, 3)] = new (ushort, byte, byte)[]
        {
            (16600, EquipSlot.Main, 1),   // wax_sword dmg/delay 27, npc 67g
            (16551, EquipSlot.Main, 7),   // sapara dmg/delay 38, npc 198g
            (16544, EquipSlot.Main, 10),   // ryl.arc._sword dmg/delay 44, npc 435g
            (16552, EquipSlot.Main, 13),   // scimitar dmg/delay 55, npc 923g
            (16621, EquipSlot.Main, 18),   // flame_sword dmg/delay 73, npc 1320g
            (16608, EquipSlot.Main, 27),   // gladiator dmg/delay 81, npc 3785g
            (17673, EquipSlot.Main, 34),   // republic_sword dmg/delay 99, npc 4408g
            (16807, EquipSlot.Main, 40),   // cmb.cst._scimitar dmg/delay 114, npc 6420g
            (16564, EquipSlot.Main, 47),   // flame_blade dmg/delay 127, npc 7750g
            (16814, EquipSlot.Main, 53),   // crescent_sword dmg/delay 149, npc 10175g
            (16563, EquipSlot.Main, 70),   // rune_blade dmg/delay 165, npc 12000g
            (17734, EquipSlot.Main, 73),   // wyrm_slayer dmg/delay 183, npc 10234g
        },
        [(16, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17050, EquipSlot.Main, 9),   // willow_wand dmg/delay 23, npc 74g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17141, EquipSlot.Main, 32),   // solid_wand dmg/delay 52, npc 1099g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17136, EquipSlot.Main, 52),   // sloth_wand dmg/delay 72, npc 4222g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (17465, EquipSlot.Main, 70),   // mighty_cudgel dmg/delay 104, npc 3166g
        },
        [(16, 12)] = new (ushort, byte, byte)[]
        {
            (17580, EquipSlot.Main, 33),   // military_pole dmg/delay 77, npc 4894g
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(16, 25)] = new (ushort, byte, byte)[]
        {
            (17158, EquipSlot.Ranged, 73),   // rune_bow dmg/delay 106, npc 12000g
        },
        [(17, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16466, EquipSlot.Main, 13),   // knife dmg/delay 41, npc 485g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (17979, EquipSlot.Main, 34),   // federation_kukri dmg/delay 82, npc 3181g
            (16757, EquipSlot.Main, 50),   // corsairs_knife dmg/delay 102, npc 6715g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (17628, EquipSlot.Main, 70),   // behemoth_knife dmg/delay 147, npc 4800g
            (18031, EquipSlot.Main, 72),   // amir_jambiya dmg/delay 175, npc 4805g
        },
        [(17, 3)] = new (ushort, byte, byte)[]
        {
            (16530, EquipSlot.Main, 7),   // xiphos dmg/delay 35, npc 168g
            (16544, EquipSlot.Main, 10),   // ryl.arc._sword dmg/delay 44, npc 435g
            (16531, EquipSlot.Main, 13),   // brass_xiphos dmg/delay 53, npc 783g
            (16517, EquipSlot.Main, 20),   // degen dmg/delay 62, npc 1704g
            (17750, EquipSlot.Main, 25),   // anthos_xiphos dmg/delay 75, npc 421g
            (16518, EquipSlot.Main, 36),   // mythril_degen dmg/delay 89, npc 5047g
            (16549, EquipSlot.Main, 38),   // divine_sword dmg/delay 99, npc 4928g
            (16533, EquipSlot.Main, 45),   // ancient_sword dmg/delay 110, npc 5997g
            (16809, EquipSlot.Main, 55),   // wis.wiz._anelace dmg/delay 150, npc 9797g
            (16547, EquipSlot.Main, 72),   // anelace dmg/delay 167, npc 10094g
            (17719, EquipSlot.Main, 73),   // mensur_epee dmg/delay 210, npc 9562g
        },
        [(17, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
        },
        [(17, 12)] = new (ushort, byte, byte)[]
        {
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(17, 26)] = new (ushort, byte, byte)[]
        {
            (19224, EquipSlot.Ranged, 6),   // musketoon dmg/delay 15, npc 100g
            (17257, EquipSlot.Ranged, 15),   // bandits_gun dmg/delay 23, npc 2000g
            (17259, EquipSlot.Ranged, 27),   // pirates_gun dmg/delay 33, npc 4320g
            (18715, EquipSlot.Ranged, 30),   // marss_hexagun dmg/delay 46, npc 3400g
            (18704, EquipSlot.Ranged, 36),   // darksteel_hexagun dmg/delay 52, npc 1848g
            (17250, EquipSlot.Ranged, 56),   // matchlock_gun dmg/delay 60, npc 3310g
            (19207, EquipSlot.Ranged, 71),   // great_cassandra dmg/delay 73, npc 4197g
        },
        [(18, 1)] = new (ushort, byte, byte)[]
        {
            (16405, EquipSlot.Main, 1),   // cat_baghnakhs dmg/delay 4, npc 29g
            (16442, EquipSlot.Main, 10),   // fsd._baghnakhs dmg/delay 5, npc 249g
            (16407, EquipSlot.Main, 11),   // brass_baghnakhs dmg/delay 7, npc 338g
            (16701, EquipSlot.Main, 14),   // strike_baghnakhs dmg/delay 10, npc 690g
            (16702, EquipSlot.Main, 20),   // cougar_baghnakhs dmg/delay 11, npc 1356g
            (16411, EquipSlot.Main, 30),   // claws dmg/delay 13, npc 1824g
            (16399, EquipSlot.Main, 33),   // katars dmg/delay 14, npc 1936g
            (16412, EquipSlot.Main, 41),   // mythril_claws dmg/delay 16, npc 2976g
            (18353, EquipSlot.Main, 47),   // adargas dmg/delay 19, npc 2795g
            (16419, EquipSlot.Main, 48),   // patas dmg/delay 24, npc 4160g
            (16420, EquipSlot.Main, 56),   // bone_patas dmg/delay 28, npc 1250g
            (17490, EquipSlot.Main, 66),   // feral_fangs dmg/delay 33, npc 3770g
        },
        [(18, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16466, EquipSlot.Main, 13),   // knife dmg/delay 41, npc 485g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (17979, EquipSlot.Main, 34),   // federation_kukri dmg/delay 82, npc 3181g
            (16468, EquipSlot.Main, 53),   // darksteel_knife dmg/delay 97, npc 7215g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (17628, EquipSlot.Main, 70),   // behemoth_knife dmg/delay 147, npc 4800g
            (18031, EquipSlot.Main, 72),   // amir_jambiya dmg/delay 175, npc 4805g
        },
        [(18, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
        },
        [(18, 12)] = new (ushort, byte, byte)[]
        {
            (17580, EquipSlot.Main, 33),   // military_pole dmg/delay 77, npc 4894g
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(19, 1)] = new (ushort, byte, byte)[]
        {
            (16405, EquipSlot.Main, 1),   // cat_baghnakhs dmg/delay 4, npc 29g
            (16391, EquipSlot.Main, 9),   // brass_knuckles dmg/delay 7, npc 180g
            (16701, EquipSlot.Main, 14),   // strike_baghnakhs dmg/delay 10, npc 690g
            (17500, EquipSlot.Main, 15),   // republic_knuckles dmg/delay 11, npc 316g
            (16703, EquipSlot.Main, 32),   // impact_knuckles dmg/delay 14, npc 2668g
            (16393, EquipSlot.Main, 38),   // mythril_knuckles dmg/delay 16, npc 2296g
            (16394, EquipSlot.Main, 54),   // dst._knuckles dmg/delay 21, npc 3895g
            (16408, EquipSlot.Main, 70),   // rune_baghnakhs dmg/delay 24, npc 12000g
            (16395, EquipSlot.Main, 71),   // diamond_knuckles dmg/delay 30, npc 4223g
            (17481, EquipSlot.Main, 75),   // kaiser_knuckles dmg/delay 35, npc 4461g
        },
        [(19, 2)] = new (ushort, byte, byte)[]
        {
            (16465, EquipSlot.Main, 1),   // bronze_knife dmg/delay 21, npc 41g
            (16466, EquipSlot.Main, 13),   // knife dmg/delay 41, npc 485g
            (16746, EquipSlot.Main, 20),   // mercenarys_knife dmg/delay 58, npc 1182g
            (17977, EquipSlot.Main, 25),   // federation_knife dmg/delay 72, npc 1558g
            (17979, EquipSlot.Main, 34),   // federation_kukri dmg/delay 82, npc 3181g
            (16468, EquipSlot.Main, 53),   // darksteel_knife dmg/delay 97, npc 7215g
            (19120, EquipSlot.Main, 57),   // avis dmg/delay 114, npc 4375g
            (17628, EquipSlot.Main, 70),   // behemoth_knife dmg/delay 147, npc 4800g
            (18031, EquipSlot.Main, 72),   // amir_jambiya dmg/delay 175, npc 4805g
        },
        [(19, 3)] = new (ushort, byte, byte)[]
        {
            (16512, EquipSlot.Main, 13),   // bilbo dmg/delay 49, npc 699g
            (16629, EquipSlot.Main, 19),   // small_sword dmg/delay 58, npc 1290g
            (16513, EquipSlot.Main, 23),   // tuck dmg/delay 66, npc 2146g
            (16518, EquipSlot.Main, 36),   // mythril_degen dmg/delay 89, npc 5047g
            (16821, EquipSlot.Main, 43),   // duel_rapier dmg/delay 103, npc 6930g
            (16529, EquipSlot.Main, 50),   // musketeers_sword dmg/delay 116, npc 6800g
            (16824, EquipSlot.Main, 55),   // carnage_rapier dmg/delay 133, npc 7710g
            (16521, EquipSlot.Main, 64),   // rapier dmg/delay 147, npc 6646g
            (17719, EquipSlot.Main, 73),   // mensur_epee dmg/delay 210, npc 9562g
        },
        [(19, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
        },
        [(19, 12)] = new (ushort, byte, byte)[]
        {
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
        [(20, 1)] = new (ushort, byte, byte)[]
        {
            (16408, EquipSlot.Main, 70),   // rune_baghnakhs dmg/delay 24, npc 12000g
        },
        [(20, 2)] = new (ushort, byte, byte)[]
        {
            (16447, EquipSlot.Main, 1),   // rusty_dagger dmg/delay 16, npc 12g
            (16454, EquipSlot.Main, 7),   // blind_dagger dmg/delay 21, npc 100g
            (16449, EquipSlot.Main, 9),   // brass_dagger dmg/delay 27, npc 186g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16455, EquipSlot.Main, 18),   // baselard dmg/delay 43, npc 798g
            (16745, EquipSlot.Main, 20),   // decurions_dagger dmg/delay 56, npc 1142g
            (17975, EquipSlot.Main, 25),   // republic_dagger dmg/delay 71, npc 1700g
            (17973, EquipSlot.Main, 34),   // kingdom_dagger dmg/delay 82, npc 2836g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (16461, EquipSlot.Main, 70),   // adaman_kris dmg/delay 120, npc 4672g
            (16452, EquipSlot.Main, 71),   // misericorde dmg/delay 148, npc 4741g
        },
        [(20, 3)] = new (ushort, byte, byte)[]
        {
            (16563, EquipSlot.Main, 70),   // rune_blade dmg/delay 165, npc 12000g
        },
        [(20, 5)] = new (ushort, byte, byte)[]
        {
            (16647, EquipSlot.Main, 70),   // rune_axe dmg/delay 163, npc 12000g
        },
        [(20, 6)] = new (ushort, byte, byte)[]
        {
            (18206, EquipSlot.Main, 70),   // rune_chopper dmg/delay 175, npc 12000g
        },
        [(20, 8)] = new (ushort, byte, byte)[]
        {
            (18084, EquipSlot.Main, 70),   // rune_halberd dmg/delay 172, npc 1200g
        },
        [(20, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17050, EquipSlot.Main, 9),   // willow_wand dmg/delay 23, npc 74g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17462, EquipSlot.Main, 20),   // platoon_mace dmg/delay 47, npc 1022g
            (17141, EquipSlot.Main, 32),   // solid_wand dmg/delay 52, npc 1099g
            (17062, EquipSlot.Main, 43),   // bone_rod dmg/delay 59, npc 1122g
            (17415, EquipSlot.Main, 48),   // shellbuster dmg/delay 68, npc 98g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (17465, EquipSlot.Main, 70),   // mighty_cudgel dmg/delay 104, npc 3166g
        },
        [(20, 12)] = new (ushort, byte, byte)[]
        {
            (17088, EquipSlot.Main, 1),   // ash_staff dmg/delay 14, npc 16g
            (17095, EquipSlot.Main, 5),   // ash_pole dmg/delay 27, npc 105g
            (17128, EquipSlot.Main, 10),   // lgn._staff dmg/delay 32, npc 156g
            (17542, EquipSlot.Main, 15),   // republic_staff dmg/delay 39, npc 270g
            (17096, EquipSlot.Main, 16),   // holly_pole dmg/delay 50, npc 423g
            (17536, EquipSlot.Main, 23),   // federation_pole dmg/delay 63, npc 4263g
            (17097, EquipSlot.Main, 30),   // elm_pole dmg/delay 72, npc 760g
            (17098, EquipSlot.Main, 40),   // oak_pole dmg/delay 92, npc 1560g
            (17129, EquipSlot.Main, 50),   // musketeers_pole dmg/delay 115, npc 6800g
            (17100, EquipSlot.Main, 65),   // ebony_pole dmg/delay 132, npc 4350g
        },
        [(20, 25)] = new (ushort, byte, byte)[]
        {
            (17158, EquipSlot.Ranged, 73),   // rune_bow dmg/delay 106, npc 12000g
        },
        [(21, 2)] = new (ushort, byte, byte)[]
        {
            (16447, EquipSlot.Main, 1),   // rusty_dagger dmg/delay 16, npc 12g
            (16454, EquipSlot.Main, 7),   // blind_dagger dmg/delay 21, npc 100g
            (16449, EquipSlot.Main, 9),   // brass_dagger dmg/delay 27, npc 186g
            (16450, EquipSlot.Main, 12),   // dagger dmg/delay 38, npc 406g
            (16455, EquipSlot.Main, 18),   // baselard dmg/delay 43, npc 798g
            (16745, EquipSlot.Main, 20),   // decurions_dagger dmg/delay 56, npc 1142g
            (17975, EquipSlot.Main, 25),   // republic_dagger dmg/delay 71, npc 1700g
            (17973, EquipSlot.Main, 34),   // kingdom_dagger dmg/delay 82, npc 2836g
            (16765, EquipSlot.Main, 51),   // lust_dagger dmg/delay 100, npc 6737g
            (16461, EquipSlot.Main, 70),   // adaman_kris dmg/delay 120, npc 4672g
            (16452, EquipSlot.Main, 71),   // misericorde dmg/delay 148, npc 4741g
        },
        [(21, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17034, EquipSlot.Main, 4),   // bronze_mace dmg/delay 20, npc 47g
            (17042, EquipSlot.Main, 5),   // bronze_hammer dmg/delay 25, npc 85g
            (17043, EquipSlot.Main, 12),   // brass_hammer dmg/delay 40, npc 463g
            (17048, EquipSlot.Main, 18),   // decurions_hammer dmg/delay 49, npc 875g
            (17453, EquipSlot.Main, 23),   // republic_hammer dmg/delay 59, npc 1040g
            (17045, EquipSlot.Main, 31),   // maul dmg/delay 68, npc 2280g
            (17080, EquipSlot.Main, 38),   // holy_maul dmg/delay 80, npc 3192g
            (17083, EquipSlot.Main, 47),   // time_hammer dmg/delay 96, npc 4417g
            (17046, EquipSlot.Main, 65),   // darksteel_maul dmg/delay 115, npc 6012g
            (18848, EquipSlot.Main, 71),   // brass_jadagna dmg/delay 132, npc 2358g
        },
        [(21, 12)] = new (ushort, byte, byte)[]
        {
            (17088, EquipSlot.Main, 1),   // ash_staff dmg/delay 14, npc 16g
            (17095, EquipSlot.Main, 5),   // ash_pole dmg/delay 27, npc 105g
            (17128, EquipSlot.Main, 10),   // lgn._staff dmg/delay 32, npc 156g
            (17542, EquipSlot.Main, 15),   // republic_staff dmg/delay 39, npc 270g
            (17096, EquipSlot.Main, 16),   // holly_pole dmg/delay 50, npc 423g
            (17536, EquipSlot.Main, 23),   // federation_pole dmg/delay 63, npc 4263g
            (17097, EquipSlot.Main, 30),   // elm_pole dmg/delay 72, npc 760g
            (17098, EquipSlot.Main, 40),   // oak_pole dmg/delay 92, npc 1560g
            (17129, EquipSlot.Main, 50),   // musketeers_pole dmg/delay 115, npc 6800g
            (17100, EquipSlot.Main, 65),   // ebony_pole dmg/delay 132, npc 4350g
        },
        [(22, 3)] = new (ushort, byte, byte)[]
        {
            (16600, EquipSlot.Main, 1),   // wax_sword dmg/delay 27, npc 67g
            (16530, EquipSlot.Main, 7),   // xiphos dmg/delay 35, npc 168g
            (16565, EquipSlot.Main, 9),   // spatha dmg/delay 46, npc 372g
            (16572, EquipSlot.Main, 11),   // bee_spatha dmg/delay 56, npc 705g
            (16621, EquipSlot.Main, 18),   // flame_sword dmg/delay 73, npc 1320g
            (16608, EquipSlot.Main, 27),   // gladiator dmg/delay 81, npc 3785g
            (16812, EquipSlot.Main, 34),   // war_sword dmg/delay 109, npc 4766g
            (16567, EquipSlot.Main, 47),   // knights_sword dmg/delay 129, npc 7750g
            (16810, EquipSlot.Main, 50),   // tct.mag._espadon dmg/delay 148, npc 10030g
            (16577, EquipSlot.Main, 60),   // bastard_sword dmg/delay 163, npc 11785g
        },
        [(22, 4)] = new (ushort, byte, byte)[]
        {
            (16606, EquipSlot.Main, 1),   // rusty_greatsword dmg/delay 31, npc 86g
            (16583, EquipSlot.Main, 10),   // claymore dmg/delay 50, npc 544g
            (16929, EquipSlot.Main, 13),   // burning_claymore dmg/delay 63, npc 979g
            (16589, EquipSlot.Main, 20),   // two-hand._sword dmg/delay 77, npc 2367g
            (16947, EquipSlot.Main, 25),   // federation_sword dmg/delay 86, npc 4067g
            (16936, EquipSlot.Main, 31),   // demonic_sword dmg/delay 96, npc 3978g
            (16639, EquipSlot.Main, 36),   // fine_claymore dmg/delay 109, npc 4686g
            (16590, EquipSlot.Main, 41),   // greatsword dmg/delay 121, npc 6758g
            (19150, EquipSlot.Main, 50),   // cobra_claymore dmg/delay 156, npc 2053g
            (18389, EquipSlot.Main, 70),   // crude_sword dmg/delay 171, npc 12600g
        },
        [(22, 5)] = new (ushort, byte, byte)[]
        {
            (16640, EquipSlot.Main, 1),   // bronze_axe dmg/delay 29, npc 79g
            (16641, EquipSlot.Main, 8),   // brass_axe dmg/delay 43, npc 312g
            (16667, EquipSlot.Main, 11),   // light_axe dmg/delay 54, npc 148g
            (16643, EquipSlot.Main, 20),   // battleaxe dmg/delay 72, npc 1363g
            (17940, EquipSlot.Main, 28),   // military_pick dmg/delay 92, npc 3903g
            (16644, EquipSlot.Main, 37),   // mythril_axe dmg/delay 105, npc 5400g
            (16669, EquipSlot.Main, 40),   // cmb.cst._axe dmg/delay 118, npc 6600g
            (16676, EquipSlot.Main, 48),   // viking_axe dmg/delay 130, npc 8960g
            (16645, EquipSlot.Main, 56),   // darksteel_axe dmg/delay 145, npc 10250g
            (17939, EquipSlot.Main, 70),   // kriegsbeil dmg/delay 174, npc 6000g
        },
        [(22, 6)] = new (ushort, byte, byte)[]
        {
            (16704, EquipSlot.Main, 5),   // butterfly_axe dmg/delay 38, npc 168g
            (16713, EquipSlot.Main, 8),   // hellfire_axe dmg/delay 49, npc 1087g
            (16705, EquipSlot.Main, 12),   // greataxe dmg/delay 60, npc 910g
            (16719, EquipSlot.Main, 16),   // moth_axe dmg/delay 67, npc 1697g
            (16714, EquipSlot.Main, 20),   // neckchopper dmg/delay 80, npc 2385g
            (16712, EquipSlot.Main, 30),   // centurions_axe dmg/delay 95, npc 4256g
            (16733, EquipSlot.Main, 34),   // republic_greataxe dmg/delay 105, npc 5777g
            (16721, EquipSlot.Main, 39),   // huge_moth_axe dmg/delay 117, npc 8085g
            (16722, EquipSlot.Main, 44),   // heavy_moth_axe dmg/delay 129, npc 5982g
            (16710, EquipSlot.Main, 49),   // gigant_axe dmg/delay 145, npc 11120g
            (16725, EquipSlot.Main, 59),   // massive_dst._axe dmg/delay 167, npc 8021g
            (16729, EquipSlot.Main, 69),   // berserkers_axe dmg/delay 188, npc 9381g
        },
        [(22, 7)] = new (ushort, byte, byte)[]
        {
            (18045, EquipSlot.Main, 20),   // platoon_zaghnal dmg/delay 72, npc 1067g
        },
        [(22, 11)] = new (ushort, byte, byte)[]
        {
            (17024, EquipSlot.Main, 1),   // ash_club dmg/delay 15, npc 18g
            (17417, EquipSlot.Main, 5),   // rabbit_stick dmg/delay 19, npc 226g
            (17028, EquipSlot.Main, 10),   // freeswords_club dmg/delay 27, npc 124g
            (17445, EquipSlot.Main, 15),   // federation_club dmg/delay 36, npc 678g
            (17419, EquipSlot.Main, 25),   // artemiss_wand dmg/delay 42, npc 1436g
            (17420, EquipSlot.Main, 35),   // selenes_wand dmg/delay 53, npc 1583g
            (17421, EquipSlot.Main, 45),   // moonwatch_wand dmg/delay 64, npc 3352g
            (17443, EquipSlot.Main, 55),   // thoths_wand dmg/delay 80, npc 4125g
            (17471, EquipSlot.Main, 70),   // horrent_mace dmg/delay 118, npc 2880g
        },
        [(22, 12)] = new (ushort, byte, byte)[]
        {
            (17580, EquipSlot.Main, 33),   // military_pole dmg/delay 77, npc 4894g
            (17546, EquipSlot.Main, 51),   // vulcans_staff dmg/delay 98, npc 7975g
            (17582, EquipSlot.Main, 71),   // prelatic_pole dmg/delay 137, npc 9996g
        },
    };

    /// The ladder for `job` fighting with `skill` (LSB skill ids), lowest rung first; empty when none.
    public static (ushort item, byte slot, byte lvl)[] For(byte job, byte skill) =>
        All.TryGetValue((job, skill), out var l) ? l : Array.Empty<(ushort, byte, byte)>();
}
