namespace QuestForge.Test;

public class SampleGameTests
{
    [Fact]
    public void CompleteSampleGame_PlayerWinsAndScoreIsSaved()
    {
        string rankingsFile = Path.GetTempFileName();

        ZoneManager zoneManager = new ZoneManager();
        Zone village = new Zone("Village", Difficulty.Easy);
        Zone forest = new Zone("Forest", Difficulty.Medium);
        Zone castle = new Zone("Castle", Difficulty.Hard);

        zoneManager.AddZone(village, null, null);
        zoneManager.AddZone(forest, village, null);
        zoneManager.AddZone(castle, forest, null);

        Item castleKey = new Item("Castle Key", "Opens the castle.", ItemType.Weapon, Rarity.A, 100, 1);
        zoneManager.AddRequirement(castle, new List<GameEvent>(), new List<Item> { castleKey });

        Player player = new Player("Hero", 100, 50, 5);
        player.CurrentZone = village;

        GameManager gameManager = new GameManager(zoneManager, player);
        gameManager.RankingsFilePath = rankingsFile;

        Item potion = new Item("Potion", "Restores health.", ItemType.Potion, Rarity.C, 10, 1);
        player.AddItemToInventory(potion);
        player.Health = 50;

        Assert.True(gameManager.ApplyEffects(GameEvent.UseItem(potion)));
        Assert.Equal(70, player.Health);
        Assert.True(player.InterruptUsed);
        Assert.DoesNotContain(potion, player.inventory);

        Assert.True(player.MovePlayer(zoneManager, "Forest"));
        Assert.False(player.InterruptUsed);

        zoneManager.PushEvent(forest, GameEvent.Loot(castleKey));
        Assert.Equal(EventType.Loot, gameManager.PeekEvent().Type);

        GameEvent? forestEvent = zoneManager.PopNextEvent(forest);
        Assert.NotNull(forestEvent);
        Assert.True(gameManager.ApplyEffects(forestEvent));
        Assert.Contains(castleKey, player.inventory);

        Assert.True(player.MovePlayer(zoneManager, "Castle"));

        CombatManager combatManager = new CombatManager();
        Enemy boss = new Enemy("Boss", 40, 10, 5, Difficulty.Hard);

        combatManager.QueueCombatAction(new CombatAction(CombatActionType.Attack, player), player);
        GameEvent? combatResult = combatManager.PlayCombatRound(player, boss);

        Assert.NotNull(combatResult);
        Assert.Equal(EventType.Loot, combatResult.Type);
        Assert.False(boss.IsAlive());
        Assert.Contains("Enemy defeated", combatManager.GetLog());

        Assert.True(gameManager.ApplyEffects(combatResult));
        Assert.Equal(20, player.score);

        Assert.True(gameManager.RegisterScore(player));
        Assert.True(gameManager.SaveRankings(rankingsFile));

        GameManager newSession = new GameManager(zoneManager, new Player("New Hero", 100, 10, 5));
        LeaderBoard loadedLeaderBoard = newSession.LoadRankings(rankingsFile);

        Assert.Contains(loadedLeaderBoard.Rankings, rankedPlayer =>
            rankedPlayer.Name == "Hero" && rankedPlayer.score == 20);

        File.Delete(rankingsFile);
    }
}
