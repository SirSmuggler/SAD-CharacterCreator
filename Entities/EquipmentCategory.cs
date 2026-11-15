using System.Text.Json.Serialization;

namespace SAD_Character_Creator
{
    [JsonConverter(typeof(JsonStringEnumConverter<EquipmentCategory>))]
    internal enum EquipmentCategory
    {
        Weapons,
        Clothing,
        Misc
    }
}
