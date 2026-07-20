// Maintains the top ten players ordered by score.
public class LeaderBoard
{
    public SortedSet<Player> Rankings {get; set;}
    public const int Max = 10;

    // Creates an empty leaderboard.
    public LeaderBoard()
    {
        Rankings = new SortedSet<Player>(new PlayerScoreComparer());
    }

    // Adds a player and removes the lowest score when necessary.
    public void AddPlayer(Player player)
    {
        Rankings.Add(player);
        if(Rankings.Count > Max)
        {
            Rankings.Remove(Rankings.Last());
        }
    }

    // Adds or updates a player's score.
    public void AddScore(Player player, int score)
    {
        if(player == null)
        {
            return;
        }

        Player? existingPlayer = null;
        foreach(Player rankedPlayer in Rankings)
        {
            if(rankedPlayer.Name == player.Name)
            {
                existingPlayer = rankedPlayer;
                break;
            }
        }

        if(existingPlayer != null)
        {
            Rankings.Remove(existingPlayer);
        }

        player.score = score;
        Rankings.Add(player);
        if(Rankings.Count > Max)
        {
            Rankings.Remove(Rankings.Last());
        }
    }

    // Resets the leaderboard with default scores.
    public void Initialise()
    {
        Rankings.Clear();
        AddScore(new Player("A", 100, 10, 5), 100);
        AddScore(new Player("B", 100, 10, 5), 80);
        AddScore(new Player("C", 100, 10, 5), 60);
    }

    // Returns the ranked players as formatted text.
    public override string ToString()
    {
        if(Rankings.Count == 0)
        {
            return "LeaderBoard is empty.";
        }
        var sb = new System.Text.StringBuilder();
        int rank = 1;
        foreach(var player in Rankings)
        {
            sb.AppendLine($"{rank}. {player}");
            rank++;
        }
        return sb.ToString();
    }


}
