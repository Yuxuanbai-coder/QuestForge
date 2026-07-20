namespace QuestForge.Test;

public class ItemTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var item = new Item("Sword", "Sharp blade", ItemType.Weapon, Rarity.A, 50, 5);

        Assert.Equal("Sword", item.Name);
        Assert.Equal("Sharp blade", item.Description);
        Assert.Equal(ItemType.Weapon, item.Type);
        Assert.Equal(Rarity.A, item.Rarity);
        Assert.Equal(50, item.Value);
        Assert.Equal(5, item.Weight);
    }

    [Fact]
    public void ToString_ReturnsItemDetails()
    {
        var item = new Item("Sword", "Sharp blade", ItemType.Weapon, Rarity.A, 50, 5);

        string result = item.ToString();

        Assert.Contains("Sword", result);
        Assert.Contains("Sharp blade", result);
        Assert.Contains("Weapon", result);
        Assert.Contains("A", result);
        Assert.Contains("50", result);
        Assert.Contains("5", result);
    }

    [Fact]
    public void MakeLoot_WhenRarityC_ReturnsCLoot()
    {
        Item item = Item.MakeLoot(Rarity.C);

        Assert.Equal(Rarity.C, item.Rarity);
        Assert.Contains(item.Name, new[] { "Rusty Sword", "Worn Shield", "Old Potion" });
        Assert.Contains(item.Type, new[] { ItemType.Weapon, ItemType.Armor, ItemType.Potion });
    }

    [Fact]
    public void MakeLoot_WhenRarityB_ReturnsBLoot()
    {
        Item item = Item.MakeLoot(Rarity.B);

        Assert.Equal(Rarity.B, item.Rarity);
        Assert.Contains(item.Name, new[] { "Steel Sword", "Sturdy Shield", "Healing Potion" });
        Assert.Contains(item.Type, new[] { ItemType.Weapon, ItemType.Armor, ItemType.Potion });
    }

    [Fact]
    public void MakeLoot_WhenRarityA_ReturnsALoot()
    {
        Item item = Item.MakeLoot(Rarity.A);

        Assert.Equal(Rarity.A, item.Rarity);
        Assert.Contains(item.Name, new[] { "Enchanted Sword", "Reinforced Shield", "Elixir of Strength" });
        Assert.Contains(item.Type, new[] { ItemType.Weapon, ItemType.Armor, ItemType.Potion });
    }

    [Fact]
    public void MakeLoot_WhenRarityS_ReturnsSLoot()
    {
        Item item = Item.MakeLoot(Rarity.S);

        Assert.Equal(Rarity.S, item.Rarity);
        Assert.Contains(item.Name, new[] { "Legendary Sword", "Mythical Shield", "Potion of Immortality" });
        Assert.Contains(item.Type, new[] { ItemType.Weapon, ItemType.Armor, ItemType.Potion });
    }
}

