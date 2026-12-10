public abstract class  Character
{
    private string _name;
    private int _health;
    private int _maxHealth;
    private int _lvl;
    private double _speed;
    private double _defense;
    private int _stamina;
    private int _currentStamina;
    private double _strength;
    private int _mana;
    private int _currentMana;
    private bool _defending;
    private int _buffedTurnsRemaining;
    private bool _buffed;
    private double _bonusAttackPower;
    private double _shield;
    private double _bonusSpeed;
    private int _speedBuffTurnsRemaining;
    private int _invulnerabilityTurnsRemaining;
    private int _weaknessTurnsRemaining;
    private double _weaknessMagnitude;
    private int _vulnerabilityTurnsRemaining;
    private double _vulnerabilityPercent;
    private int _poisonTurnsRemaining;
    private int _poisonDamage;
    private bool _isTakingTurn;
    private bool _skipNextBuffTick;
    private bool _skipNextSpeedBuffTick;
    private bool _skipNextInvulnerabilityTick;
    private bool _skipNextWeaknessTick;
    private bool _skipNextVulnerabilityTick;
    private bool _skipNextPoisonTick;
    internal PartyInventory PartyInventoryContext { get; set; }
    private Equipment _equippedWeapon;
    private Equipment _equippedArmor;

    // constructor
    protected Character(string name, int maxHp, double speed, double defense, int stamina, double strength, int mana)
    {
        _name = name;
        _maxHealth = maxHp;
        _speed = speed;
        _defense = defense;
        _stamina = stamina;
        _strength = strength;
        _health = _maxHealth;
        _mana = mana;
        _currentMana = _mana;
        _currentStamina = _stamina;
        _lvl = 1;
    }

    public string Name
    {
        get => _name;
        protected set => _name = value ?? throw new ArgumentException("Name cannot be null");
    }
    public int Health
    {
        get=> _health;
        protected set
        {
            _health = Math.Clamp(value, 0, _maxHealth);
        }
    }
    public int MaxHealth
    {
        get => _maxHealth;
        protected set => _maxHealth = value;
    }
    public int Lvl
    {
        get => _lvl;
        protected set => _lvl = (value > 0)
        ? value
        : throw new ArgumentOutOfRangeException("level cannot be less then 0");
    }
    public double Speed
    {
        get => _speed + _bonusSpeed;
        protected set => _speed = value - _bonusSpeed;
    }
    public double Defense
    {
        get => _defense + (_equippedArmor?.BonusDefense ?? 0);
        protected set => _defense = value - (_equippedArmor?.BonusDefense ?? 0);
    }
    public int Stamina{
        get => _stamina;
        protected set { _stamina = value;
        }
    }
    public int CurrentStamina
    {
        get => _currentStamina;
        protected set 
        {
            _currentStamina = Math.Clamp(value, 0, _stamina);
        }
    }
    public double Strength
    {
        get => Math.Max(1, _strength - _weaknessMagnitude);
        protected set => _strength = value + _weaknessMagnitude;
    }
    public int Mana
    {
        get => _mana;
        protected set => _mana = value;
    }
    public int CurrentMana 
    {
        get => _currentMana;
        protected set => _currentMana = (value > -1 && value <= _mana) 
        ? value 
        : throw new ArgumentOutOfRangeException("mana cannot be lower then 0 or higher then the max mana");
    }
    public Equipment EquippedWeapon => _equippedWeapon;
    public Equipment EquippedArmor => _equippedArmor;
    public virtual double AttackPower
    {
        get => Strength + BonusAttackPower + (_equippedWeapon?.BonusStrength ?? 0);
    }
    
    public bool Defending
    {
        get => _defending;
        protected set => _defending = value;
    }
    
    public int BuffedTurnsRemaining => _buffedTurnsRemaining;

    public double BonusAttackPower => _bonusAttackPower;

    public bool Buffed
    {
        get => _buffed;
        protected set => _buffed = value; 
    } 
    
    public bool IsAlive 
    {
        get => _health > 0;
    }

    public double Shield
    {
        get => _shield;
        protected set 
        {
            _shield = Math.Max(0, value);
        }
    }

    public int XpThreshold
    {
        get => (int)Math.Floor(100 * Math.Pow(Lvl, 1.2));
    }

    public abstract void TakeTurn(List<Character> allies, List<Character> enemies);

    public virtual void TakeDamage(double damage)
    {
        if (!IsAlive || damage <= 0) return;

        if (_invulnerabilityTurnsRemaining > 0)
        {
            Console.WriteLine($"✨ {Name}'s invulnerability negates the damage!");
            return;
        }

        double finalDamage = damage * (100 / (100 + Math.Max(0, Defense)));
        if (_vulnerabilityTurnsRemaining > 0)
        {
            finalDamage *= 1 + (_vulnerabilityPercent / 100);
        }
        if (Defending)
        {
            finalDamage *= 0.5;
        }
        finalDamage = Math.Ceiling(finalDamage);

        if (Shield > 0)
        {
            if (finalDamage <= Shield)
            {
                Shield -= finalDamage;
                Console.WriteLine($"🛡️ {Name}'s shield absorbed ALL {finalDamage} damage! (Shield left: {Shield})");
                return;
            }

            else
            {
                double absorbed = Shield;
                finalDamage -= Shield;
                Shield = 0;
                Console.WriteLine($"🛡️ {Name}'s shield broke after absorbing {absorbed} damage!");
            }
        }
        Health = (int)Math.Clamp(_health - finalDamage, 0, _maxHealth);
        Console.WriteLine($"{_name} took {finalDamage} damage! HP: {Health}/{MaxHealth}");

        if (!IsAlive)
        {
            Console.WriteLine($"💀 {_name} has been defeated!");
        }
    }

    public virtual void RecievedHealing(int amount)
    {
        if (!IsAlive) return;
        int previousHealth = _health;
        _health = Math.Clamp(_health + amount, 0, _maxHealth);
        Console.WriteLine($"{_name} was healed for {_health - previousHealth} HP! ({Health}/{MaxHealth})");
    }

    public virtual bool CalculateMiss()
    {
        double staminaPct;
        staminaPct = (double)_currentStamina / _stamina;

        // Base accuracy is 95%. If stamina drops below 15%, reduce accuracy proportionally
        double accuracy = 0.95;
        if (staminaPct < 0.15)
        {
            accuracy = -0.00008 * Math.Pow(staminaPct, 2) + 0.012 * staminaPct + .60;  
        }
        if (Random.Shared.NextDouble() > accuracy)
        {
            Console.WriteLine($"{_name} is exhausted and MISSED the attack!");
            return true;
        }
        else
        return false;
    }

    public virtual void RecievedBuff(double bonusDamage, int durationTurns)
    {
        if (!IsAlive) return;

        _bonusAttackPower = bonusDamage;
        _buffedTurnsRemaining = durationTurns;
        _skipNextBuffTick = _isTakingTurn;
        Console.WriteLine($"🔥 {Name} received a +{bonusDamage} Attack Power buff for {durationTurns} turns!");
        Buffed = true;
    }

    protected virtual void IsDefending()
    {
        _defending = true;
    }

    public virtual Character ChooseTarget(List<Character> Enemies)
    {
        return null;
    }

    public virtual Character ChooseAlly(List<Character> allies)
    {
        return null;
    }

    public virtual void RefillStamina(int amount)
    {
        if (!IsAlive) return;
        _currentStamina = Math.Clamp(_currentStamina + amount, 0, _stamina);
        Console.WriteLine($"{_name} has rested | Stamina:({_currentStamina}/{_stamina})");
    }

    public virtual void RefillMana(int amount)
    {
        if (!IsAlive) return;
        _currentMana = Math.Clamp(_currentMana + amount, 0, _mana);
        Console.WriteLine($"{_name} has rested | Mana: ({_currentMana}/{_mana})");
    }

    public virtual void ApplyShield(double amount)
    {
        if (!IsAlive) return;
        Shield += amount;
        Console.WriteLine($"🛡️ {Name} gained a {amount} HP shield! (Total Shield: {Shield})");
    }

    public virtual void BeginTurnEffects()
    {
        _isTakingTurn = true;
        if (_poisonTurnsRemaining > 0)
        {
            Console.WriteLine($"☠️ {Name} takes {_poisonDamage} poison damage.");
            TakeDamage(_poisonDamage);
        }
    }

    public virtual void UpdateStatusEfffects()
    {
        if (_skipNextBuffTick)
        {
            _skipNextBuffTick = false;
        }
        else if (_buffedTurnsRemaining > 0)
        {
            _buffedTurnsRemaining --;

            if (_buffedTurnsRemaining == 0)
            {
                _bonusAttackPower = 0;
                Buffed = false;
                Console.WriteLine($"⌛ {Name}'s Attack Power buff has expired.");
            }
            else
            {
                Console.WriteLine($"🔥 {Name}'s buff is active (+{_bonusAttackPower} ATK, {_buffedTurnsRemaining} turns left).");
            }
        }

        if (_skipNextSpeedBuffTick)
        {
            _skipNextSpeedBuffTick = false;
        }
        else if (_speedBuffTurnsRemaining > 0 && --_speedBuffTurnsRemaining == 0)
        {
            _bonusSpeed = 0;
            Console.WriteLine($"⌛ {Name}'s speed boost has expired.");
        }
        if (_skipNextInvulnerabilityTick)
        {
            _skipNextInvulnerabilityTick = false;
        }
        else if (_invulnerabilityTurnsRemaining > 0 && --_invulnerabilityTurnsRemaining == 0)
        {
            Console.WriteLine($"⌛ {Name}'s invulnerability has expired.");
        }
        if (_skipNextWeaknessTick)
        {
            _skipNextWeaknessTick = false;
        }
        else if (_weaknessTurnsRemaining > 0 && --_weaknessTurnsRemaining == 0)
        {
            _weaknessMagnitude = 0;
            Console.WriteLine($"⌛ {Name} is no longer weakened.");
        }
        if (_skipNextVulnerabilityTick)
        {
            _skipNextVulnerabilityTick = false;
        }
        else if (_vulnerabilityTurnsRemaining > 0 && --_vulnerabilityTurnsRemaining == 0)
        {
            _vulnerabilityPercent = 0;
            Console.WriteLine($"⌛ {Name} is no longer vulnerable.");
        }
        if (_skipNextPoisonTick)
        {
            _skipNextPoisonTick = false;
        }
        else if (_poisonTurnsRemaining > 0 && --_poisonTurnsRemaining == 0)
        {
            _poisonDamage = 0;
            Console.WriteLine($"⌛ {Name} has recovered from poison.");
        }
        _isTakingTurn = false;
    }

    public Equipment EquipItem(Equipment equip)
    {
        if (equip == null) throw new ArgumentNullException(nameof(equip));

        Equipment previous;
        if (equip.Type == ItemType.Weapon)
        {
            previous = _equippedWeapon;
            _equippedWeapon = equip;
            Console.WriteLine($"⚔️ {Name} equipped {equip.Name}! (+{equip.BonusStrength} ATK)");
        }
        else if (equip.Type == ItemType.Armor)
        {
            previous = _equippedArmor;
            _equippedArmor = equip;
            Console.WriteLine($"🛡️ {Name} equipped {equip.Name}! (+{equip.BonusDefense} DEF)");
        }
        else
        {
            throw new ArgumentException("Only weapons and armor can be equipped.", nameof(equip));
        }

        return previous;
    }

    public void ApplySpeedBuff(double amount, int durationTurns)
    {
        if (!IsAlive || durationTurns <= 0) return;
        _bonusSpeed = Math.Max(0, amount);
        _speedBuffTurnsRemaining = durationTurns;
        _skipNextSpeedBuffTick = _isTakingTurn;
        Console.WriteLine($"💨 {Name} gained +{_bonusSpeed} Speed for {durationTurns} turns!");
    }

    public void ApplyInvulnerability(int durationTurns)
    {
        if (!IsAlive || durationTurns <= 0) return;
        _invulnerabilityTurnsRemaining = durationTurns;
        _skipNextInvulnerabilityTick = true;
        Console.WriteLine($"✨ {Name} is invulnerable for {durationTurns} turns!");
    }

    public void ApplyWeakness(double amount, int durationTurns)
    {
        if (!IsAlive || durationTurns <= 0) return;
        _weaknessMagnitude = Math.Max(0, amount);
        _weaknessTurnsRemaining = durationTurns;
        _skipNextWeaknessTick = _isTakingTurn;
        Console.WriteLine($"⬇️ {Name}'s attacks are weakened for {durationTurns} turns!");
    }

    public void ApplyVulnerability(double percent, int durationTurns)
    {
        if (!IsAlive || durationTurns <= 0) return;
        _vulnerabilityPercent = Math.Max(0, percent);
        _vulnerabilityTurnsRemaining = durationTurns;
        _skipNextVulnerabilityTick = _isTakingTurn;
        Console.WriteLine($"🎯 {Name} takes extra damage for {durationTurns} turns!");
    }

    public void ApplyPoison(int damagePerTurn, int durationTurns)
    {
        if (!IsAlive || durationTurns <= 0) return;
        _poisonDamage = Math.Max(0, damagePerTurn);
        _poisonTurnsRemaining = durationTurns;
        _skipNextPoisonTick = _isTakingTurn;
        Console.WriteLine($"☠️ {Name} is poisoned for {durationTurns} turns!");
    }

    public string ActiveStatusEffects
    {
        get
        {
            var effects = new List<string>();
            if (Buffed) effects.Add($"ATK +{BonusAttackPower} ({BuffedTurnsRemaining})");
            if (_speedBuffTurnsRemaining > 0) effects.Add($"Speed +{_bonusSpeed} ({_speedBuffTurnsRemaining})");
            if (_invulnerabilityTurnsRemaining > 0) effects.Add($"Invulnerable ({_invulnerabilityTurnsRemaining})");
            if (_weaknessTurnsRemaining > 0) effects.Add($"Weakened ({_weaknessTurnsRemaining})");
            if (_vulnerabilityTurnsRemaining > 0) effects.Add($"Vulnerable ({_vulnerabilityTurnsRemaining})");
            if (_poisonTurnsRemaining > 0) effects.Add($"Poisoned ({_poisonTurnsRemaining})");
            if (Defending) effects.Add("Defending");
            return string.Join(", ", effects);
        }
    }

    protected void UsePartyItem(List<Character> allies, List<Character> enemies)
    {
        if (PartyInventoryContext == null)
        {
            Console.WriteLine("The party inventory is unavailable.");
            return;
        }

        PartyInventoryContext.UseItemMenu(allies, enemies);
    }

    protected void DisplayActiveStatusEffects()
    {
        Console.WriteLine($"Effects: {(string.IsNullOrEmpty(ActiveStatusEffects) ? "None" : ActiveStatusEffects)}");
    }
}