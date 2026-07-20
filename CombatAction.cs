public enum CombatActionType
    {
        Attack,
        Defend,
        Flee,
        RoundOver
    }

// Represents an action selected by a game entity during combat.
public class CombatAction
    {
        public CombatActionType Type { get; set; }
        public GameEntity Source { get; set; }

        // Creates a combat action with its type and source entity.
        public CombatAction(CombatActionType type, GameEntity source)
        {
            Type = type;
            Source = source;
        }

        // Returns the action as readable text.
        public override string ToString()
        {
            return $"{Source.Name}:{Type}";
        }
    }
