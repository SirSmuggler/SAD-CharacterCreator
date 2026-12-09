using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    // Describes a Activity or activity that can be taken by a character
    internal class Activity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        // A repeatable Activity can be performed again after it has been completed
        public bool Repeatable { get; set; }
        public Reward Reward { get; set; } = new Reward();
        // Multiple different paths can grant the same Activity, so a Activity can have multiple prerequisites
        public List<Prerequisite> Prerequisites { get; set; } = new List<Prerequisite>();

        // Name prefixed with B (basic) or A (advanced), $ (cash reward) and T (trait reward), used when selecting activities
        [System.Text.Json.Serialization.JsonIgnore]
        public string SelectionName
        {
            get
            {
                List<string> prefixes = [Prerequisites.Count == 0 ? "B" : "A"];
                if (Reward.Cash != 0)
                    prefixes.Add("$");
                if (Reward.TraitIds.Count > 0)
                    prefixes.Add("T");
                return $"{string.Join(" ", prefixes)} - {Name}";
            }
        }

        // An Activity is available if it is repeatable or has not been completed, and either has no prerequisites
        // or all required activities of at least one alternative have been completed
        public bool IsAvailable(ICollection<int> completedActivityIds)
        {
            return (Repeatable || !completedActivityIds.Contains(Id))
                && (Prerequisites.Count == 0
                    || Prerequisites.Any(p => p.RequiredActivityIds.All(completedActivityIds.Contains)));
        }
    }
}
