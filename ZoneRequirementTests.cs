namespace QuestForge.Test;

public class ZoneRequirementTests
{
    [Fact]
    public void Constructor_SetsRequiredEventsAndItems()
    {
        var requiredEvent = GameEvent.Dialogue("Talk to guard");
        var requiredItem = new Item("Key", "Opens door", ItemType.Weapon, Rarity.C, 1, 1);

        var requiredEvents = new List<GameEvent> { requiredEvent };
        var requiredItems = new List<Item> { requiredItem };

        var requirement = new ZoneRequirement(requiredEvents, requiredItems);

        Assert.Equal(requiredEvents, requirement.RequiredEvents);
        Assert.Equal(requiredItems, requirement.RequiredItems);
        Assert.Contains(requiredEvent, requirement.RequiredEvents);
        Assert.Contains(requiredItem, requirement.RequiredItems);
    }

    [Fact]
    public void Constructor_WhenListsAreEmpty_SetsEmptyLists()
    {
        var requiredEvents = new List<GameEvent>();
        var requiredItems = new List<Item>();

        var requirement = new ZoneRequirement(requiredEvents, requiredItems);

        Assert.Empty(requirement.RequiredEvents);
        Assert.Empty(requirement.RequiredItems);
    }
}

