namespace QuestForge.Test;

public class EnemyTests
{
    [Fact]
    public void Constructor_SetsProperties()
   {
        var enemy = new Enemy("B", 50, 10, 5, Difficulty.Medium);

        Assert.Equal("B", enemy.Name);
        Assert.Equal(50, enemy.Health);
        Assert.Equal(10, enemy.Attack);
        Assert.Equal(5, enemy.Defence);
        Assert.Equal(Difficulty.Medium, enemy.Difficulty);
   }
   [Fact]
    public void Constructor_SetsDefaultPossibleActions()
    {
        var enemy = new Enemy("B", 50, 10, 5, Difficulty.Medium);

        Assert.Contains(CombatActionType.Attack, enemy.PossibleActions);
        Assert.Contains(CombatActionType.Defend, enemy.PossibleActions);
        Assert.Equal(2, enemy.PossibleActions.Count);
    }
    [Fact]
    public void ToString_ReturnsEnemyDetails()
    {
        var enemy = new Enemy("B", 50, 10, 5, Difficulty.Medium);

        string result = enemy.ToString();

        Assert.Contains("B", result);
        Assert.Contains("50", result);
        Assert.Contains("10", result);
        Assert.Contains("5", result);
        Assert.Contains("Medium", result);
    }
    [Fact]
    public void IsAlive_WhenHealthAboveZero_ReturnsTrue()
    {
        var enemy = new Enemy("B", 1, 10, 5, Difficulty.Easy);

        bool result = enemy.IsAlive();

        Assert.True(result);
    }
    [Fact]
    public void IsAlive_WhenHealthZero_ReturnsFalse()
    {
        var enemy = new Enemy("B", 0, 10, 5, Difficulty.Hard);

        bool result = enemy.IsAlive();

        Assert.False(result);
    }
}

