using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    internal class Trait
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public bool IsNegative { get; set; }
    }
}
