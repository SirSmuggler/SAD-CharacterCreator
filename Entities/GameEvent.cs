using System.Text.Json.Serialization;

namespace SAD_Character_Creator
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    internal enum EventClassification
    {
        Positive,
        Neutral,
        Negative
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    internal enum EventTargetType
    {
        // The team as a whole, effects with a member scope apply to every member
        Team,
        RandomMembers,
        HighestAttribute,
        LowestAttribute,
        HasTrait,
        HasNegativeTrait,
        Oldest,
        Youngest,
        UserChoice
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    internal enum EventConditionType
    {
        AttributeAtLeast,
        AttributeAtMost,
        HasTrait,
        HasNegativeTrait,
        TreasuryAtLeast
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    internal enum EventEffectType
    {
        Credits,
        Attribute,
        SetInclination,
        AddTrait,
        RemoveTrait,
        RemoveRandomNegativeTrait,
        GainEquipment,
        LoseEquipment,
        BlackMarket,
        AddFavoriteFood,
        AddFavoriteRelaxation,
        // The user picks one of the current targets, following effects only apply to that member
        SelectMember
    }

    // A random occurrence that happens to the team at the end of a preparation year or during the journey
    internal class GameEvent
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        // <Character> is replaced with the name(s) of the targeted member(s)
        public string Description { get; set; } = "";
        public EventClassification Classification { get; set; } = EventClassification.Neutral;
        public bool Repeatable { get; set; }
        public bool EndOfYear { get; set; } = true;
        public bool Journey { get; set; } = true;
        // Empty means available for all scenarios / difficulties
        public List<string> ScenarioIds { get; set; } = new();
        public List<string> DifficultyIds { get; set; } = new();
        public EventTarget Target { get; set; } = new();
        // All conditions must be met by at least one member (or the team) for the event to occur
        public List<EventCondition> Conditions { get; set; } = new();
        // The user picks one option, an event with a single option is simply acknowledged
        public List<EventOption> Options { get; set; } = new();

        public override string ToString() => Name;
    }

    internal class EventTarget
    {
        public EventTargetType Type { get; set; } = EventTargetType.Team;
        // Number of members for RandomMembers and UserChoice
        public int Count { get; set; } = 1;
        public int? AttributeId { get; set; }
        public int? TraitId { get; set; }
    }

    internal class EventCondition
    {
        public EventConditionType Type { get; set; }
        public int? AttributeId { get; set; }
        public int? TraitId { get; set; }
        public int Value { get; set; }
    }

    internal class EventOption
    {
        public string Label { get; set; } = "OK";
        // Paid from the treasury, the option is disabled when the team cannot afford it
        public int Cost { get; set; }
        public List<EventEffect> Effects { get; set; } = new();

        public override string ToString() => Cost > 0 ? $"{Label} ({Cost:N0})" : Label;
    }

    internal class EventEffect
    {
        public EventEffectType Type { get; set; }
        // Credits, attribute change or equipment quantity
        public int Value { get; set; }
        // Null for Attribute / SetInclination means the user selects the attribute, RandomAttribute picks one at random
        public int? AttributeId { get; set; }

        public const int RandomAttribute = -1;
        public Inclination? Inclination { get; set; }
        public int? TraitId { get; set; }
        public string? EquipmentId { get; set; }
        // AddFavoriteFood: a food id, or UserSelectsFood / RandomFood
        public string? FoodId { get; set; }

        public const string UserSelectsFood = "*UserSelects";
        public const string RandomFood = "*Random";

        // AddFavoriteRelaxation: a relaxation activity id, or UserSelectsRelaxation / RandomRelaxation
        public string? RelaxationId { get; set; }

        public const string UserSelectsRelaxation = "*UserSelects";
        public const string RandomRelaxation = "*Random";
        // BlackMarket: price increase in percent
        public int MarkupPercent { get; set; }
        // BlackMarket: number of random items offered per category
        public int ItemsPerCategory { get; set; } = 2;
    }

    // An event that has happened to a team, used for non repeatable events and the last year protection
    internal class EventRecord
    {
        public int EventId { get; set; }
        public EventClassification Classification { get; set; }
        public bool Journey { get; set; }
        public int Year { get; set; }
    }
}
