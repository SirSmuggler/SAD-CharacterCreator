using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    // Describes a Cource or activity that can be taken by a character
    internal class Cource
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public Reward Reward { get; set; } = new Reward();
        // Multiple different paths can grant the same Cource, so a Cource can have multiple prerequisites
        public List<Prerequisite> Prerequisites { get; set; } = new List<Prerequisite>();
    }
}
