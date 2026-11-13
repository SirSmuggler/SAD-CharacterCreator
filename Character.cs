using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    internal class Character
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int Cash { get; set; }
        public List<int> CompletedActivityIds { get; set; } = new();
        public List<AttributeValue> AttributeValues { get; set; } = new();
        public List<Trait> Traits { get; set; } = new();
    }
}
