using System.Text;

// Manages combat actions, combat rounds, and the combat log.
public class CombatManager
{
    public Queue<CombatAction> Actions;
    public StringBuilder CombatLog;

    // Creates an empty combat manager.
    public CombatManager()
    {
        Actions = [];
        CombatLog = new StringBuilder();
    }

    // Queues a valid combat action for an alive entity.
    public bool QueueCombatAction(CombatAction action, GameEntity source)
    {
        if (action == null || source == null || !source.IsAlive()) 
        {
            return false;
        }
        if (action.Source != source)
        {
            return false;
        }
        Actions.Enqueue(action);
        return true;
    }

    // Processes queued actions until the round produces a result.
    public GameEvent? PlayCombatRound(Player player, Enemy enemy)
    {
        while (Actions.Count > 0)
            {
                CombatAction action = Actions.Dequeue();
                ApplyAction(action, player, enemy);

                if (!player.IsAlive())
                {
                    CombatLog.AppendLine("Player defeated.");
                    return new GameEvent(EventType.Gameover, "Player defeated in combat.");
                }

                if (!enemy.IsAlive())
                {
                    CombatLog.AppendLine("Enemy defeated.");
                    return GameEvent.Loot(Item.MakeLoot(GetLootRarity(enemy.Difficulty)));
                }

                if (action.Type == CombatActionType.Flee)
                {
                    CombatLog.AppendLine(action.Source.Name + " fled.");
                    return new GameEvent(EventType.Dialogue, action.Source.Name + " fled combat.");
                }

                if (action.Type == CombatActionType.RoundOver)
                {
                    CombatLog.AppendLine("Round over.");
                    return new GameEvent(EventType.Dialogue, "Combat round over.");
                }
            }
            return null;
    }
    // Applies one combat action to the correct target.
    public void ApplyAction(CombatAction action, Player player, Enemy enemy)
    {
        GameEntity source = action.Source;
        GameEntity target;

        if (source == player)
        {
            target = enemy;
        }
        else
        {
            target = player;
        }

        if (action.Type == CombatActionType.Attack)
        {
            double damage = Math.Max(0, source.Attack - target.Defence);
            target.Health -= damage;

            CombatLog.AppendLine(source.Name + " attacks " + target.Name + " for " + damage + ".");
        }
        else if (action.Type == CombatActionType.Defend)
        {
            source.Defence = source.Defence + 2;
            CombatLog.AppendLine(source.Name + " defends (+2 DEF).");
        }
        else if (action.Type == CombatActionType.Flee)
        {
            CombatLog.AppendLine(source.Name + " attempts to flee.");
        }
        else if (action.Type == CombatActionType.RoundOver)
        {
            CombatLog.AppendLine("RoundOver action processed.");
        }
    }

    // Begins combat using attack as the player's first action.
    public GameEvent? BeginCombat(GameEntity obj1, GameEntity obj2)
    {
        return BeginCombat(obj1, obj2, CombatActionType.Attack);
    }

    // Runs combat until an entity is defeated or flees.
    public GameEvent? BeginCombat(GameEntity obj1, GameEntity obj2, CombatActionType firstPlayerAction)
    {
        if(obj1 == null || obj2 == null)
        {
            return null;
        }
        if(obj1 is not Player || obj2 is not Enemy)
        {
            return null;
        }

        CombatLog.Clear();
        Actions.Clear();
        bool firstRound = true;
        while(obj1.IsAlive() && obj2.IsAlive())
        {
            CombatActionType playerAction = CombatActionType.Attack;
            if(firstRound)
            {
                playerAction = firstPlayerAction;
                firstRound = false;
            }

            QueueCombatAction(new CombatAction(playerAction, obj1), obj1);

            CombatActionType enemyActionType = ChooseEnemyAction((Enemy)obj2);
            QueueCombatAction(new CombatAction(enemyActionType, obj2), obj2);

            GameEvent? result = PlayCombatRound((Player)obj1, (Enemy)obj2);

            if (result != null)
            {
                return result;
            }
        }
        if (!obj1.IsAlive())
        {
            return GameEvent.Gameover();
        }

        return GameEvent.Loot(Item.MakeLoot(GetLootRarity(((Enemy)obj2).Difficulty)));
        
    }

    // Returns the complete combat log.
    public string GetLog()
    {
        return CombatLog.ToString();
    }

    // Selects a loot rarity based on enemy difficulty.
    private static Rarity GetLootRarity(Difficulty difficulty)
    {
        if (difficulty == Difficulty.Easy)
        {
            return Rarity.C;
        }
        else if (difficulty == Difficulty.Medium)
        {
            return Rarity.B;
        }
        else if (difficulty == Difficulty.Hard)
        {
            return Rarity.A;
        }
        else
        {
            return Rarity.C;
        }
    }

    // Randomly chooses an action for an enemy.
    private CombatActionType ChooseEnemyAction(Enemy enemy)
    {
        int choice = Random.Shared.Next(100);
        if (choice < 70)
        {
            return CombatActionType.Attack;
        }
        else if (choice < 90)
        {
            return CombatActionType.Defend;
        }
        else
        {
            return CombatActionType.Flee;
        }
    }
}
