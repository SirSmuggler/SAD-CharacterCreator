using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    // Lists the Activities that must be completed before this Activity can be taken
    internal class Prerequisite
    {
        // All of these Activities must be completed (AND); the Activity's list of Prerequisites is OR
        public List<int> RequiredActivityIds { get; set; } = [];
    }
}
