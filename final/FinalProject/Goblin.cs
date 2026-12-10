class Goblin : Monster
{
    public Goblin(string name, int level) :  base(name, 
    maxHp: 30 +(level*10), 
    speed: 12 + (level *3),
    defense: 1 + level, 
    stamina: 50 + (level *5), 
    strength: 5 + (level *2),
    mana: 10,
    level:level
    )
    {
        _xpReward = 15 + (level * 5);
    }

    public override void TakeTurn(List<Character> allies, List<Character> enemies)
    {
        Character target = ChooseTarget(enemies);
        
        if (target != null)
        {
            Console.WriteLine($"\n⚔️ {Name} (Goblin) spots a weak link and lunges at {target.Name}!");
            double rawDamage = Strength;
            target.TakeDamage(ChooseWeightedAttackDamage(rawDamage));
        }
    }
}