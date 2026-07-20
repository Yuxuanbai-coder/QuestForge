namespace QuestForge.Test;

public class ZoneTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var zone = new Zone("Forest", Difficulty.Medium);

        Assert.Equal("Forest", zone.Name);
        Assert.Equal(Difficulty.Medium, zone.Difficulty);
    }
}

