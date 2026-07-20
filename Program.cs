using System.Diagnostics;

// Runs performance, memory, and plotting tests for QuestForge.
public class Program
{
    // Runs every performance test and creates the result plots.
    public static void Main(string[] args)
    {
        Console.WriteLine("==== QuestForge Performance Tests ====");
        Console.WriteLine();

        List<PerformanceResult> results = [];

        TestZoneManager(results);
        TestLootAndUseItem(results);
        TestCombatLogSearch(results);
        CreatePlots(results);

        Console.WriteLine("==== Finished ====");
    }

    // Measures zone insertion time and memory usage.
    public static void TestZoneManager(List<PerformanceResult> results)
    {
        Console.WriteLine("ZoneManager: add zones into the middle");

        int[] sizes = { 10, 100, 1_000, 10_000, 50_000 };

        foreach(int size in sizes)
        {
            ZoneManager zoneManager = new ZoneManager();

            Zone firstZone = new Zone("Zone 0", Difficulty.Easy);
            zoneManager.AddZone(firstZone, null, null);

            long memoryBefore = GC.GetTotalMemory(true);
            Stopwatch stopwatch = Stopwatch.StartNew();

            for(int i = 1; i < size; i++)
            {
                Zone newZone = new Zone("Zone " + i, Difficulty.Easy);

                Zone middleZone = FindMiddleZone(zoneManager);
                Zone? previousZone = middleZone.PrevZone;

                if(previousZone == null)
                {
                    zoneManager.AddZone(newZone, null, middleZone);
                }
                else
                {
                    zoneManager.AddZone(newZone, previousZone, middleZone);
                }
            }

            stopwatch.Stop();
            long memoryAfter = GC.GetTotalMemory(true);
            long memoryUsed = memoryAfter - memoryBefore;

            Console.WriteLine(size + " zones: " + stopwatch.ElapsedMilliseconds + " ms");
            Console.WriteLine("Memory used: " + memoryUsed + " bytes");

            results.Add(new PerformanceResult("ZoneManager", size, stopwatch.ElapsedMilliseconds, memoryUsed));
        }

        Console.WriteLine();
    }

    // Measures loot and item-use time and memory usage.
    public static void TestLootAndUseItem(List<PerformanceResult> results)
    {
        Console.WriteLine("Loot item, then use item");

        int[] sizes = { 10, 100, 1_000, 10_000, 50_000 };

        foreach(int size in sizes)
        {
            Player player = new Player("A", 100, 10, 5);
            GameManager gameManager = new GameManager(new ZoneManager(), player);

            long memoryBefore = GC.GetTotalMemory(true);
            Stopwatch stopwatch = Stopwatch.StartNew();

            for(int i = 0; i < size; i++)
            {
                Item potion = new Item("Potion " + i, "Healing potion", ItemType.Potion, Rarity.C, 10, 1);

                GameEvent lootEvent = GameEvent.Loot(potion);
                gameManager.ApplyEffects(lootEvent);

                player.Health = player.Health + 20;
                player.RemoveItemFromInventory(potion);
            }

            stopwatch.Stop();
            long memoryAfter = GC.GetTotalMemory(true);
            long memoryUsed = memoryAfter - memoryBefore;

            Console.WriteLine(size + " loot/use item actions: " + stopwatch.ElapsedMilliseconds + " ms");
            Console.WriteLine("Memory used: " + memoryUsed + " bytes");

            results.Add(new PerformanceResult("LootAndUseItem", size, stopwatch.ElapsedMilliseconds, memoryUsed));
        }

        Console.WriteLine();
    }

    // Measures combat-log search time and memory usage.
    public static void TestCombatLogSearch(List<PerformanceResult> results)
    {
        Console.WriteLine("Combat log search");

        double[] hpValues = { 10_000, 100_000, 1_000_000, 10_000_000, 100_000_000 };

        foreach(double hp in hpValues)
        {
            CombatManager combatManager = new CombatManager();
            Player player = new Player("A", 100, 10_000, 0);
            Enemy enemy = new Enemy("B", hp, 0, 0, Difficulty.Hard);

            CreateBigCombatLog(combatManager, player, enemy);

            long memoryBefore = GC.GetTotalMemory(true);
            Stopwatch stopwatch = Stopwatch.StartNew();

            string log = combatManager.GetLog();
            string searchText = "Enemy went below 5000 HP on turn ";

            string[] splitBySearchText = log.Split(searchText);
            string textAfterSearchText = splitBySearchText[1];
            string[] lines = textAfterSearchText.Split('\n');
            string turnText = lines[0];
            int turnNumber = int.Parse(turnText);

            stopwatch.Stop();
            long memoryAfter = GC.GetTotalMemory(true);
            long memoryUsed = memoryAfter - memoryBefore;

            Console.WriteLine(hp + " HP log searched: " + stopwatch.ElapsedMilliseconds + " ms");
            Console.WriteLine("Memory used: " + memoryUsed + " bytes");
            Console.WriteLine("Below 5000 HP on turn: " + turnNumber);

            results.Add(new PerformanceResult("CombatLogSearch", (long)hp, stopwatch.ElapsedMilliseconds, memoryUsed));
        }

        Console.WriteLine();
    }

    // Finds and returns the middle zone in the zone list.
    public static Zone FindMiddleZone(ZoneManager zoneManager)
    {
        int middleIndex = zoneManager.zones.Count / 2;
        int currentIndex = 0;

        foreach(Zone zone in zoneManager.zones)
        {
            if(currentIndex == middleIndex)
            {
                return zone;
            }

            currentIndex++;
        }

        return zoneManager.zones.Last!.Value;
    }

    // Creates a large combat log for search testing.
    public static void CreateBigCombatLog(CombatManager combatManager, Player player, Enemy enemy)
    {
        int turn = 0;

        while(enemy.Health > 0)
        {
            turn++;

            CombatAction attack = new CombatAction(CombatActionType.Attack, player);
            combatManager.ApplyAction(attack, player, enemy);

            combatManager.CombatLog.AppendLine("Turn " + turn + ": enemy HP = " + enemy.Health);

            if(enemy.Health < 5_000)
            {
                combatManager.CombatLog.AppendLine("Enemy went below 5000 HP on turn " + turn);
                break;
            }
        }
    }

    // Creates separate time and memory plots for each test.
    public static void CreatePlots(List<PerformanceResult> results)
    {
        string[] testNames = { "ZoneManager", "LootAndUseItem", "CombatLogSearch" };

        foreach(string testName in testNames)
        {
            List<PerformanceResult> testResults = results
                .Where(result => result.TestName == testName)
                .ToList();

            double[] inputSizes = testResults
                .Select(result => (double)result.InputSize)
                .ToArray();

            double[] times = testResults
                .Select(result => (double)result.TimeMilliseconds)
                .ToArray();

            double[] memory = testResults
                .Select(result => (double)result.MemoryBytes)
                .ToArray();

            ScottPlot.Plot timePlot = new ScottPlot.Plot();
            timePlot.Add.Scatter(inputSizes, times);
            timePlot.Title(testName + " Time");
            timePlot.XLabel("Input Size");
            timePlot.YLabel("Time (Milliseconds)");

            string timeFileName = testName.ToLower() + "-time.png";
            timePlot.SavePng(timeFileName, 1000, 600);

            ScottPlot.Plot memoryPlot = new ScottPlot.Plot();
            memoryPlot.Add.Scatter(inputSizes, memory);
            memoryPlot.Title(testName + " Memory");
            memoryPlot.XLabel("Input Size");
            memoryPlot.YLabel("Memory (Bytes)");

            string memoryFileName = testName.ToLower() + "-memory.png";
            memoryPlot.SavePng(memoryFileName, 1000, 600);

            Console.WriteLine("Saved " + timeFileName);
            Console.WriteLine("Saved " + memoryFileName);
        }

        Console.WriteLine();
    }
}

// Stores one measured performance result.
public class PerformanceResult
{
    public string TestName { get; set; }
    public long InputSize { get; set; }
    public long TimeMilliseconds { get; set; }
    public long MemoryBytes { get; set; }

    // Creates a performance result for one test size.
    public PerformanceResult(string testName, long inputSize, long timeMilliseconds, long memoryBytes)
    {
        TestName = testName;
        InputSize = inputSize;
        TimeMilliseconds = timeMilliseconds;
        MemoryBytes = memoryBytes;
    }
}
