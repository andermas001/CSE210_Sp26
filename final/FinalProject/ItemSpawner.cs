public static class ItemSpawner
    {
        private static Random _rand = new Random();

        public static Item GenerateLoot(int floorLvl)
        {
            int roll = _rand.Next(100);

            if (roll < 40) // 40% Health / Mana Potions
            {
                return new Potion(
                    "Health Potion", 
                    $"Restores {30 + (floorLvl * 10)} HP.", 
                    PotionType.Health, 
                    magnitude: 30 + (floorLvl * 10), 
                    duration: 0, 
                    value: 20 + (floorLvl * 5)
                );
            }
            else if (roll < 65) // 25% Tactical Potions (Strength/Speed/Invulnerability)
            {
                int pType = _rand.Next(0,5);
                return pType switch
                {
                    0 => new Potion("Elixir of Strength", "Grants bonus Attack for 3 turns.", PotionType.Strength, magnitude: 5 + floorLvl, duration: 3, value: 35),
                    1 => new Potion("Swiftness Potion", "Grants bonus Speed for 3 turns.", PotionType.Speed, magnitude: 8 + floorLvl, duration: 3, value: 30),
                    2 => new Potion("Potion of Invulnerability", "Negates damage for 1 turn.", PotionType.Invulnerability, magnitude: 0, duration: 1, value: 60),
                    3 => new Potion("Potion of Weakness", "weakens enemy oponents for 3 turns", PotionType.Weakness, magnitude:5 + floorLvl, duration: 3, value: 40),
                    _ => new Potion("Mana Potion", "Regenerates mana", PotionType.Mana,magnitude: 30 + (floorLvl * 10), duration: 0, value: 20 + (floorLvl * 5))
                };
            }
            else if (roll < 85) // 20% Weapons
            {
                return new Equipment(
                    $"Iron Sword +{floorLvl}", 
                    "A fine steel blade.", 
                    ItemType.Weapon, 
                    bonusStrength: 4 + (floorLvl * 3), 
                    bonusDefense: 0, 
                    value: 40 + (floorLvl * 10)
                );
            }
            else // 15% Armor
            {
                return new Equipment(
                    $"Plate Mail +{floorLvl}", 
                    "Heavy protective armor.", 
                    ItemType.Armor, 
                    bonusStrength: 0, 
                    bonusDefense: 3 + (floorLvl * 2), 
                    value: 50 + (floorLvl * 10)
                );
            }
        }
    }