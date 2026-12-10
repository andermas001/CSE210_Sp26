class Mage : Hero
{
   // Clean, read-only override. No setter implied.
    public override double AttackPower
    {
       get => (CurrentMana / 3) + (Lvl * 5) + BonusAttackPower + (EquippedWeapon?.BonusStrength ?? 0);
    } 

    // level Scaling Hp: 10, speed: 2, defense: 1, strength: 2, stamina: 5, mana 10

    public Mage(string name) : base(name, maxHp: 100, speed:14, defense:3, stamina: 70, strength: 10, mana: 100)
    {
    }

    public bool CastManaShield()
    {
        int manaCost = 25;

        if (CurrentMana < manaCost)
        {
            Console.WriteLine($"❌ {Name} doesn't have enough Mana! (Requires {manaCost} Mana)");
            return false;
        }

        CurrentMana -= manaCost;
        ApplyShield(50 + (Lvl * 5));
        return true;
    }

    public override void LevelUp()
    {
        Lvl ++;
        MaxHealth += 10;
        Defense += 1;
        Speed += 2;
        Strength += 2;
        Stamina += 5;
        Mana += 10;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✨ LEVEL UP! {Name} reached Level {Lvl}! ✨");
        Console.ResetColor();
    }

    public override void TakeTurn(List<Character> allies, List<Character> enemies)
    {
        Defending = false;
        Console.WriteLine($"\n--- {Name}'s Turn (Mage) ---");
        Console.WriteLine($"HP: {Health}/{MaxHealth} | Mana: {CurrentMana}/{Mana}");
        DisplayActiveStatusEffects();
        Console.WriteLine("1. Cast Fireball (20 Mana): single target attack");  // single target attack (high damage)
        Console.WriteLine("2. Cast Schorching Wave (30 Mana): Area of effect attack");  // multi target attack(area damage)
        Console.WriteLine("3. Cast Mana Shiels (25 Mana): Defense");  // defend self (mana)
        Console.WriteLine("4. Staff Bonk (0 Mana)");
        Console.WriteLine("5. Rest (Regain stamina and Mana)");
        Console.WriteLine("6. Use a party item");
        Console.Write("Choose an action: ");
        string choice = Console.ReadLine();

        Console.WriteLine();

        Character target;
        if (choice == "1" && CurrentMana >= 20 && CurrentStamina >= 5)
        {
            target = ChooseTarget(enemies);
            if (target == null) return;
            CurrentMana -= 20;
            CurrentStamina -=5;
            target.TakeDamage(AttackPower); // Uses Mana-scaled AttackPower
        }
        else if (choice == "2" && CurrentMana >= 30 && CurrentStamina >= 5)
        {
            if (enemies == null)
            {
                return;
            }
            CurrentMana -= 30;
            CurrentStamina -=5;
            foreach (Character i in enemies)
            {
                i.TakeDamage(AttackPower/3);
            }
        }
        else if (choice == "3" && CurrentMana >= 25)
        {
            CastManaShield();
        }
        else if (choice == "4" && CurrentStamina > 10)
        {
            target = ChooseTarget(enemies);
            if (target == null) return;
            CurrentStamina -= 10;
            target.TakeDamage(Strength); // Base low physical strength bonk
        }
        else if (choice == "6")
        {
            UsePartyItem(allies, enemies);
        }
        else
        {
            RefillStamina(50);
            RefillMana(50);
        }
        Console.WriteLine();
    }
}