using System;
using System.Collections.Generic;
using System.Text;

namespace SAD_Character_Creator
{
    // Lists the Cources that must be completed before this Cource can be taken
    internal class Prerequisite
    {
        int id;
        int courceId;
        List<Cource> preReqCources;
    }
}
