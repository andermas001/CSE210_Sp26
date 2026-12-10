public enum PotionType
{
    Health,
    Mana,
    Strength,
    Speed,
    ManaPower, 
    Invulnerability,
    Vulnerability, 
    Weakness,
    poison,
    Stamina
}

public class Potion : Item
{
    public PotionType PotionType {get;}
    public int Magnitude {get;}
    public int Duration {get;}
    public bool RequiresEnemyTarget =>
        PotionType is PotionType.Weakness or PotionType.Vulnerability or PotionType.poison;
    
    public Potion(string name, string description, PotionType type, int value, int magnitude = 0, int duration = 1) 
    : base (name, description, ItemType.Consumable, value)
    {
        PotionType = type;
        Magnitude = magnitude;
        Duration = duration;
    }

    public override void Use(Character user)
    {
        ApplyEffect(user);
    }

    public bool ApplyEffect(Character target)
    {
        if (target == null || !target.IsAlive) return false;

        if (PotionType == PotionType.Health && target.Health >= target.MaxHealth)
        {
            Console.WriteLine($"{target.Name} is already at full health.");
            return false;
        }
        if (PotionType == PotionType.Mana && target.CurrentMana >= target.Mana)
        {
            Console.WriteLine($"{target.Name} already has full mana.");
            return false;
        }
        bool requiresMagnitude = PotionType != PotionType.Invulnerability;
        bool requiresDuration = PotionType is PotionType.Strength or PotionType.ManaPower or
            PotionType.Speed or PotionType.Vulnerability or PotionType.Weakness or
            PotionType.poison or PotionType.Invulnerability;
        if ((requiresMagnitude && Magnitude <= 0) || (requiresDuration && Duration <= 0))
        {
            Console.WriteLine($"{Name} has no usable effect.");
            return false;
        }

        switch (PotionType)
        {
            case PotionType.Health:
                target.RecievedHealing(Magnitude);
                break;
            case PotionType.Mana:
                target.RefillMana(Magnitude);
                break;
            case PotionType.Strength:
            case PotionType.ManaPower:
                target.RecievedBuff(Magnitude, Duration);
                break;
            case PotionType.Speed:
                target.ApplySpeedBuff(Magnitude, Duration);
                break;
            case PotionType.Invulnerability:
                target.ApplyInvulnerability(Duration);
                break;
            case PotionType.Vulnerability:
                target.ApplyVulnerability(Magnitude, Duration);
                break;
            case PotionType.Weakness:
                target.ApplyWeakness(Magnitude, Duration);
                break;
            case PotionType.poison:
                target.ApplyPoison(Magnitude, Duration);
                break;
            case PotionType.Stamina:
                if (target.CurrentStamina >= target.Stamina)
                {
                    Console.WriteLine($"{target.Name} already has full stamina.");
                    return false;
                }
                target.RefillStamina(Magnitude);
                break;
            default:
                return false;
        }

        return true;
    }
}