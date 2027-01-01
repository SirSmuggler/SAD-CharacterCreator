using System.Text.Json.Serialization;

namespace SAD_Character_Creator
{
    [JsonConverter(typeof(JsonStringEnumConverter<EquipmentCategory>))]
    public enum EquipmentCategory
    {
        Weapons,
        Clothing,
        Misc
    }
}
