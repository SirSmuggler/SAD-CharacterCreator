using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SAD_Character_Creator
{
    // A value for a specific Attribute
    internal class AttributeValue
    {
        public int AttributeId { get; set; }
        public int Value { get; set; }
        // On a character: the current inclination. On a reward: the inclination the character gets
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Inclination? Inclination { get; set; }
    }
}
