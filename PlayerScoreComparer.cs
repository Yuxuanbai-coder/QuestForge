// Compares players by descending score and then by name.
public class PlayerScoreComparer : IComparer<Player>
{
    // Returns the ordering between two players.
    public int Compare(Player? x, Player? y)
    {
        if(x == null && y == null)
        {
            return 0;
        }
        if(x == null)
        {
            return 1;
        }
        if(y == null)
        {
            return -1;
        }

        int scoreCompare = y.score.CompareTo(x.score);
        if(scoreCompare != 0)
        {
            return scoreCompare;
        }
        return x.Name.CompareTo(y.Name);
    }
}
