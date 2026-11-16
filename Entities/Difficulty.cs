namespace SAD_Character_Creator
{
    internal class Difficulty
    {
        // Id used by the game, e.g. "Hard"
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        // Applied to a scenario's default starting treasury
        public decimal TreasuryMultiplier { get; set; } = 1m;

        public int GetStartingTreasury(Scenario scenario) =>
            (int)Math.Round(scenario.DefaultTreasury * TreasuryMultiplier, MidpointRounding.AwayFromZero);
    }
}
