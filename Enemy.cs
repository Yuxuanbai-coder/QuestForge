public enum Difficulty
{
    Easy, Medium, Hard
}
// Represents an enemy with a difficulty and possible combat actions.
public class Enemy: GameEntity
{
    public Difficulty Difficulty{get;set;}
    public List<CombatActionType> PossibleActions {get;set;}

    // Creates an enemy with combat statistics and a difficulty.
    public Enemy(string name, double health, double attack, double defence, Difficulty difficulty): base(name, health, attack, defence)
    {
        Difficulty = difficulty;
        PossibleActions =[CombatActionType.Attack, CombatActionType.Defend ];
    }

    // Returns the enemy's information as text.
    public override string ToString()
    {
        return $"Enemy: {Name}, Health: {Health}, Attack: {Attack}, Defence: {Defence}, Difficulty: {Difficulty}";
    }
}
