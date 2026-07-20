namespace QuestForge.Test;

public class LeaderBoardTests
{
    [Fact]
    public void Constructor_InitialisesEmptyRankings()
    {
        var leaderBoard = new LeaderBoard();

        Assert.NotNull(leaderBoard.Rankings);
        Assert.Empty(leaderBoard.Rankings);
    }

    [Fact]
    public void AddPlayer_AddsPlayerToRankings()
    {
        var leaderBoard = new LeaderBoard();
        var player = new Player("A", 100, 10, 5);
        player.score = 50;

        leaderBoard.AddPlayer(player);

        Assert.Single(leaderBoard.Rankings);
        Assert.Contains(player, leaderBoard.Rankings);
    }

    [Fact]
    public void AddPlayer_WhenMoreThanMax_RemovesLowestScore()
    {
        var leaderBoard = new LeaderBoard();

        for (int i = 1; i <= 11; i++)
        {
            var player = new Player("Player" + i, 100, 10, 5);
            player.score = i;
            leaderBoard.AddPlayer(player);
        }

        Assert.Equal(LeaderBoard.Max, leaderBoard.Rankings.Count);
        Assert.DoesNotContain(leaderBoard.Rankings, p => p.Name == "Player1");
    }

    [Fact]
    public void AddScore_SetsScoreAndAddsPlayer()
    {
        var leaderBoard = new LeaderBoard();
        var player = new Player("A", 100, 10, 5);

        leaderBoard.AddScore(player, 100);

        Assert.Equal(100, player.score);
        Assert.Contains(player, leaderBoard.Rankings);
    }

    [Fact]
    public void AddScore_WhenPlayerAlreadyExists_UpdatesScore()
    {
        var leaderBoard = new LeaderBoard();
        var player = new Player("A", 100, 10, 5);

        leaderBoard.AddScore(player, 50);
        leaderBoard.AddScore(player, 200);

        Assert.Single(leaderBoard.Rankings);
        Assert.Equal(200, leaderBoard.Rankings.First().score);
    }

    [Fact]
    public void AddScore_SortsPlayersByScoreDescending()
    {
        var leaderBoard = new LeaderBoard();
        var low = new Player("Low", 100, 10, 5);
        var high = new Player("High", 100, 10, 5);
        var middle = new Player("Middle", 100, 10, 5);

        leaderBoard.AddScore(low, 10);
        leaderBoard.AddScore(high, 100);
        leaderBoard.AddScore(middle, 50);

        List<Player> result = leaderBoard.Rankings.ToList();

        Assert.Equal("High", result[0].Name);
        Assert.Equal("Middle", result[1].Name);
        Assert.Equal("Low", result[2].Name);
    }

    [Fact]
    public void AddScore_WhenScoresTie_SortsByName()
    {
        var leaderBoard = new LeaderBoard();
        var bob = new Player("Bob", 100, 10, 5);
        var alice = new Player("Alice", 100, 10, 5);

        leaderBoard.AddScore(bob, 100);
        leaderBoard.AddScore(alice, 100);

        List<Player> result = leaderBoard.Rankings.ToList();

        Assert.Equal("Alice", result[0].Name);
        Assert.Equal("Bob", result[1].Name);
    }

    [Fact]
    public void Initialise_ClearsRankingsAndAddsDefaultScores()
    {
        var leaderBoard = new LeaderBoard();
        leaderBoard.AddScore(new Player("Old", 100, 10, 5), 999);

        leaderBoard.Initialise();

        Assert.Equal(3, leaderBoard.Rankings.Count);
        Assert.Contains(leaderBoard.Rankings, p => p.Name == "A");
        Assert.Contains(leaderBoard.Rankings, p => p.Name == "B");
        Assert.Contains(leaderBoard.Rankings, p => p.Name == "C");
        Assert.DoesNotContain(leaderBoard.Rankings, p => p.Name == "Old");
    }

    [Fact]
    public void ToString_WhenRankingsExist_ReturnsRankedList()
    {
        var leaderBoard = new LeaderBoard();
        var player = new Player("A", 100, 10, 5);

        leaderBoard.AddScore(player, 100);

        string result = leaderBoard.ToString();

        Assert.Contains("1.", result);
        Assert.Contains("A", result);
        Assert.Contains("100", result);
    }
}

