namespace SAD_Character_Creator
{
    internal class Difficulty
    {
        // Id used by the game, e.g. "Hard"
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        // Applied to a scenario's default starting treasury
        public decimal TreasuryMultiplier { get; set; } = 1m;
        // Percent adjustments to the scenario's journey event counts, e.g. 20 gives 20% more
        public int JourneyPositiveModifier { get; set; }
        public int JourneyNeutralModifier { get; set; }
        public int JourneyNegativeModifier { get; set; }

        public static int ApplyModifier(int count, int percent) =>
            Math.Max(0, (int)Math.Round(count * (100 + percent) / 100m, MidpointRounding.AwayFromZero));

        public int GetStartingTreasury(Scenario scenario) =>
            (int)Math.Round(scenario.DefaultTreasury * TreasuryMultiplier, MidpointRounding.AwayFromZero);
    }
}
