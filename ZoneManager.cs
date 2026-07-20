// Manages the ordered collection of zones and their events.
public class ZoneManager
{
    public LinkedList<Zone> zones;

    // Creates an empty zone manager.
    public ZoneManager()
    {
        zones = [];
    }

    // Adds a zone between its previous and next zones.
    public LinkedList<Zone> AddZone(Zone zone, Zone? prevZone, Zone? nextZone)
    {
        if (prevZone == null && nextZone == null)
        {
            if (zones.Count == 0)
            {
                zones.AddLast(zone);
            }
            else
            {
                throw new InvalidOperationException("Cannot insert without position");
            }
        }
        else if (prevZone == null && nextZone != null)
        {
            var nextNode = zones.Find(nextZone);
            if (nextNode != null)
            {
                var previousNode = nextNode.Previous;
                zones.AddBefore(nextNode, zone);
                zone.PrevZone = previousNode?.Value;
                zone.NextZone = nextNode.Value;
                if (previousNode != null)
                {
                    previousNode.Value.NextZone = zone;
                }
                nextNode.Value.PrevZone = zone;
            }
        }
        else if (nextZone == null && prevZone != null)
        {
            var prevNode = zones.Find(prevZone);
            if (prevNode != null)
            {
                var nextNode = prevNode.Next;
                zones.AddAfter(prevNode, zone);

                zone.PrevZone = prevNode.Value;
                zone.NextZone = nextNode?.Value;

                prevNode.Value.NextZone = zone;

                if (nextNode != null)
                {
                    nextNode.Value.PrevZone = zone;
                }
            }
        }
        else if (prevZone != null && nextZone != null)
        {
            var prevNode = zones.Find(prevZone);
            var nextNode = zones.Find(nextZone);
            if (prevNode != null && nextNode != null && prevNode.Next == nextNode)
            {
                zones.AddAfter(prevNode, zone);
                zone.PrevZone = prevNode.Value;
                zone.NextZone = nextNode.Value;
                prevNode.Value.NextZone = zone;
                nextNode.Value.PrevZone = zone;
            }
        }
        return zones;
    }

    // Removes a zone and reconnects its neighbouring zones.
    public LinkedList<Zone> RemoveZone(Zone zone)
    {
        var node = zones.Find(zone);
        if (node == null)
        {
            return zones;
        }

        Zone? prevZone = node.Previous?.Value;
        Zone? nextZone = node.Next?.Value;

        if (prevZone != null)
        {
            prevZone.NextZone = nextZone;
        }
        if (nextZone != null)
        {
            nextZone.PrevZone = prevZone;
        }

        zone.PrevZone = null;
        zone.NextZone = null;
        zones.Remove(zone);
        return zones;
    }

    // Finds a zone by name without case sensitivity.
    public Zone? FindZoneByName(string zoneName)
        {
            foreach (Zone zone in zones)
            {
                if (zone.Name.ToLower() == zoneName.ToLower())
                {
                    return zone;
                }
            }
            return null;
        }
    // Pushes an event onto a zone's event stack.
    public  bool PushEvent(Zone zone, GameEvent gameEvent)
    {
        if (zone == null || gameEvent == null) 
        {
            return false;
        }
        zone.Events.Push(gameEvent);
        return true;
    }

    // Removes and returns the next event from a zone.
    public GameEvent? PopNextEvent(Zone zone)
    {
        if (zone == null || zone.Events.Count == 0)
        {
            return null;
        }
        return zone.Events.Pop();
    }

    // Adds item and event requirements to a zone.
    public void AddRequirement(Zone zone, List<GameEvent> requiredEvents, List<Item> requiredItems)
    {
       if(zone == null)
        {
            return;
        }
       bool hasEvents = requiredEvents != null && requiredEvents.Count > 0;
       bool hasItems = requiredItems != null && requiredItems.Count > 0;
       if(!hasEvents && !hasItems) 
       {
             return;
       }
       zone.Requirements.Add(new ZoneRequirement(requiredEvents ?? new List<GameEvent>(), requiredItems ?? new List<Item>()));
    }
}
