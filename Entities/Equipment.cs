using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    internal class Equipment
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int Cost { get; set; }
        public EquipmentCategory Category { get; set; } = EquipmentCategory.Misc;
        // Amount per unit in the game's loot tables. 0 means each unit is a separate loot entry
        public int Multiplier { get; set; }
    }
}
