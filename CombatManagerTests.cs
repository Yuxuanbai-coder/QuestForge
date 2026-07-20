namespace QuestForge.Test;

public class CombatManagerTests
{
    [Fact]
    public void Constructor_InitialisesActionsAndCombatLog()
    {
        var combatManager = new CombatManager();

        Assert.NotNull(combatManager.Actions);
        Assert.Empty(combatManager.Actions);
        Assert.NotNull(combatManager.CombatLog);
        Assert.Equal("", combatManager.CombatLog.ToString());
    }

    [Fact]
    public void QueueCombatAction_WhenActionAndSourceAreValid_EnqueuesAction()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 10, 5);
        var action = new CombatAction(CombatActionType.Attack, player);

        bool result = combatManager.QueueCombatAction(action, player);

        Assert.True(result);
        Assert.Single(combatManager.Actions);
        Assert.Equal(action, combatManager.Actions.Peek());
    }

    [Fact]
    public void QueueCombatAction_WhenActionIsNull_ReturnsFalse()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 10, 5);

        bool result = combatManager.QueueCombatAction(null!, player);

        Assert.False(result);
        Assert.Empty(combatManager.Actions);
    }

    [Fact]
    public void QueueCombatAction_WhenSourceIsNull_ReturnsFalse()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 10, 5);
        var action = new CombatAction(CombatActionType.Attack, player);

        bool result = combatManager.QueueCombatAction(action, null!);

        Assert.False(result);
        Assert.Empty(combatManager.Actions);
    }

    [Fact]
    public void QueueCombatAction_WhenSourceIsDead_ReturnsFalse()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 0, 10, 5);
        var action = new CombatAction(CombatActionType.Attack, player);

        bool result = combatManager.QueueCombatAction(action, player);

        Assert.False(result);
        Assert.Empty(combatManager.Actions);
    }

    [Fact]
    public void QueueCombatAction_WhenActionSourceDoesNotMatchSource_ReturnsFalse()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 10, 5);
        var enemy = new Enemy("B", 50, 8, 3, Difficulty.Easy);
        var action = new CombatAction(CombatActionType.Attack, player);

        bool result = combatManager.QueueCombatAction(action, enemy);

        Assert.False(result);
        Assert.Empty(combatManager.Actions);
    }

    [Fact]
    public void ApplyAction_WhenAttack_ReducesTargetHealth()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 20, 5);
        var enemy = new Enemy("B", 50, 8, 3, Difficulty.Easy);
        var action = new CombatAction(CombatActionType.Attack, player);

        combatManager.ApplyAction(action, player, enemy);

        Assert.Equal(33, enemy.Health);
        Assert.Contains("attacks", combatManager.GetLog());
    }
    [Fact]
    public void ApplyAction_WhenEnemyAttacks_ReducesPlayerHealth()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 10, 5);
        var enemy = new Enemy("B", 50, 20, 3, Difficulty.Easy);
        var action = new CombatAction(CombatActionType.Attack, enemy);

        combatManager.ApplyAction(action, player, enemy);

        Assert.Equal(85, player.Health);
    }

    [Fact]
    public void ApplyAction_WhenDefend_IncreasesSourceDefence()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 10, 5);
        var enemy = new Enemy("B", 50, 8, 3, Difficulty.Easy);
        var action = new CombatAction(CombatActionType.Defend, player);

        combatManager.ApplyAction(action, player, enemy);

        Assert.Equal(7, player.Defence);
        Assert.Contains("defends", combatManager.GetLog());
    }

    [Fact]
    public void ApplyAction_WhenFlee_AddsFleeLog()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 10, 5);
        var enemy = new Enemy("B", 50, 8, 3, Difficulty.Easy);
        var action = new CombatAction(CombatActionType.Flee, player);

        combatManager.ApplyAction(action, player, enemy);

        Assert.Contains("attempts to flee", combatManager.GetLog());
    }

    [Fact]
    public void ApplyAction_WhenRoundOver_AddsRoundOverLog()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 10, 5);
        var enemy = new Enemy("B", 50, 8, 3, Difficulty.Easy);
        var action = new CombatAction(CombatActionType.RoundOver, player);

        combatManager.ApplyAction(action, player, enemy);

        Assert.Contains("RoundOver", combatManager.GetLog());
    }

    [Fact]
    public void PlayCombatRound_WhenPlayerDefeated_ReturnsGameover()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 10, 10, 0);
        var enemy = new Enemy("B", 50, 20, 3, Difficulty.Easy);

        combatManager.QueueCombatAction(new CombatAction(CombatActionType.Attack, enemy), enemy);

        GameEvent? result = combatManager.PlayCombatRound(player, enemy);

        Assert.NotNull(result);
        Assert.Equal(EventType.Gameover, result.Type);
        Assert.Contains("Player defeated", combatManager.GetLog());
    }

    [Fact]
    public void PlayCombatRound_WhenEnemyDefeated_ReturnsLoot()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 100, 5);
        var enemy = new Enemy("B", 10, 8, 0, Difficulty.Hard);

        combatManager.QueueCombatAction(new CombatAction(CombatActionType.Attack, player), player);

        GameEvent? result = combatManager.PlayCombatRound(player, enemy);

        Assert.NotNull(result);
        Assert.Equal(EventType.Loot, result.Type);
        Assert.NotNull(result.LootItem);
        Assert.Equal(Rarity.A, result.LootItem.Rarity);
    }

    [Fact]
    public void PlayCombatRound_WhenActionIsFlee_ReturnsDialogue()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 10, 5);
        var enemy = new Enemy("B", 50, 8, 3, Difficulty.Easy);

        combatManager.QueueCombatAction(new CombatAction(CombatActionType.Flee, player), player);

        GameEvent? result = combatManager.PlayCombatRound(player, enemy);

        Assert.NotNull(result);
        Assert.Equal(EventType.Dialogue, result.Type);
        Assert.Contains("fled", result.Description);
    }

    [Fact]
    public void BeginCombat_WhenFirstObjectIsNull_ReturnsNull()
    {
        var combatManager = new CombatManager();
        var enemy = new Enemy("B", 50, 8, 3, Difficulty.Easy);

        GameEvent? result = combatManager.BeginCombat(null!, enemy);

        Assert.Null(result);
    }

    [Fact]
    public void BeginCombat_WhenObjectsAreNotPlayerAndEnemy_ReturnsNull()
    {
        var combatManager = new CombatManager();
        var player1 = new Player("A", 100, 10, 5);
        var player2 = new Player("B", 100, 10, 5);

        GameEvent? result = combatManager.BeginCombat(player1, player2);

        Assert.Null(result);
    }

    [Fact]
    public void BeginCombat_WhenEnemyDefeated_ReturnsLoot()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 100, 5);
        var enemy = new Enemy("B", 1, 1, 0, Difficulty.Easy);

        GameEvent? result = combatManager.BeginCombat(player, enemy);

        Assert.NotNull(result);
        Assert.Equal(EventType.Loot, result.Type);
    }

    [Fact]
    public void BeginCombat_WhenPlayerFlees_ReturnsDialogue()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 10, 5);
        var enemy = new Enemy("B", 100, 10, 5, Difficulty.Easy);

        GameEvent? result = combatManager.BeginCombat(player, enemy, CombatActionType.Flee);

        Assert.NotNull(result);
        Assert.Equal(EventType.Dialogue, result.Type);
        Assert.Contains("fled", result.Description);
    }

    [Fact]
    public void GetLog_ReturnsCombatLogText()
    {
        var combatManager = new CombatManager();
        var player = new Player("A", 100, 10, 5);
        var enemy = new Enemy("B", 50, 8, 3, Difficulty.Easy);

        combatManager.ApplyAction(new CombatAction(CombatActionType.Attack, player), player, enemy);

        string result = combatManager.GetLog();

        Assert.Contains("A attacks B", result);
    }
}

