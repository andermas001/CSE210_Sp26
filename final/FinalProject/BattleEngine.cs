class BattleEngine
{
    private readonly PartyInventory _partyInventory;
    private List<Character> _turnOrder;
    private List<Character> _allies;
    private List<Character> _enemies;

    public BattleEngine(PartyInventory partyInventory = null)
    {
        _partyInventory = partyInventory;
    }

    public bool StartInteraction(List<Character> startingaliies, List<Character> startingEnemies)
    {
        _allies = new List<Character>(startingaliies);
        _enemies = new List<Character>(startingEnemies);
        _turnOrder = new List<Character>();
        foreach (Character ally in _allies)
        {
            ally.PartyInventoryContext = _partyInventory;
        }

        Console.WriteLine("Battle Start! \n");

        while (BothSidesHaveSurvivors())
        {
            RunRound();
        }
        
        ResolveBattleOutcome();

        bool playerVictory = _allies.Any(a => a.IsAlive);
        return playerVictory;
    }

    private bool BothSidesHaveSurvivors()
    { // Will run to see if the battle is over 
        bool alliesAlive = _allies.Any(a => a.IsAlive);
        bool enemiesAlive = _enemies.Any(a => a.IsAlive);
        if (alliesAlive && enemiesAlive)
        {
            return true;
        }
        else return false;
    }

    private void RunRound()
    {
        _turnOrder.Clear();
        _turnOrder.AddRange(_allies);
        _turnOrder.AddRange(_enemies);
        // Speed to be replaced by a getter for speed
        _turnOrder = _turnOrder
            .OrderByDescending(c => c.IsAlive)
            .ThenByDescending(c => c.Speed)
            .ToList();
        
        DisplayEnemies(_enemies);
        foreach(var combatant in _turnOrder)
        {
            if (!combatant.IsAlive)
            {
                continue;
            }

            if (!_enemies.Any(e => e.IsAlive) || !_allies.Any(a => a.IsAlive)) break;

            if (!BothSidesHaveSurvivors())
            {
                break;
            }

            combatant.BeginTurnEffects();
            if (!combatant.IsAlive)
            {
                combatant.UpdateStatusEfffects();
                continue;
            }

            if (_allies.Contains(combatant))
            {
                combatant.TakeTurn(_allies, _enemies);
            }

            else
            {
                combatant.TakeTurn(_enemies, _allies);
            }

            combatant.UpdateStatusEfffects();
            Console.WriteLine();
        }
    }

    private void ResolveBattleOutcome()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("          BATTLE RESOLVED           ");
        Console.WriteLine("====================================\n");

        bool partySurvived = _allies.Any(a => a.IsAlive);

        if (partySurvived)
        {
            Console.WriteLine("Victory! Your party has defeated your oponents \n");
           
            int totalXp = 0;
            foreach(var combatant in _enemies)
            {
                if (combatant is Monster monster)
                {
                    totalXp += monster.XpGiven();
                }
            }

            var survivors = _allies.OfType<Hero>().Where(h => h.IsAlive).ToList();

            if (survivors.Count > 0)
            {
                double xpPerhero = totalXp / survivors.Count;
                Console.WriteLine($"your party earned {totalXp} XP! Distributing {xpPerhero} XP to survivors");

                foreach (var hero in survivors)
                {
                    hero.GainXp(xpPerhero);
                }
            }
            else
            {
                Console.WriteLine("💀 DEFEAT! Your party has been wiped out... Game Over.");
            }
        }
    }

    public void DisplayEnemies(List<Character> enemies)
    {
        string enemyStatus = "";
        Console.WriteLine("oposing Party");
        for(int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].IsAlive)
            {
                enemyStatus = "alive";
            }
            else if (!enemies[i].IsAlive)
            {
                enemyStatus = "dead";
            }
            string effects = string.IsNullOrEmpty(enemies[i].ActiveStatusEffects)
                ? "None"
                : enemies[i].ActiveStatusEffects;
            Console.WriteLine($"{enemyStatus}: {enemies[i].Name} | HP: {enemies[i].Health}/{enemies[i].MaxHealth} | Effects: {effects}");
        }
    }
}