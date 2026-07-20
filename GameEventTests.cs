namespace QuestForge.Test;

public class GameEventTests
{
    [Fact]
    public void Constructor_SetsTypeAndDescription()
    {
        var gameEvent = new GameEvent(EventType.Dialogue, "Hello");

        Assert.Equal(EventType.Dialogue, gameEvent.Type);
        Assert.Equal("Hello", gameEvent.Description);
    }

    [Fact]
    public void Dialogue_CreatesDialogueEvent()
    {
        GameEvent gameEvent = GameEvent.Dialogue("Hello adventurer");

        Assert.Equal(EventType.Dialogue, gameEvent.Type);
        Assert.Equal("Hello adventurer", gameEvent.Description);
    }

    [Fact]
    public void Combat_CreatesCombatEventWithDifficulty()
    {
        GameEvent gameEvent = GameEvent.Combat(Difficulty.Hard);

        Assert.Equal(EventType.Combat, gameEvent.Type);
        Assert.Equal(Difficulty.Hard, gameEvent.CombatDifficulty);
        Assert.Contains("Hard", gameEvent.Description);
    }

    [Fact]
    public void Loot_CreatesLootEventWithItem()
    {
        var item = new Item("Sword", "Sharp blade", ItemType.Weapon, Rarity.A, 50, 5);

        GameEvent gameEvent = GameEvent.Loot(item);

        Assert.Equal(EventType.Loot, gameEvent.Type);
        Assert.Equal(item, gameEvent.LootItem);
        Assert.Contains("Sword", gameEvent.Description);
    }

    [Fact]
    public void UseItem_CreatesUseItemEventWithItem()
    {
        var item = new Item("Potion", "Healing", ItemType.Potion, Rarity.C, 10, 1);

        GameEvent gameEvent = GameEvent.UseItem(item);

        Assert.Equal(EventType.UseItem, gameEvent.Type);
        Assert.Equal(item, gameEvent.UsedItem);
    }

    [Fact]
    public void Campfire_CreatesCampfireEvent()
    {
        GameEvent gameEvent = GameEvent.Campfire();

        Assert.Equal(EventType.Campfire, gameEvent.Type);
        Assert.Contains("campfire", gameEvent.Description);
    }

    [Fact]
    public void Gameover_CreatesGameoverEvent()
    {
        GameEvent gameEvent = GameEvent.Gameover();

        Assert.Equal(EventType.Gameover, gameEvent.Type);
        Assert.Contains("Game Over", gameEvent.Description);
    }
}

