using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    // Lists the Cources that must be completed before this Cource can be taken
    internal class Prerequisite
    {
        // All of these Cources must be completed (AND); the Cource's list of Prerequisites is OR
        public List<int> RequiredCourceIds { get; set; } = [];
    }
}
