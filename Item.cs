public enum ItemType
{
    Weapon, Armor, Potion
}
public enum Rarity
{
    C, B, A, S
}

// Represents an item that can be collected and used by a player.
public class Item
{
    public string Name{get; set;}
    public string Description {get; set;}
    public ItemType Type{get; set;}
    public Rarity Rarity{get; set;}
    public double Value{get; set;}
    public double Weight{get; set;} 

    // Creates an item with its description, type, rarity, value, and weight.
    public Item(string name, string description, ItemType type, Rarity rarity, double value, double weight)
   {
        Name = name;
        Description = description;
        Type = type;
        Rarity = rarity;
        Value = value;
        Weight = weight;
    }

    // Returns the item's information as text.
    public override string ToString()
    {
        return $"Item: {Name}, Description: {Description}, Type: {Type}, Rarity: {Rarity}, Value: {Value}, Weight: {Weight}";
    }

    // Creates a random loot item for the given rarity.
    public static Item MakeLoot(Rarity rarity)
    {
        Random random = new Random();
        string name;
        if (rarity == Rarity.C)
        {
            string[] cNames = {"Rusty Sword", "Worn Shield", "Old Potion"};
            name = cNames[random.Next(cNames.Length)];
        }
        else if (rarity == Rarity.B)
        {
            string[] bNames = {"Steel Sword", "Sturdy Shield", "Healing Potion"};
            name = bNames[random.Next(bNames.Length)];
        }
        else if (rarity == Rarity.A)
        {
            string[] aNames = {"Enchanted Sword", "Reinforced Shield", "Elixir of Strength"};
            name = aNames[random.Next(aNames.Length)];
        }
        else
        {
            string[] sNames = {"Legendary Sword", "Mythical Shield", "Potion of Immortality"};
            name = sNames[random.Next(sNames.Length)];
        }
        ItemType[] types = {ItemType.Weapon, ItemType.Armor, ItemType.Potion};
        ItemType type = types[random.Next(types.Length)];
        return new Item(name, "A useful item.", type, rarity, random.Next(10, 101), random.Next(1, 11));
    }
}
