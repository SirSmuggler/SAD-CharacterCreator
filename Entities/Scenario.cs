namespace SAD_Character_Creator
{
    // The journey a team prepares for. Provides defaults for new teams and the starting loot id used by the mod export
    internal class Scenario
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int DefaultMembers { get; set; } = 3;
        public int DefaultTreasury { get; set; }
        public int DefaultPreparationYears { get; set; } = 5;
        // Shown in the equipment shop as advice on what to buy
        public string ShopHint { get; set; } = "";
        // First part of the game's starting loot id, the difficulty id is appended, e.g. "Trading_StartingLoot" + "_Hard"
        public string LootIdPrefix { get; set; } = "";

        public string GetLootId(Difficulty difficulty) => $"{LootIdPrefix}_{difficulty.Id}";
    }
}
