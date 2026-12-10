public class GameManager
{
    private List<Hero> _playerParty;
    private PartyInventory _partyInventory;

    public List<Character> ActiveParty => _playerParty.Cast<Character>().ToList();
    public PartyInventory PartyInventory => _partyInventory;

    public GameManager()
    {
        // Initialize your starting party
        _playerParty = new List<Hero> 
        {
            new Warrior("Valen"),
            new Mage("Lyra"),
            new Tank("Alaric"),
            new Healer("Sage")
        };
        _partyInventory = new PartyInventory();
    }

    // This property dynamically calculates the party level whenever you call it
    public int CurrentPartyLevel
    {
        get
        {
            if (_playerParty.Count == 0) return 1;
            double average = _playerParty.Average(hero => hero.Lvl);
            return (int)Math.Round(average);
        }
    }

    public bool ProccessRoomChoice(RoomManager room, Func<string, string> descriptionFormatter)
    {
        Console.Clear();

        if (room.Type != RoomType.Combat)
        {
            room.EnterRoom(ActiveParty, _partyInventory);
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
            return IsPartyAlive();
        }
        

        Console.WriteLine("======================================================================");
        Console.WriteLine(descriptionFormatter(room.Description));
        Console.WriteLine("======================================================================\n");
        Console.WriteLine("Press Enter to engage...");
        Console.ReadLine();

        // Convert List<Hero> to List<Character> to feed into the BattleEngine
        List<Character> combatAllies = ActiveParty;
        List<Character> combatEnemies = room.Monsters.Cast<Character>().ToList();

        BattleEngine engine = new BattleEngine(_partyInventory);
        bool Victory = engine.StartInteraction(combatAllies, combatEnemies);
        return Victory;
    }

    /* room enounter already calculates for boss room. 
    public void TriggerBossEncounter()
    {
        List<Monster> bossFight = MobSpawner.GenerateBossEncounter(CurrentPartyLevel);

        List<Character> combatAllies = _playerParty.Cast<Character>().ToList();
        List<Character> combatEnemies = bossFight.Cast<Character>().ToList();

        BattleEngine engine = new BattleEngine();
        engine.StartInteraction(combatAllies, combatEnemies);
    } */

    public bool IsPartyAlive()
    {
        return _playerParty.Any(a => a.IsAlive);
    }

    public void FullyHealParty()
    {
        foreach(var hero in _playerParty)
        {
            hero.RecievedHealing(hero.MaxHealth);
            hero.RefillMana(hero.Mana);
            hero.RefillStamina(hero.Stamina);
        }
    }

    public void OpenInventoryMenu()
    {
        _partyInventory.UseItemMenu(ActiveParty);
    }

    public void ShowPartyStatus()
    {
        Console.WriteLine("\n================ PARTY STATUS ================");

        foreach(var hero in _playerParty)
        {
            if (!hero.IsAlive)
            {
                Console.WriteLine($"💀 {hero.Name} [Lvl {hero.Lvl}] - FALLEN");
            }

            else
            {
                string effects = string.IsNullOrEmpty(hero.ActiveStatusEffects)
                    ? "None"
                    : hero.ActiveStatusEffects;
                string weapon = hero.EquippedWeapon?.Name ?? "None";
                string armor = hero.EquippedArmor?.Name ?? "None";
                Console.WriteLine($"❤️ {hero.Name} [Lvl {hero.Lvl}] | HP: {hero.Health}/{hero.MaxHealth} | Mana: {hero.CurrentMana}/{hero.Mana} | Stamina: {hero.CurrentStamina}/{hero.Stamina} | XP: {hero.Xp}/{hero.XpThreshold}");
                Console.WriteLine($"   Weapon: {weapon} | Armor: {armor} | Effects: {effects}");
            }
        }
        Console.WriteLine("==============================================");
        Console.WriteLine("Press Enter to return to the menu...");
        Console.ReadLine();
    }
}