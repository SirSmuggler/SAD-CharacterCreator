using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    // Describes a Cource or activity that can be taken by a character
    internal class Cource
    {
        int id;
        string name;
        string description;
        List<Reward> rewards;
        // Multiple different paths can grant the same Cource, so a Cource can have multiple prerequisites
        List<Prerequisite> prerequisites;
    }
}
