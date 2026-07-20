using System.Text.Json;
// Coordinates game entities, events, combat, and leaderboard persistence.
public class GameManager
{
    public Dictionary<int, GameEntity> registeredEntities;
    public int nextEntityId;
    public ZoneManager ZoneManager { get; set; }
    public Player Player { get; set; }
    public LeaderBoard LeaderBoard { get; set; }
    public string RankingsFilePath { get; set; }

    // Creates a game manager for a zone manager and player.
    public GameManager(ZoneManager zoneManager, Player player)
    {
        ZoneManager = zoneManager;
        Player = player;
        LeaderBoard = new LeaderBoard();
        RankingsFilePath = "leaderboard.json";
        registeredEntities = [];
        nextEntityId = 1;
    }

    // Registers a game entity and returns its unique ID.
    public int RegisterEntity(GameEntity entity)
    {
        int id = nextEntityId++;
        registeredEntities[id] = entity;
        return id;
    }

    // Removes a registered entity by ID.
    public bool UnregisterEntity(int id)
    {
        return registeredEntities.Remove(id);
    }

    // Returns the next event without removing it.
    public GameEvent PeekNextEvent()
    {
        if (Player?.CurrentZone?.Events == null)
        {
            throw new InvalidOperationException("Current zone or events not available.");
        }
            
        return Player.CurrentZone.Events.Peek();
    }

    // Provides the required event-peeking method name.
    public GameEvent PeekEvent()
    {
        return PeekNextEvent();
    }

    // Applies the effects of a game event to the player.
    public bool ApplyEffects(GameEvent gameEvent)
    {

        if (gameEvent.Type == EventType.Campfire)
        {
            Player.Health = Player.Health + 20;
            return true;
        }
        else if (gameEvent.Type == EventType.Loot)
        {
            if (gameEvent.LootItem == null)
            {
                return false;
            }

            Player.AddItemToInventory(gameEvent.LootItem);
            Player.score = Player.score + 10;
            return true;
        }
        else if (gameEvent.Type == EventType.UseItem)
        {
            return Player.Interrupt(ZoneManager, gameEvent);
        }
        else if (gameEvent.Type == EventType.Dialogue)
        {
            Console.WriteLine(gameEvent.Description);
            return true;
        }
        else if (gameEvent.Type == EventType.Combat)
        {
            return true;
        }
        else if (gameEvent.Type == EventType.Gameover)
        {
            RegisterScore(Player);
            SaveRankings(RankingsFilePath);
            return true;
        }

        return false;
    }

    // Saves leaderboard names and scores as JSON.
    public bool SaveRankings(string filepath)
    {
        try
        {
            List<RankingEntry> entries = [];
            foreach(Player player in LeaderBoard.Rankings)
            {
                entries.Add(new RankingEntry(player.Name, player.score));
            }

            string json = JsonSerializer.Serialize(entries,
                    new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filepath, json);
            return true;
        }
        catch
        {
            return false;
        }
    }

    // Loads leaderboard names and scores from JSON.
    public LeaderBoard LoadRankings(string filepath)
    {
        LeaderBoard loadedLeaderBoard = new LeaderBoard();
        if (!File.Exists(filepath))
        {
            LeaderBoard = loadedLeaderBoard;
            return loadedLeaderBoard;
        }

        try
        {
            string json = File.ReadAllText(filepath);
            List<RankingEntry>? entries = JsonSerializer.Deserialize<List<RankingEntry>>(json);
            if (entries != null)
            {
                foreach (RankingEntry entry in entries)
                {
                    Player player = new Player(entry.Name, 100, 10, 5);
                    loadedLeaderBoard.AddScore(player, (int)entry.Score);
                }
            }
        }
        catch
        {
            LeaderBoard = loadedLeaderBoard;
            return loadedLeaderBoard;
        }

        LeaderBoard = loadedLeaderBoard;
        return loadedLeaderBoard;
    }

    // Runs combat and applies its final game event.
    public GameEvent? BeginCombat(CombatManager combatManager, Enemy enemy)
    {
        GameEvent? result = combatManager.BeginCombat(Player, enemy);
        if(result != null)
        {
            ApplyEffects(result);
        }
        return result;
    }

    // Registers a player's score and reports whether it made the top ten.
    public bool RegisterScore(Player player)
    {
        if(player == null)
        {
            return false;
        }

        LeaderBoard.AddScore(player, (int)player.score);
        foreach(Player rankedPlayer in LeaderBoard.Rankings)
        {
            if(rankedPlayer.Name == player.Name)
            {
                return true;
            }
        }
        return false;
    }

    // Returns the current top-ten leaderboard as text.
    public string PrintTopTen()
    {
        return LeaderBoard.ToString();
    }

    
}

// Stores the leaderboard data written to JSON.
public class RankingEntry
{
    public string Name { get; set; }
    public double Score { get; set; }

    // Creates a leaderboard entry with a name and score.
    public RankingEntry(string name, double score)
    {
        Name = name;
        Score = score;
    }
}
