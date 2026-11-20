namespace SAD_Character_Creator
{
    // Creates a character headline from the character's two highest attributes. The order of the attributes does not matter.
    internal static class HeadlineGenerator
    {
        public const string JackOfAllTrades = "Jack of all trades";

        private static readonly Dictionary<string, string> Headlines = new(StringComparer.OrdinalIgnoreCase)
        {
            [Key("Intellectual", "Healing")] = "Doctor",
            [Key("Healing", "Farming")] = "Veterinarian",
            [Key("Intellectual", "Physical")] = "Field scholar",
            [Key("Intellectual", "Combat")] = "Strategist",
            [Key("Intellectual", "Cooking")] = "Culinary scholar",
            [Key("Intellectual", "Farming")] = "Agronomist",

            [Key("Physical", "Combat")] = "Gladiator",
            [Key("Physical", "Construction")] = "Stonemason",
            [Key("Physical", "Cooking")] = "Pitmaster",
            [Key("Physical", "Crafting")] = "Blacksmith",
            [Key("Physical", "Farming")] = "Farmhand",
            [Key("Physical", "Healing")] = "Rescuer",

            [Key("Combat", "Construction")] = "Siege engineer",
            [Key("Combat", "Cooking")] = "Camp cook",
            [Key("Combat", "Crafting")] = "Weaponsmith",
            [Key("Combat", "Farming")] = "Field warden",
            [Key("Combat", "Healing")] = "Battlefield medic",

            [Key("Construction", "Crafting")] = "Builder",
            [Key("Construction", "Cooking")] = "Oven builder",
            [Key("Construction", "Farming")] = "Barnwright",
            [Key("Construction", "Healing")] = "Infirmary builder",
            [Key("Construction", "Intellectual")] = "Architect",

            [Key("Cooking", "Crafting")] = "Kitchen outfitter",
            [Key("Cooking", "Farming")] = "Farmstead cook",
            [Key("Cooking", "Healing")] = "Tonic brewer",

            [Key("Crafting", "Farming")] = "Plowwright",
            [Key("Crafting", "Healing")] = "Apothecary",
            [Key("Crafting", "Intellectual")] = "Engineer",
        };

        // Returns null when no headline is defined for the character's top attributes
        public static string? Generate(Character character, IReadOnlyDictionary<int, Attribute> attributes)
        {
            List<(string Name, int Value)> ranked = character.AttributeValues
                .Where(a => a.Value > 0 && attributes.ContainsKey(a.AttributeId))
                .Select(a => (attributes[a.AttributeId].Name, a.Value))
                .OrderByDescending(a => a.Value)
                .ToList();

            if (ranked.Count < 2)
            {
                return null;
            }

            // Three or more attributes sharing a top two position means there is no clear pair
            if (ranked.Count > 2 && ranked[2].Value == ranked[1].Value)
            {
                return JackOfAllTrades;
            }

            return Headlines.GetValueOrDefault(Key(ranked[0].Name, ranked[1].Name));
        }

        private static string Key(string first, string second) =>
            string.Compare(first, second, StringComparison.OrdinalIgnoreCase) <= 0 ? $"{first}+{second}" : $"{second}+{first}";
    }
}
