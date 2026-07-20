// Stores the events and items required to enter a zone.
public class ZoneRequirement
{
    public List<GameEvent> RequiredEvents { get; set; }
    public List<Item> RequiredItems { get; set; }

    // Creates a set of zone entry requirements.
    public ZoneRequirement(List<GameEvent> requiredEvents, List<Item> requiredItems)
    {
        RequiredEvents = requiredEvents;
        RequiredItems = requiredItems;
    }
}
