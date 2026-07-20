// Represents a location containing events and travel requirements.
public class Zone
{
    public string Name {get; set;}
    public Difficulty Difficulty {get; set;}
    public Zone? PrevZone {get; set;}
    public Zone? NextZone {get; set;}
    public Stack<GameEvent> Events;
    public List<ZoneRequirement> Requirements { get; set; }

    // Creates a zone with a name and difficulty.
    public Zone(string name, Difficulty difficulty)
    {
        Name = name;
        Difficulty = difficulty;
        Events = [];
        Requirements = [];
    }
}
