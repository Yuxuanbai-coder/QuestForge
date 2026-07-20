namespace QuestForge.Test;

public class PlayerScoreComparerTests
{
    [Fact]
    public void Compare_WhenBothPlayersAreNull_ReturnsZero()
    {
        var comparer = new PlayerScoreComparer();

        int result = comparer.Compare(null, null);

        Assert.Equal(0, result);
    }

    [Fact]
    public void Compare_WhenXIsNull_ReturnsPositive()
    {
        var comparer = new PlayerScoreComparer();
        var player = new Player("A", 100, 10, 5);

        int result = comparer.Compare(null, player);

        Assert.True(result > 0);
    }

    [Fact]
    public void Compare_WhenYIsNull_ReturnsNegative()
    {
        var comparer = new PlayerScoreComparer();
        var player = new Player("A", 100, 10, 5);

        int result = comparer.Compare(player, null);

        Assert.True(result < 0);
    }

    [Fact]
    public void Compare_WhenXHasHigherScore_ReturnsNegative()
    {
        var comparer = new PlayerScoreComparer();
        var high = new Player("High", 100, 10, 5);
        var low = new Player("Low", 100, 10, 5);

        high.score = 100;
        low.score = 50;

        int result = comparer.Compare(high, low);

        Assert.True(result < 0);
    }

    [Fact]
    public void Compare_WhenXHasLowerScore_ReturnsPositive()
    {
        var comparer = new PlayerScoreComparer();
        var high = new Player("High", 100, 10, 5);
        var low = new Player("Low", 100, 10, 5);

        high.score = 100;
        low.score = 50;

        int result = comparer.Compare(low, high);

        Assert.True(result > 0);
    }

    [Fact]
    public void Compare_WhenScoresAreEqual_ComparesByName()
    {
        var comparer = new PlayerScoreComparer();
        var alice = new Player("Alice", 100, 10, 5);
        var bob = new Player("Bob", 100, 10, 5);

        alice.score = 100;
        bob.score = 100;

        int result = comparer.Compare(alice, bob);

        Assert.True(result < 0);
    }

    [Fact]
    public void Compare_WhenScoreAndNameAreEqual_ReturnsZero()
    {
        var comparer = new PlayerScoreComparer();
        var first = new Player("A", 100, 10, 5);
        var second = new Player("A", 100, 10, 5);

        first.score = 100;
        second.score = 100;

        int result = comparer.Compare(first, second);

        Assert.Equal(0, result);
    }
}


