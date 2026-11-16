using System.Text.Json.Serialization;

namespace SAD_Character_Creator
{
    [JsonConverter(typeof(JsonStringEnumConverter<Gender>))]
    internal enum Gender
    {
        Male,
        Female
    }
}
