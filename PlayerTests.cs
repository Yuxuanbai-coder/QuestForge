namespace QuestForge.Test;

public class PlayerTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var player = new Player("A", 100, 10, 5);

        Assert.Equal("A", player.Name);
        Assert.Equal(100, player.Health);
        Assert.Equal(10, player.Attack);
        Assert.Equal(5, player.Defence);
        Assert.Equal(0, player.score);
        Assert.Empty(player.inventory);
        Assert.Empty(player.clearedEvents);
        Assert.Null(player.CurrentZone);
        Assert.False(player.InterruptUsed);
    }

    [Fact]
    public void AddItemToInventory_WhenSpaceAvailable_AddsItem()
    {
        var player = new Player("A", 100, 10, 5);
        var item = new Item("Sword", "Sharp blade", ItemType.Weapon, Rarity.B, 20, 3);

        bool result = player.AddItemToInventory(item);

        Assert.True(result);
        Assert.Single(player.inventory);
        Assert.Contains(item, player.inventory);
    }
    
    [Fact]
    public void AddItemToInventory_WhenInventoryFull_ReturnsFalse()
    {
        var player = new Player("A", 100, 10, 5);

        for (int i = 0; i < Player.MaxInventorySize; i++)
        {
            player.AddItemToInventory(new Item("Item" + i, "Test", ItemType.Potion, Rarity.C, 1, 1));
        }

        var extraItem = new Item("Extra", "Test", ItemType.Potion, Rarity.C, 1, 1);

        bool result = player.AddItemToInventory(extraItem);

        Assert.False(result);
        Assert.Equal(Player.MaxInventorySize, player.inventory.Count);
        Assert.DoesNotContain(extraItem, player.inventory);
    }

    [Fact]
    public void RemoveItemFromInventory_WhenItemExists_RemovesItem()
    {
        var player = new Player("A", 100, 10, 5);
        var item = new Item("Sword", "Sharp blade", ItemType.Weapon, Rarity.B, 20, 3);
        player.AddItemToInventory(item);

        bool result = player.RemoveItemFromInventory(item);

        Assert.True(result);
        Assert.Empty(player.inventory);
    }

    [Fact]
    public void RemoveItemFromInventory_WhenItemDoesNotExist_ReturnsFalse()
    {
        var player = new Player("A", 100, 10, 5);
        var item = new Item("Sword", "Sharp blade", ItemType.Weapon, Rarity.B, 20, 3);

        bool result = player.RemoveItemFromInventory(item);

        Assert.False(result);
    }

    [Fact]
    public void RemoveItemFromInventory_WhenItemIsNull_ReturnsFalse()
    {
        var player = new Player("A", 100, 10, 5);

        bool result = player.RemoveItemFromInventory(null!);

        Assert.False(result);
    }

    [Fact]
    public void FindItemInInventory_WhenNameMatches_ReturnsMatchingItems()
    {
        var player = new Player("A", 100, 10, 5);
        var sword1 = new Item("Iron Sword", "Test", ItemType.Weapon, Rarity.B, 20, 3);
        var sword2 = new Item("Steel Sword", "Test", ItemType.Weapon, Rarity.A, 50, 5);
        var shield = new Item("Shield", "Test", ItemType.Armor, Rarity.C, 10, 4);

        player.AddItemToInventory(sword1);
        player.AddItemToInventory(sword2);
        player.AddItemToInventory(shield);

        List<Item> result = player.FindItemInInventory("Sword");

        Assert.Equal(2, result.Count);
        Assert.Contains(sword1, result);
        Assert.Contains(sword2, result);
        Assert.DoesNotContain(shield, result);
    }

    [Fact]
    public void FindItemInInventory_WhenNameDoesNotMatch_ReturnsEmptyList()
    {
        var player = new Player("A", 100, 10, 5);
        var sword = new Item("Sword", "Test", ItemType.Weapon, Rarity.B, 20, 3);
        player.AddItemToInventory(sword);

        List<Item> result = player.FindItemInInventory("Potion");

        Assert.Empty(result);
    }

    [Fact]
    public void AddScore_AddsPointsAndReturnsNewScore()
    {
        var player = new Player("A", 100, 10, 5);

        double result = player.AddScore(25);

        Assert.Equal(25, result);
        Assert.Equal(25, player.score);
    }

    [Fact]
    public void ToString_ReturnsPlayerDetails()
    {
        var player = new Player("A", 100, 10, 5);

        string result = player.ToString();

        Assert.Contains("A", result);
        Assert.Contains("100", result);
        Assert.Contains("10", result);
        Assert.Contains("5", result);
        Assert.Contains("Score", result);
        Assert.Contains("0/20", result);
    }
    
    [Fact]
    public void CanMove_WhenCurrentZoneIsNull_ReturnsFalse()
    {
        var player = new Player("A", 100, 10, 5);
        var zoneManager = new ZoneManager();

        bool result = player.CanMove(zoneManager, "B");

        Assert.False(result);
    }

    [Fact]
    public void CanMove_WhenDestinationDoesNotExist_ReturnsFalse()
    {
        var player = new Player("A", 100, 10, 5);
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);

        zoneManager.AddZone(zoneA, null, null);
        player.CurrentZone = zoneA;

        bool result = player.CanMove(zoneManager, "Missing");

        Assert.False(result);
    }

    [Fact]
    public void CanMove_WhenDestinationIsAdjacentAndHasNoRequirements_ReturnsTrue()
    {
        var player = new Player("A", 100, 10, 5);
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);
        var zoneB = new Zone("B", Difficulty.Medium);

        zoneManager.AddZone(zoneA, null, null);
        zoneManager.AddZone(zoneB, zoneA, null);
        player.CurrentZone = zoneA;

        bool result = player.CanMove(zoneManager, "B");

        Assert.True(result);
    }

    [Fact]
    public void CanMove_WhenDestinationIsNotAdjacent_ReturnsFalse()
    {
        var player = new Player("A", 100, 10, 5);
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);
        var zoneB = new Zone("B", Difficulty.Medium);
        var zoneC = new Zone("C", Difficulty.Hard);

        zoneManager.AddZone(zoneA, null, null);
        zoneManager.AddZone(zoneB, zoneA, null);
        zoneManager.AddZone(zoneC, zoneB, null);
        player.CurrentZone = zoneA;

        bool result = player.CanMove(zoneManager, "C");

        Assert.False(result);
    }

    [Fact]
    public void CanMove_WhenRequiredItemExists_ReturnsTrue()
    {
        var player = new Player("A", 100, 10, 5);
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);
        var zoneB = new Zone("B", Difficulty.Medium);
        var key = new Item("Key", "Opens gate", ItemType.Weapon, Rarity.C, 1, 1);

        zoneManager.AddZone(zoneA, null, null);
        zoneManager.AddZone(zoneB, zoneA, null);
        zoneManager.AddRequirement(zoneB, new List<GameEvent>(), new List<Item> { key });

        player.CurrentZone = zoneA;
        player.AddItemToInventory(key);

        bool result = player.CanMove(zoneManager, "B");

        Assert.True(result);
    }

    [Fact]
    public void MovePlayer_WhenCanMove_UpdatesCurrentZoneAndResetsInterrupt()
    {
        var player = new Player("A", 100, 10, 5);
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);
        var zoneB = new Zone("B", Difficulty.Medium);

        zoneManager.AddZone(zoneA, null, null);
        zoneManager.AddZone(zoneB, zoneA, null);

        player.CurrentZone = zoneA;
        player.InterruptUsed = true;

        bool result = player.MovePlayer(zoneManager, "B");

        Assert.True(result);
        Assert.Equal(zoneB, player.CurrentZone);
        Assert.False(player.InterruptUsed);
    }

    [Fact]
    public void MovePlayer_WhenCannotMove_ReturnsFalse()
    {
        var player = new Player("A", 100, 10, 5);
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);

        zoneManager.AddZone(zoneA, null, null);
        player.CurrentZone = zoneA;

        bool result = player.MovePlayer(zoneManager, "Missing");

        Assert.False(result);
        Assert.Equal(zoneA, player.CurrentZone);
    }

    [Fact]
    public void Interrupt_WhenPotionInInventory_HealsAndMarksUsed()
    {
        var player = new Player("A", 50, 10, 5);
        var zoneManager = new ZoneManager();
        var potion = new Item("Potion", "Heal", ItemType.Potion, Rarity.C, 1, 1);

        player.AddItemToInventory(potion);

        bool result = player.Interrupt(zoneManager, potion);

        Assert.True(result);
        Assert.Equal(70, player.Health);
        Assert.True(player.InterruptUsed);
        Assert.DoesNotContain(potion, player.inventory);
    }

    [Fact]
    public void Interrupt_WhenGameEventUsedTwice_OnlyAllowsFirstUse()
    {
        var player = new Player("A", 50, 10, 5);
        var zoneManager = new ZoneManager();
        var potion = new Item("Potion", "Heal", ItemType.Potion, Rarity.C, 1, 1);
        var useItemEvent = GameEvent.UseItem(potion);

        player.AddItemToInventory(potion);

        Assert.True(player.Interrupt(zoneManager, useItemEvent));
        Assert.False(player.Interrupt(zoneManager, useItemEvent));
        Assert.Equal(70, player.Health);
    }

    [Fact]
    public void Interrupt_WhenItemNotInInventory_ReturnsFalse()
    {
        var player = new Player("A", 50, 10, 5);
        var zoneManager = new ZoneManager();
        var potion = new Item("Potion", "Heal", ItemType.Potion, Rarity.C, 1, 1);

        bool result = player.Interrupt(zoneManager, potion);

        Assert.False(result);
        Assert.Equal(50, player.Health);
    }
}

