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
        public TeamPhase Phase { get; set; } = TeamPhase.Preparation;
        public List<EventRecord> EventHistory { get; set; } = new();
        // Classification of each journey event slot and the number already played. The event is picked when its slot is played
        public List<EventClassification> JourneyClassifications { get; set; } = new();
        public int JourneyIndex { get; set; }
    }

    [System.Text.Json.Serialization.JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter))]
    internal enum TeamPhase
    {
        Preparation,
        Journey,
        Done
    }
}
