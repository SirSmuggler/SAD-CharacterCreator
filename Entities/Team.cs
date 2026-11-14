using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    internal class Team
    {
        public List<Character> Characters { get; set; } = new();
        public int TeamTreasury { get; set; }
        public List<Equipment> Equipment { get; set; } = new();
    }
}
