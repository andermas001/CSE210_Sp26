public class PartyInventory
{
    public List<Item> Items {get;} = new List <Item> ();
    public int Gold {get; set;} = 50;

    public void AddItem(Item item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        Items.Add(item);
        Console.WriteLine($"🎒 Added [{item.Name}] to party inventory!");
    }
    public void DisplayInventory()
    {
        Console.WriteLine($"\n=== 🎒 PARTY INVENTORY (Gold: {Gold} 🪙) ===");
        if (Items.Count == 0)
        {
            Console.WriteLine("Your bag is currently empty.");
            return;
        }

        for(int i = 0; i< Items.Count; i++)
        {
            string itemInfo = Items[i] is Equipment equipment
                ? $"ATK +{equipment.BonusStrength}, DEF +{equipment.BonusDefense}"
                : Items[i].ItemDescription;
            Console.WriteLine($"{i + 1}. {Items[i].Name} ({Items[i].Type}) - {itemInfo}");
        }
    }

    public void UseItemMenu(List<Character> party, List<Character> enemies = null)
    {
        if (Items.Count == 0 || !Items.Any(item => item != null))
        {
            Console.WriteLine("No items to use!");
            return;
        }
        DisplayInventory();
        Console.WriteLine("\nSelect item number to use (or 0 to cancel)");
        if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= Items.Count)
        {
            Item selectedItem = Items[choice - 1];

            if (selectedItem is Equipment equipment)
            {
                Character equipTarget = ChooseTarget(party, "Select who should equip it:");
                if (equipTarget == null) return;

                Equipment previous = equipTarget.EquipItem(equipment);
                Items.RemoveAt(choice - 1);
                if (previous != null) Items.Add(previous);
                return;
            }

            if (selectedItem is Potion potion)
            {
                List<Character> targets = potion.RequiresEnemyTarget ? enemies : party;
                string prompt = potion.RequiresEnemyTarget
                    ? "Select an enemy to target:"
                    : "Select who to use it on:";

                if (targets == null || !targets.Any(character => character.IsAlive))
                {
                    Console.WriteLine(potion.RequiresEnemyTarget
                        ? "This potion can only be used during combat."
                        : "There are no valid party members to use this on.");
                    return;
                }

                Character target = ChooseTarget(targets, prompt);
                if (potion.ApplyEffect(target)) Items.RemoveAt(choice - 1);
                return;
            }

            Character user = ChooseTarget(party, "Select who should use it:");
            if (user == null) return;
            selectedItem.Use(user);
            if (selectedItem.Type == ItemType.Consumable) Items.RemoveAt(choice - 1);
        }
    }

    private static Character ChooseTarget(List<Character> targets, string prompt)
    {
        var livingTargets = targets.Where(character => character.IsAlive).ToList();
        if (livingTargets.Count == 0) return null;

        Console.WriteLine($"\n{prompt}");
        for (int i = 0; i < livingTargets.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {livingTargets[i].Name} (HP: {livingTargets[i].Health}/{livingTargets[i].MaxHealth})");
        }
        Console.Write("Choice: ");
        return int.TryParse(Console.ReadLine(), out int choice) &&
               choice > 0 &&
               choice <= livingTargets.Count
            ? livingTargets[choice - 1]
            : null;
    }
}