using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    // Describes the rewards for completing a Cource
    internal class Reward
    {
        public List<int> PerqIds { get; set; } = [];
        public List<AttributeValue> AttributeValues { get; set; } = [];
        public int Cash { get; set; }
    }
}
