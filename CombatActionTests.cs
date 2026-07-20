namespace QuestForge.Test;

public class CombatActionTests
{
    [Fact]
    public void ToString_ReturnsSourceNameAndActionType()
    {
        var player = new Player("A", 100, 10, 5);
        var action = new CombatAction(CombatActionType.Defend, player);

        string result = action.ToString();

        Assert.Contains("A", result);
        Assert.Contains("Defend", result);
    }
}

