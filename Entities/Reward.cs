using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    // Describes the rewards for completing a Activity
    internal class Reward
    {
        public List<int> TraitIds { get; set; } = [];
        public List<AttributeValue> AttributeValues { get; set; } = [];
        public int Cash { get; set; }
    }
}
