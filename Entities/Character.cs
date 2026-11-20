using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SAD_Character_Creator
{
    internal class Character
    {
        public const int MinStartingAge = 16;
        public const int MaxStartingAge = 80;

        // Stable identity used by relations between team members
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";

        [JsonIgnore]
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string Description { get; set; } = "";
        public int Age { get; set; } = MinStartingAge;
        // Height in centimeters and weight in kilograms, 0 until stated at boarding
        public int Height { get; set; }
        public int Weight { get; set; }
        public Gender Gender { get; set; } = Gender.Male;
        public int Cash { get; set; }
        public List<int> CompletedActivityIds { get; set; } = new();
        public List<AttributeValue> AttributeValues { get; set; } = new();
        public List<Trait> Traits { get; set; } = new();
        public List<string> FavoriteFoodIds { get; set; } = new();
        public List<string> FavoriteRelaxationIds { get; set; } = new();
        public List<CharacterRelation> Relations { get; set; } = new();

        // Records the Activity as completed and adds its attribute and trait rewards.
        // Cash is left to the caller since it may go to the character or to a team treasury.
        public void ApplyActivity(Activity activity, IReadOnlyDictionary<int, Trait> traits)
        {
            CompletedActivityIds.Add(activity.Id);

            foreach (AttributeValue reward in activity.Reward.AttributeValues)
            {
                ApplyAttribute(reward.AttributeId, reward.Value, reward.Inclination);
            }

            foreach (int traitId in activity.Reward.TraitIds)
            {
                if (traits.TryGetValue(traitId, out Trait? trait) && !Traits.Any(t => t.Id == traitId))
                {
                    Traits.Add(trait);
                }
            }
        }

        public void ApplyAttribute(int attributeId, int value, Inclination? inclination)
        {
            AttributeValue? existing = AttributeValues.FirstOrDefault(a => a.AttributeId == attributeId);
            if (existing is null)
            {
                AttributeValues.Add(new AttributeValue { AttributeId = attributeId, Value = value, Inclination = inclination });
            }
            else
            {
                existing.Value += value;
                // An opposite inclination cancels the existing one back to neutral
                if (inclination is not null)
                {
                    existing.Inclination = existing.Inclination is null || existing.Inclination == inclination
                        ? inclination
                        : null;
                }
            }
        }

        public int GetAttribute(int attributeId) =>
            AttributeValues.FirstOrDefault(a => a.AttributeId == attributeId)?.Value ?? 0;
    }
}
