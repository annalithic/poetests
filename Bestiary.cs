using PoeFormats;
using PoeFormats.Rows;

namespace PoeTests {
    internal class Bestiary {

        static string ShortId(MonsterVariety m) {
            return m.id.Replace("Metadata/Monsters/", "").TrimEnd('_');
        }

        public static void ListMonsters(string dataFolder = @"C:\Extracted\PathOfExile\0.4.0\data\balance") {
            Database d = new Database(dataFolder);

            foreach(var monster in d.GetAll<MonsterVariety>()) {
                Console.WriteLine(monster.id);
            }
        }

        //public static void Packs(string dataFolder = @"E:\Extracted\PathOfExile2\0.2.1b\data") {
        //    var worldAreaPacks = new Dictionary<WorldArea, List<MonsterPack>>();
        //    var packEntries = new Dictionary<MonsterPack, List<MonsterPackEntry>>();

        //    Database d = new Database(dataFolder);
        //    foreach (var entry in d.GetAll<MonsterPackEntry>()) {
        //        if (entry.monsterVarietiesKey == null) continue;
        //        if (!packEntries.ContainsKey(entry.monsterPacksKey)) packEntries[entry.monsterPacksKey] = new List<MonsterPackEntry>();
        //        packEntries[entry.monsterPacksKey].Add(entry);
        //    }
        //    foreach(var pack in d.GetAll<MonsterPack>()) {
        //        foreach(var area in pack.worldAreas) {
        //            if(!worldAreaPacks.ContainsKey(area))  worldAreaPacks[area] = new List<MonsterPack>();
        //            worldAreaPacks[area].Add(pack);
        //        }
        //    }

        //    foreach(var area in d.GetAll<WorldArea>()) {
        //        if (!worldAreaPacks.ContainsKey(area)) continue;
        //        Console.WriteLine($"{area.name} ({area.id})\n");
        //        foreach(var pack in worldAreaPacks[area]) {
        //            int packWeight = 0;
        //            for (int i = 0; i < pack.worldAreas.Length; i++) {
        //                if (pack.worldAreas[i] == area) {
        //                    packWeight = pack.unk2[Math.Min(i, pack.unk2.Length - 1)];
        //                    break;
        //                }
        //            }

        //            string packSize = pack.minCount == pack.maxCount ? pack.minCount.ToString() : $"{pack.minCount}-{pack.maxCount}";
        //            Console.WriteLine($"  {pack.id} (weight {packWeight}) {pack.unk4}");
        //            if(pack.bossMonsters != null) {
        //                foreach (var boss in pack.bossMonsters) Console.WriteLine($"    {pack.bossMonsterSpawnChance}% {pack.bossCount}x {boss.name} ({ShortId(boss)}) BOSS");
        //            }
        //            //no idea what these are. not rare monster additions. saw rare zombie in a pack of fungal wolves so what caused that?
        //            //if (pack.additionalMonsters != null) {
        //            //    for (int i = 0; i < pack.additionalMonsters.Length; i++) {
        //            //        Console.WriteLine($"    {pack.additionalCounts[i]}x {pack.additionalMonsters[i].name} ({ShortId(pack.additionalMonsters[i])})");
        //            //    }
        //            //}
        //            if (packEntries.ContainsKey(pack)) {
        //                var entries = packEntries[pack];
        //                if (entries.Count == 1) {
        //                    Console.WriteLine($"    {packSize} {entries[0].monsterVarietiesKey.name} ({ShortId(entries[0].monsterVarietiesKey)})");
        //                } else {
        //                    Console.WriteLine("    " + packSize + ":");
        //                    foreach (var entry in entries) {
        //                        Console.WriteLine($"      {entry.unk2}% {entry.monsterVarietiesKey.name} ({ShortId(entry.monsterVarietiesKey)})");
        //                    }
        //                }
        //            }

        //            Console.WriteLine();

        //        }
        //        Console.WriteLine("\n\n");

        //    }

        //    Console.WriteLine("NO AREA\n");

        //    foreach (var pack in d.GetAll<MonsterPack>()) {
        //        if (pack.worldAreas.Length > 0) continue;
        //        string packSize = pack.minCount == pack.maxCount ? pack.minCount.ToString() : $"{pack.minCount}-{pack.maxCount}";
        //        Console.WriteLine($"  {pack.id} {pack.unk4}");
        //        if (pack.bossMonsters != null) {
        //            foreach (var boss in pack.bossMonsters) Console.WriteLine($"    {pack.bossMonsterSpawnChance}% {pack.bossCount}x {boss.name} ({ShortId(boss)}) BOSS");
        //        }
        //        //no idea what these are. not rare monster additions. saw rare zombie in a pack of fungal wolves so what caused that?
        //        //if (pack.additionalMonsters != null) {
        //        //    for (int i = 0; i < pack.additionalMonsters.Length; i++) {
        //        //        Console.WriteLine($"    {pack.additionalCounts[i]}x {pack.additionalMonsters[i].name} ({ShortId(pack.additionalMonsters[i])})");
        //        //    }
        //        //}
        //        if (packEntries.ContainsKey(pack)) {
        //            if (packEntries[pack].Count == 1) {
        //                Console.WriteLine($"    {packSize} {packEntries[pack][0].monsterVarietiesKey.name} ({ShortId(packEntries[pack][0].monsterVarietiesKey)})");
        //            } else {
        //                Console.WriteLine("    " + packSize + ":");
        //                foreach (var entry in packEntries[pack]) {
        //                    Console.WriteLine($"      {entry.unk2}% {entry.monsterVarietiesKey.name} ({ShortId(entry.monsterVarietiesKey)})");
        //                }
        //            }
        //        }

        //        Console.WriteLine();
        //    }

        //}

        public static void ListDatRowCounts(string directory) {
            foreach (string path in Directory.EnumerateFiles(directory, "*.dat64")) {
                Dat d = new Dat(path);
                Console.WriteLine($"{Path.GetFileNameWithoutExtension(path)}@{d.rowCount}@{d.rowWidth}");
            }
        }
    }
}
