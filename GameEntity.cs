// Represents a base entity that can participate in the game.
public abstract class GameEntity
{
    public string Name {get;set;}

    public double Health {get;set;}
    public double Attack{get;set;}

    public double Defence {get;set;}

    // Creates a game entity with its starting combat statistics.
    public GameEntity(string name, double health, double attack, double defence)
    {
        Name = name;
        Health = health;
        Attack = attack;
        Defence = defence;
    }

    // Returns whether the entity still has health remaining.
    public bool IsAlive()
    {
        return Health > 0;
    }

    // Returns a readable description of the entity.
    public abstract override string ToString();
}

                       
