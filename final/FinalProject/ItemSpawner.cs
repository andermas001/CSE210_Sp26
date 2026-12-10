public static class ItemSpawner
{
    public static Item GenerateLoot(int floorLvl)
    {
        floorLvl = Math.Max(1, floorLvl);
        int roll = Random.Shared.Next(100);

        if (roll < 20)
        {
            int amount = 30 + (floorLvl * 10);
            return new Potion("Health Potion", $"Restores up to {amount} HP.", PotionType.Health,
                value: 20 + (floorLvl * 5), magnitude: amount, duration: 0);
        }

        if (roll < 35)
        {
            int amount = 30 + (floorLvl * 10);
            return new Potion("Mana Potion", $"Restores up to {amount} Mana.", PotionType.Mana,
                value: 20 + (floorLvl * 5), magnitude: amount, duration: 0);
        }

        if (roll < 60)
        {
            return Random.Shared.Next(7) switch
            {
                0 => new Potion("Elixir of Strength", "Raises attack power for 3 turns.", PotionType.Strength,
                    value: 35, magnitude: 5 + floorLvl, duration: 3),
                1 => new Potion("Swiftness Potion", "Raises speed for 3 turns.", PotionType.Speed,
                    value: 30, magnitude: 8 + floorLvl, duration: 3),
                2 => new Potion("Potion of Invulnerability", "Negates incoming damage for 1 turn.", PotionType.Invulnerability,
                    value: 60, duration: 1),
                3 => new Potion("Potion of Weakness", "Weakens an enemy's attacks for 3 turns.", PotionType.Weakness,
                    value: 40, magnitude: 5 + floorLvl, duration: 3),
                4 => new Potion("Poison Flask", "Poisons an enemy for 3 turns.", PotionType.poison,
                    value: 40, magnitude: 5 + floorLvl, duration: 3),
                5 => new Potion("Potion of Exposure", "Makes an enemy take 25% more damage for 3 turns.", PotionType.Vulnerability,
                    value: 45, magnitude: 25, duration: 3),
                _ => new Potion("Stamina Tonic", "Restores up to 40 Stamina.", PotionType.Stamina,
                    value: 25, magnitude: 40, duration: 0)
            };
        }

        if (roll < 85)
        {
            return Random.Shared.Next(3) switch
            {
                0 => new Equipment($"Iron Sword +{floorLvl}", "A well-balanced steel blade.", ItemType.Weapon,
                    bonusStrength: 4 + (floorLvl * 3), bonusDefense: 0, value: 40 + (floorLvl * 10)),
                1 => new Equipment($"War Axe +{floorLvl}", "A heavy axe built for powerful strikes.", ItemType.Weapon,
                    bonusStrength: 6 + (floorLvl * 3), bonusDefense: 0, value: 50 + (floorLvl * 12)),
                _ => new Equipment($"Heavy Shield +{floorLvl}", "A sturdy shield that improves protection.", ItemType.Armor,
                    bonusStrength: 0, bonusDefense: 5 + (floorLvl * 2), value: 40 + (floorLvl * 10))
            };
        }

        return new Equipment($"Plate Mail +{floorLvl}", "Heavy protective armor.", ItemType.Armor,
            bonusStrength: 0, bonusDefense: 3 + (floorLvl * 2), value: 50 + (floorLvl * 10));
    }
}
