using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    // A quantity of one kind of Equipment owned by a team
    internal class EquipmentStack
    {
        public string EquipmentId { get; set; } = "";
        public int Quantity { get; set; }
    }
}
