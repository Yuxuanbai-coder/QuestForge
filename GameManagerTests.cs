namespace QuestForge.Test;

public class GameManagerTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var zoneManager = new ZoneManager();
        var player = new Player("A", 100, 10, 5);

        var gameManager = new GameManager(zoneManager, player);

        Assert.Equal(zoneManager, gameManager.ZoneManager);
        Assert.Equal(player, gameManager.Player);
        Assert.NotNull(gameManager.LeaderBoard);
        Assert.Empty(gameManager.registeredEntities);
        Assert.Equal(1, gameManager.nextEntityId);
    }

    [Fact]
    public void RegisterEntity_AddsEntityAndReturnsId()
    {
        var gameManager = new GameManager(new ZoneManager(), new Player("A", 100, 10, 5));
        var enemy = new Enemy("B", 50, 8, 3, Difficulty.Easy);

        int id = gameManager.RegisterEntity(enemy);

        Assert.Equal(1, id);
        Assert.Equal(enemy, gameManager.registeredEntities[id]);
        Assert.Equal(2, gameManager.nextEntityId);
    }

    [Fact]
    public void UnregisterEntity_WhenEntityExists_RemovesEntity()
    {
        var gameManager = new GameManager(new ZoneManager(), new Player("A", 100, 10, 5));
        var enemy = new Enemy("B", 50, 8, 3, Difficulty.Easy);
        int id = gameManager.RegisterEntity(enemy);

        bool result = gameManager.UnregisterEntity(id);

        Assert.True(result);
        Assert.False(gameManager.registeredEntities.ContainsKey(id));
    }

    [Fact]
    public void UnregisterEntity_WhenEntityDoesNotExist_ReturnsFalse()
    {
        var gameManager = new GameManager(new ZoneManager(), new Player("A", 100, 10, 5));

        bool result = gameManager.UnregisterEntity(999);

        Assert.False(result);
    }

    [Fact]
    public void PeekNextEvent_WhenCurrentZoneHasEvents_ReturnsTopEvent()
    {
        var zoneManager = new ZoneManager();
        var player = new Player("A", 100, 10, 5);
        var zone = new Zone("Forest", Difficulty.Easy);
        var gameEvent = GameEvent.Dialogue("Hello");

        player.CurrentZone = zone;
        zone.Events.Push(gameEvent);

        var gameManager = new GameManager(zoneManager, player);

        GameEvent result = gameManager.PeekNextEvent();

        Assert.Equal(gameEvent, result);
        Assert.Single(zone.Events);
    }

    [Fact]
    public void PeekEvent_ReturnsTopEvent()
    {
        var player = new Player("A", 100, 10, 5);
        var zone = new Zone("Forest", Difficulty.Easy);
        var gameEvent = GameEvent.Dialogue("Hello");
        player.CurrentZone = zone;
        zone.Events.Push(gameEvent);
        var gameManager = new GameManager(new ZoneManager(), player);

        GameEvent result = gameManager.PeekEvent();

        Assert.Equal(gameEvent, result);
    }

    [Fact]
    public void PeekNextEvent_WhenCurrentZoneIsNull_ThrowsInvalidOperationException()
    {
        var player = new Player("A", 100, 10, 5);
        var gameManager = new GameManager(new ZoneManager(), player);

        Assert.Throws<InvalidOperationException>(() => gameManager.PeekNextEvent());
    }

    [Fact]
    public void ApplyEffects_WhenCampfire_IncreasesPlayerHealth()
    {
        var player = new Player("A", 50, 10, 5);
        var gameManager = new GameManager(new ZoneManager(), player);

        bool result = gameManager.ApplyEffects(GameEvent.Campfire());

        Assert.True(result);
        Assert.Equal(70, player.Health);
    }

    [Fact]
    public void ApplyEffects_WhenLoot_AddsItemAndScore()
    {
        var player = new Player("A", 100, 10, 5);
        var gameManager = new GameManager(new ZoneManager(), player);
        var item = new Item("Sword", "Sharp", ItemType.Weapon, Rarity.B, 20, 3);
        var lootEvent = GameEvent.Loot(item);

        bool result = gameManager.ApplyEffects(lootEvent);

        Assert.True(result);
        Assert.Contains(item, player.inventory);
        Assert.Equal(10, player.score);
    }

    [Fact]
    public void SaveRankings_WritesLeaderboardToFile()
    {
        var player = new Player("A", 100, 10, 5);
        var gameManager = new GameManager(new ZoneManager(), player);
        string filePath = Path.GetTempFileName();

        gameManager.LeaderBoard.AddScore(player, 100);

        bool result = gameManager.SaveRankings(filePath);

        Assert.True(result);
        Assert.True(File.Exists(filePath));
        Assert.Contains("A", File.ReadAllText(filePath));

        File.Delete(filePath);
    }

    [Fact]
    public void LoadRankings_WhenFileDoesNotExist_ReturnsEmptyLeaderBoard()
    {
        var gameManager = new GameManager(new ZoneManager(), new Player("A", 100, 10, 5));

        LeaderBoard result = gameManager.LoadRankings("missing-file.json");

        Assert.NotNull(result);
        Assert.Empty(result.Rankings);
    }

    [Fact]
    public void SaveAndLoadRankings_WithPlayerInZone_RestoresCurrentLeaderBoard()
    {
        string filePath = Path.GetTempFileName();
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);
        var zoneB = new Zone("B", Difficulty.Medium);
        zoneManager.AddZone(zoneA, null, null);
        zoneManager.AddZone(zoneB, zoneA, null);

        var player = new Player("A", 100, 10, 5);
        player.CurrentZone = zoneA;
        var gameManager = new GameManager(zoneManager, player);
        gameManager.LeaderBoard.AddScore(player, 100);

        Assert.True(gameManager.SaveRankings(filePath));

        gameManager.LeaderBoard = new LeaderBoard();
        LeaderBoard result = gameManager.LoadRankings(filePath);

        Assert.Same(result, gameManager.LeaderBoard);
        Assert.Contains(result.Rankings, rankedPlayer => rankedPlayer.Name == "A" && rankedPlayer.score == 100);

        File.Delete(filePath);
    }

    [Fact]
    public void ApplyEffects_WhenGameover_RegistersAndSavesPlayerScore()
    {
        string filePath = Path.GetTempFileName();
        var player = new Player("A", 0, 10, 5);
        player.score = 75;
        var gameManager = new GameManager(new ZoneManager(), player);
        gameManager.RankingsFilePath = filePath;

        bool result = gameManager.ApplyEffects(GameEvent.Gameover());

        Assert.True(result);
        Assert.Contains(gameManager.LeaderBoard.Rankings, rankedPlayer => rankedPlayer.Name == "A");
        Assert.Contains("75", File.ReadAllText(filePath));

        File.Delete(filePath);
    }

    [Fact]
    public void RegisterScore_WhenPlayerMakesTopTen_ReturnsTrue()
    {
        var player = new Player("A", 100, 10, 5);
        player.score = 100;

        var gameManager = new GameManager(new ZoneManager(), player);

        bool result = gameManager.RegisterScore(player);

        Assert.True(result);
        Assert.Contains(gameManager.LeaderBoard.Rankings, p => p.Name == "A");
    }

    [Fact]
    public void RegisterScore_WhenPlayerIsNull_ReturnsFalse()
    {
        var gameManager = new GameManager(new ZoneManager(), new Player("A", 100, 10, 5));

        bool result = gameManager.RegisterScore(null!);

        Assert.False(result);
    }

    [Fact]
    public void PrintTopTen_ReturnsLeaderboardString()
    {
        var player = new Player("A", 100, 10, 5);
        var gameManager = new GameManager(new ZoneManager(), player);

        gameManager.LeaderBoard.AddScore(player, 100);

        string result = gameManager.PrintTopTen();

        Assert.Contains("A", result);
        Assert.Contains("100", result);
    }


}

