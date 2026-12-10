class Boss : Monster
{
    public Boss(string name, int level) :  base(name, 
    maxHp: 250 +(level*75), 
    speed: 10 + (level * 2),
    defense: 10 + (level * 4) , 
    stamina: 50 + (level * 10), 
    strength: 20 + (level * 5),
    mana: 10,
    level:level
    )
    {
        _xpReward = 200 + (level * 50);
    }
    public override void TakeTurn(List<Character> allies, List<Character> enemies)
    {
        Defending = false; 
        var livingHeroes = enemies.Where(h => h.IsAlive).ToList();
        if (livingHeroes.Count == 0) return;

        bool isWounded = Health < MaxHealth * 0.4;
        int action = ChooseWeightedAction(
            isWounded ? 35 : 55,
            isWounded ? 40 : 20,
            25);

        switch (action)
        {
            case 0:
                Character heavyTarget = ChooseTarget(livingHeroes);
                Console.WriteLine($"\n☠️ {Name} (BOSS) focuses its gaze on {heavyTarget.Name} and delivers a crushing blow!");
                heavyTarget.TakeDamage(ChooseWeightedAttackDamage(Strength + 15));
                break;

            case 1:
                Console.WriteLine($"\n🛡️ {Name} (BOSS) channels a dark barrier, raising its defense and recovering energy!");
                Defending = true;
                RecievedHealing(Lvl * 10);
                break;

            case 2:
                Console.WriteLine($"\n💥 {Name} (BOSS) slams the ground! Shockwaves rip through your entire party!");
                double damage = ChooseWeightedAttackDamage(Math.Max(1, Strength - 10));
                foreach (var hero in livingHeroes)
                {
                    hero.TakeDamage(damage);
                }
                break;
        }
    }

    private static int ChooseWeightedAction(params int[] weights)
    {
        int roll = Random.Shared.Next(weights.Sum());
        for (int i = 0; i < weights.Length; i++)
        {
            roll -= weights[i];
            if (roll < 0) return i;
        }

        return weights.Length - 1;
    }
}