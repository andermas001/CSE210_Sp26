public abstract class  Monster : Character
{
    protected int _xpReward;

    protected Monster(string name, int maxHp, double speed, double defense, int stamina, double strength, int mana, int level) 
    : base(name, maxHp, speed, defense, stamina, strength, mana)
    {
        Lvl = level;
    }

    public virtual int XpGiven() 
    {
        return _xpReward;
    }

    public override Character ChooseTarget(List<Character> targets)
    {
        var livingTargets = targets.Where(target => target.IsAlive).ToList();
        if (livingTargets.Count == 0) return null;

        var weights = livingTargets
            .Select(target => 1 + (2 * (1 - (double)target.Health / target.MaxHealth)))
            .ToArray();
        double roll = Random.Shared.NextDouble() * weights.Sum();

        for (int i = 0; i < livingTargets.Count; i++)
        {
            roll -= weights[i];
            if (roll < 0) return livingTargets[i];
        }

        return livingTargets[^1];
    }

    protected double ChooseWeightedAttackDamage(double baseDamage, double powerMultiplier = 1.5)
    {
        double missingHealth = 1 - ((double)Health / MaxHealth);
        double powerAttackChance = 0.15 + (missingHealth * 0.3);
        if (Random.Shared.NextDouble() < powerAttackChance)
        {
            Console.WriteLine($"{Name} commits to a powerful attack!");
            return baseDamage * powerMultiplier;
        }

        return baseDamage;
    }
}