public enum EventType
{
    Combat, Loot, UseItem, Campfire, Dialogue, Gameover
}

// Represents an event that can occur during the game.
public class GameEvent
{
    public EventType Type {get; set;}
    public string Description {get; set;}
    public Difficulty CombatDifficulty {get; set;}
    public Item? LootItem {get; set;}
    public Item? UsedItem {get; set;}

    // Creates a game event with a type and description.
    public GameEvent(EventType type, string description)
    {
        Type = type;
        Description = description;
    }
    // Creates a dialogue event.
    public static GameEvent Dialogue(string text)
    {
        return new GameEvent(EventType.Dialogue, text);
    }
    // Creates a combat event for the given difficulty.
    public static GameEvent Combat(Difficulty difficulty)
    {
        return new GameEvent(EventType.Combat, $"A {difficulty} enemy appears!") {CombatDifficulty = difficulty};
    }
    // Creates a loot event containing an item.
    public static GameEvent Loot(Item item)
    {
        return new GameEvent(EventType.Loot, $"You found a {item.Name}!") {LootItem = item};
    }
    // Creates an event for using an item.
    public static GameEvent UseItem(Item item)
    {
        return new GameEvent(EventType.UseItem, $"You used a {item.Name}.") {UsedItem = item};
    }
    // Creates a campfire healing event.
    public static GameEvent Campfire()
    {
        return new GameEvent(EventType.Campfire, "You rest at a campfire and recover health.");
    }
    // Creates a game-over event.
    public static GameEvent Gameover()
    {
        return new GameEvent(EventType.Gameover, "Game Over! You have been defeated.");
    }
}
