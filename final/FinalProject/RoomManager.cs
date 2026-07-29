public enum RoomType{ Combat, Tresure, Fountain, Trap}

public class RoomManager
{
    public RoomType Type {get;}
    public string Description {get;}
    public List<Monster> Monsters {get;} = new List<Monster> ();
    public Item FoundLoot {get;}

    public static Random _rand = new Random();

    public RoomManager(int floorLvl)
    {
        int roll = _rand.Next(100);

        if (roll< 55)
        {
            Type = RoomType.Combat;
            var (enemies, desc) = MobSpawner.GenerateEncounter(floorLvl);
            Monsters = enemies;
            Description = $"⚔️ COMBAT ROOM: {desc}";
        }

        else if (roll < 80)
        {
            Type = RoomType.Tresure;
            FoundLoot = ItemSpawner.GenerateLoot(floorLvl);
            Description = "📦 TREASURE ROOM: You find an ornate dust-covered chest sitting in the center of the room.";
        }

        else if (roll < 90)
        {
            Type = RoomType.Fountain;
            Description = "⛲ MYSTICAL FOUNTAIN: Crystal clear waters glow with restorative magic.";
        }
        else
        {
            Type = RoomType.Trap;
            Description = "⚠️ TRAP ROOM: You hear a click beneath your boots! Pressure plates trigger swinging scythes!";
        }
    }

    public RoomManager(int floorLvl, List<Monster> bossEncounter, string bossDescription)
    {
        Type = RoomType.Combat;
        Monsters = bossEncounter;
        Description = bossDescription;
    }

    public void EnterRoom(List<Character> party, PartyInventory inventory)
    {
        Console.WriteLine("\n--------------------------------------------------");
        Console.WriteLine(Description);

        switch (Type)
        {
            case RoomType.Tresure:
                int goldFound = _rand.Next(15,45) * party[0].Lvl;
                inventory.Gold += goldFound;
                Console.WriteLine($"💰 You opened the chest and found {goldFound} Gold!");
                if (FoundLoot != null)
                {
                    inventory.AddItem(FoundLoot);
                }
                break;
            
            case RoomType.Fountain:
                Console.WriteLine("The party rests by the waters, fully restoring HP and Mana!");
                foreach (var hero in party)
                    {
                        if (hero.IsAlive)
                        {
                            hero.RecievedHealing(hero.MaxHealth);
                            hero.RefillMana(hero.Mana);
                        }
                    }
                break;
            
            case RoomType.Trap:
                int trapDamage = 10 + (_rand.Next(1, 5) * party[0].Lvl);
                Console.WriteLine($"Everyone in the party takes {trapDamage} trap damage!");
                foreach (var hero in party)
                {
                    if (hero.IsAlive)
                    {
                        hero.TakeDamage(trapDamage);
                    }
                    
                }
                break;

            case RoomType.Combat:
                Console.WriteLine("");
                // use generate encounter to generate random battle encounter
                break;
        }
    }

}