namespace SAD_Character_Creator
{
    internal partial class NewTeam : Form
    {
        public int MemberCount => (int)nudMembers.Value;
        public int PreparationYears => (int)nudYears.Value;
        public int StartingTreasury => (int)nudTreasury.Value;

        public NewTeam()
        {
            InitializeComponent();
        }
    }
}
