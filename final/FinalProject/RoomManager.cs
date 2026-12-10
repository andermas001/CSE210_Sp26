public enum RoomType{ Combat, Tresure, Fountain, Trap, Merchant}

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

        if (roll < 50)
        {
            Type = RoomType.Combat;
            var (enemies, desc) = MobSpawner.GenerateEncounter(floorLvl);
            Monsters = enemies;
            Description = $"⚔️ COMBAT ROOM: {desc}";
        }

        else if (roll < 73)
        {
            Type = RoomType.Tresure;
            FoundLoot = ItemSpawner.GenerateLoot(floorLvl);
            Description = "📦 TREASURE ROOM: You find an ornate dust-covered chest sitting in the center of the room.";
        }

        else if (roll < 83)
        {
            Type = RoomType.Fountain;
            Description = "⛲ MYSTICAL FOUNTAIN: Crystal clear waters glow with restorative magic.";
        }
        else if (roll < 93)
        {
            Type = RoomType.Trap;
            Description = "⚠️ TRAP ROOM: You hear a click beneath your boots! Pressure plates trigger swinging scythes!";
        }
        else
        {
            Type = RoomType.Merchant;
            FoundLoot = ItemSpawner.GenerateLoot(floorLvl);
            Description = "🧙 WANDERING MERCHANT: A traveling trader offers one curious item for sale.";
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

            case RoomType.Merchant:
                int price = Math.Max(1, FoundLoot.Value);
                Console.WriteLine($"The merchant offers {FoundLoot.Name} for {price} Gold.");
                Console.Write("Buy it? (y/n): ");
                if (Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) == true)
                {
                    if (inventory.Gold >= price)
                    {
                        inventory.Gold -= price;
                        inventory.AddItem(FoundLoot);
                    }
                    else
                    {
                        Console.WriteLine("You don't have enough Gold.");
                    }
                }
                else
                {
                    Console.WriteLine("You leave the merchant's offer behind.");
                }
                break;

            case RoomType.Combat:
                Console.WriteLine("");
                // use generate encounter to generate random battle encounter
                break;
        }
    }

}