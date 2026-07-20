// Represents the player and their inventory, score, and travel state.
public class Player: GameEntity
{
    public List<Item> inventory {get;set;}
    public const int MaxInventorySize = 20;
    public double score {get;set;}
    public Zone? CurrentZone {get; set;}
    public List<GameEvent> clearedEvents {get;set;}
    public bool InterruptUsed {get;set;}

    // Creates a player with starting combat statistics.
    public Player(string name, double health, double attack, double defence): base(name, health, attack, defence)
    {
        inventory = [];
        score = 0;
        CurrentZone = null;
        clearedEvents = [];
        InterruptUsed = false;
    }

    // Adds an item when the inventory has available space.
    public bool AddItemToInventory(Item item)
    {
        if (inventory.Count >= MaxInventorySize)
        {
            return false;
        }
        inventory.Add(item);
        return true;
    }

    // Removes the first matching item from the inventory.
    public bool RemoveItemFromInventory(Item item)
    {
        if(item == null)
        {
            return false;
        }
        return inventory.Remove(item);
    }

    // Finds inventory items whose names contain the search text.
    public List<Item> FindItemInInventory(string itemName)
    {
        List<Item> foundItems =[];
        foreach(Item item in inventory)
        {
            if(item.Name.Contains(itemName))
            {
                foundItems.Add(item);
            }
        }
        return foundItems;
    }

    // Checks whether the player can travel to a zone.
    public bool CanMove(ZoneManager zm, string toZone)
    {
        if(zm == null || CurrentZone == null)
        {
            return false;
        }
        Zone? destination = zm.FindZoneByName(toZone);
        if(destination == null)
        {
            return false;
        }
        bool adjacent = (CurrentZone.NextZone == destination) || (CurrentZone.PrevZone == destination);
        if(!adjacent)
        {
            return false;
        }
        if(destination.Requirements.Count == 0)
        {
            return true;
        }
        foreach(var req in destination.Requirements)
        {
            bool eventsOK = req.RequiredEvents.All(e => clearedEvents.Contains(e));
            bool itemsOK = req.RequiredItems.All(i => inventory.Contains(i));
            if(eventsOK && itemsOK)
            {
                return true;
            }
        }
        return false;
    }

   // Moves the player when all travel rules are satisfied.
   public bool MovePlayer(ZoneManager zm, string toZone)
   {
       if(CanMove(zm, toZone) == false)
       {
           return false;
       }
       CurrentZone = zm.FindZoneByName(toZone);
       InterruptUsed = false;
       return true;
    }

    // Creates and performs a use-item interrupt.
    public bool Interrupt(ZoneManager zm, Item item)
    {
        if(item == null)
        {
            return false;
        }
        return Interrupt(zm, GameEvent.UseItem(item));
    }

    // Performs one interrupt event in the current zone.
    public bool Interrupt(ZoneManager zm, GameEvent gameEvent)
    {
        if(zm == null || gameEvent == null || gameEvent.Type != EventType.UseItem || gameEvent.UsedItem == null)
        {
            return false;
        }
        if(InterruptUsed)
        {
            return false;
        }
        Item item = gameEvent.UsedItem;
        if(inventory.Contains(item) == false)
        {
            return false;
        }
        if (item.Type == ItemType.Potion)
        {
        Health += 20;
        }
        RemoveItemFromInventory(item);
        InterruptUsed = true;
        return true;
    }

    // Adds points to the player's current score.
    public double AddScore(double points)
    {
        score += points;
        return score;
    }
    // Returns the player's information as text.
    public override string ToString()
    {
        return $"Player: {Name}, Health: {Health}, Attack: {Attack}, Defence: {Defence}, Score: {score}, Inventory Items: {inventory.Count}/{MaxInventorySize}, Current Zone: {(CurrentZone != null ? CurrentZone.Name : "None")}";
    }

}

    
