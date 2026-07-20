namespace QuestForge.Test;

public class ZoneManagerTests
{
    [Fact]
    public void Constructor_InitialisesEmptyZoneList()
    {
        var zoneManager = new ZoneManager();

        Assert.NotNull(zoneManager.zones);
        Assert.Empty(zoneManager.zones);
    }

    [Fact]
    public void AddZone_WhenListIsEmpty_AddsFirstZone()
    {
        var zoneManager = new ZoneManager();
        var zone = new Zone("A", Difficulty.Easy);

        LinkedList<Zone> result = zoneManager.AddZone(zone, null, null);

        Assert.Single(result);
        Assert.Contains(zone, result);
    }

    [Fact]
    public void AddZone_WhenPrevZoneProvided_AddsAfterPreviousZone()
    {
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);
        var zoneB = new Zone("B", Difficulty.Medium);

        zoneManager.AddZone(zoneA, null, null);
        zoneManager.AddZone(zoneB, zoneA, null);

        Assert.Equal(zoneB, zoneA.NextZone);
        Assert.Equal(zoneA, zoneB.PrevZone);
        Assert.Equal(2, zoneManager.zones.Count);
    }

    [Fact]
    public void AddZone_WhenNextZoneProvided_AddsBeforeNextZone()
    {
        var zoneManager = new ZoneManager();
        var zoneB = new Zone("B", Difficulty.Medium);
        var zoneA = new Zone("A", Difficulty.Easy);

        zoneManager.AddZone(zoneB, null, null);
        zoneManager.AddZone(zoneA, null, zoneB);

        Assert.Equal(zoneB, zoneA.NextZone);
        Assert.Equal(zoneA, zoneB.PrevZone);
        Assert.Equal(2, zoneManager.zones.Count);
    }

    [Fact]
    public void AddZone_WhenPrevAndNextProvided_InsertsBetweenZones()
    {
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);
        var zoneC = new Zone("C", Difficulty.Hard);
        var zoneB = new Zone("B", Difficulty.Medium);

        zoneManager.AddZone(zoneA, null, null);
        zoneManager.AddZone(zoneC, zoneA, null);
        zoneManager.AddZone(zoneB, zoneA, zoneC);

        Assert.Equal(zoneB, zoneA.NextZone);
        Assert.Equal(zoneA, zoneB.PrevZone);
        Assert.Equal(zoneC, zoneB.NextZone);
        Assert.Equal(zoneB, zoneC.PrevZone);
    }

    [Fact]
    public void AddZone_WhenNoPositionAndListNotEmpty_ThrowsInvalidOperationException()
    {
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);
        var zoneB = new Zone("B", Difficulty.Medium);

        zoneManager.AddZone(zoneA, null, null);

        Assert.Throws<InvalidOperationException>(() => zoneManager.AddZone(zoneB, null, null));
    }

    [Fact]
    public void RemoveZone_WhenZoneDoesNotExist_ReturnsOriginalList()
    {
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);
        var missingZone = new Zone("Missing", Difficulty.Hard);

        zoneManager.AddZone(zoneA, null, null);

        LinkedList<Zone> result = zoneManager.RemoveZone(missingZone);

        Assert.Single(result);
        Assert.Contains(zoneA, result);
    }

    [Fact]
    public void RemoveZone_WhenZoneExists_RemovesAndReconnectsNeighbours()
    {
        var zoneManager = new ZoneManager();
        var zoneA = new Zone("A", Difficulty.Easy);
        var zoneB = new Zone("B", Difficulty.Medium);
        var zoneC = new Zone("C", Difficulty.Hard);

        zoneManager.AddZone(zoneA, null, null);
        zoneManager.AddZone(zoneB, zoneA, null);
        zoneManager.AddZone(zoneC, zoneB, null);

        LinkedList<Zone> result = zoneManager.RemoveZone(zoneB);

        Assert.DoesNotContain(zoneB, result);
        Assert.Equal(zoneC, zoneA.NextZone);
        Assert.Equal(zoneA, zoneC.PrevZone);
        Assert.Null(zoneB.PrevZone);
        Assert.Null(zoneB.NextZone);
    }

    [Fact]
    public void FindZoneByName_WhenNameDoesNotExist_ReturnsNull()
    {
        var zoneManager = new ZoneManager();
        var zone = new Zone("Forest", Difficulty.Easy);

        zoneManager.AddZone(zone, null, null);

        Zone? result = zoneManager.FindZoneByName("Castle");

        Assert.Null(result);
    }

    [Fact]
    public void PushEvent_WhenInputsValid_AddsEventToZoneStack()
    {
        var zoneManager = new ZoneManager();
        var zone = new Zone("Forest", Difficulty.Easy);
        var gameEvent = GameEvent.Dialogue("Hello");

        bool result = zoneManager.PushEvent(zone, gameEvent);

        Assert.True(result);
        Assert.Single(zone.Events);
        Assert.Equal(gameEvent, zone.Events.Peek());
    }

    [Fact]
    public void PopNextEvent_WhenEventsExist_ReturnsMostRecentEvent()
    {
        var zoneManager = new ZoneManager();
        var zone = new Zone("Forest", Difficulty.Easy);
        var firstEvent = GameEvent.Dialogue("First");
        var secondEvent = GameEvent.Dialogue("Second");

        zoneManager.PushEvent(zone, firstEvent);
        zoneManager.PushEvent(zone, secondEvent);

        GameEvent? result = zoneManager.PopNextEvent(zone);

        Assert.Equal(secondEvent, result);
        Assert.Single(zone.Events);
    }

    [Fact]
    public void PopNextEvent_WhenZoneIsNull_ReturnsNull()
    {
        var zoneManager = new ZoneManager();

        GameEvent? result = zoneManager.PopNextEvent(null!);

        Assert.Null(result);
    }

    [Fact]
    public void AddRequirement_WhenInputsHaveRequirements_AddsRequirement()
    {
        var zoneManager = new ZoneManager();
        var zone = new Zone("Castle", Difficulty.Hard);
        var requiredEvent = GameEvent.Dialogue("Talked");
        var requiredItem = new Item("Key", "Opens door", ItemType.Weapon, Rarity.C, 1, 1);

        zoneManager.AddRequirement(
            zone,
            new List<GameEvent> { requiredEvent },
            new List<Item> { requiredItem }
        );

        Assert.Single(zone.Requirements);
        Assert.Contains(requiredEvent, zone.Requirements[0].RequiredEvents);
        Assert.Contains(requiredItem, zone.Requirements[0].RequiredItems);
    }
    
    [Fact]
    public void AddRequirement_WhenNoEventsOrItems_DoesNotAddRequirement()
    {
        var zoneManager = new ZoneManager();
        var zone = new Zone("Castle", Difficulty.Hard);

        zoneManager.AddRequirement(zone, new List<GameEvent>(), new List<Item>());

        Assert.Empty(zone.Requirements);
    }
}

