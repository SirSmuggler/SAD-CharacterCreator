using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    internal class Team
    {
        public List<Character> Characters { get; set; } = new();
        // Null for teams saved before scenarios existed
        public string? ScenarioId { get; set; }
        public string? DifficultyId { get; set; }
        public int TeamTreasury { get; set; }
        public List<EquipmentStack> Equipment { get; set; } = new();
        public int PreparationYears { get; set; }
        // Number of preparation years that have been played so far
        public int CurrentYear { get; set; }
    }
}
