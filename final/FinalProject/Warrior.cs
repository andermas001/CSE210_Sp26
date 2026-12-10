public class Warrior : Hero
{

    public override double AttackPower
    {
       get => Strength + BonusAttackPower + (EquippedWeapon?.BonusStrength ?? 0) + (Lvl * 2);
    }

    
    // level Scaling Hp: 20, speed: 1, defense: 2, strength: 3, stamina: 5
    // string name, int maxHp, int speed, int defense, int stamina, int strength)

    public Warrior(string name) : 
    base(name, maxHp: 150, speed:10, defense:8, stamina: 100, strength: 25, mana: 10)
    {
        
    }

    public override void LevelUp()
    {
        Lvl ++;
        MaxHealth += 20;
        Defense += 2;
        Speed += 1;
        Strength += 5;
        Stamina += 5;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✨ LEVEL UP! {Name} reached Level {Lvl}! ✨");
        Console.ResetColor();
    }

    public override void TakeTurn(List<Character> allies, List<Character> enemies)
    {
        Defending = false; // Reset defense stance at start of turn
        Console.WriteLine($"\n--- {Name}'s Turn (Warrior) ---");
        Console.WriteLine($"HP: {Health}/{MaxHealth} | Stamina: {CurrentStamina}/{Stamina}");
        DisplayActiveStatusEffects();
        Console.WriteLine("1. Light Attack (5 Stamina, standard damage)");
        Console.WriteLine("2. Heavy Bash (25 Stamina, high damage)");
        Console.WriteLine("3. Defend (0 Stamina, reduces incoming damage next round)");
        Console.WriteLine("4. Rest (Regain stamina and Mana)");
        Console.WriteLine("5. Use a party item");
        
        Console.Write("Choose an action: ");
        string choice = Console.ReadLine();
        Console.WriteLine();

        if (choice == "3")
        {
            IsDefending();
            Console.WriteLine($"{Name} raised their shield!");
            return;
        }
        if (choice == "5")
        {
            UsePartyItem(allies, enemies);
            return;
        }

        Character target; 

        if (choice == "2" && CurrentStamina >= 25)
        {
            target = ChooseTarget(enemies); 
            if (target == null) return;
            if (!CalculateMiss()) 
            {
                target.TakeDamage(AttackPower + 20);
            }
            CurrentStamina -= 25;
        }
        else if (choice =="1") 
        {
            target = ChooseTarget(enemies);
            if (target == null) return;
            if (!CalculateMiss()) 
            {
                target.TakeDamage(AttackPower);
            }
            CurrentStamina -= 5;
        }
        else
        {
            RefillStamina(50);
            RefillMana(50);
        }
        Console.WriteLine();
    }
}