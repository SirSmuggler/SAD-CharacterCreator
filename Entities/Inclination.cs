using System.Text.Json.Serialization;

namespace SAD_Character_Creator
{
    // A character's attitude towards an attribute, exported to the mod as SkillInclinations
    [JsonConverter(typeof(JsonStringEnumConverter<Inclination>))]
    internal enum Inclination
    {
        Interested,
        Indifferent
    }
}
