namespace SAD_Character_Creator
{
    internal partial class NewTeam : Form
    {
        public int MemberCount => (int)nudMembers.Value;
        public int PreparationYears => (int)nudYears.Value;
        public int StartingTreasury => (int)nudTreasury.Value;
        public Scenario? SelectedScenario => cbxScenario.SelectedItem as Scenario;
        public Difficulty? SelectedDifficulty => cbxDifficulty.SelectedItem as Difficulty;

        public NewTeam(IEnumerable<Scenario> scenarios, IEnumerable<Difficulty> difficulties)
        {
            InitializeComponent();

            cbxScenario.DisplayMember = nameof(Scenario.Name);
            cbxScenario.DataSource = scenarios.ToList();
            cbxDifficulty.DisplayMember = nameof(Difficulty.Name);
            cbxDifficulty.DataSource = difficulties.ToList();

            cbxScenario.SelectedIndexChanged += (_, _) => ApplyDefaults();
            cbxDifficulty.SelectedIndexChanged += (_, _) => ApplyDefaults();
            ApplyDefaults();
        }

        // Fills in the scenario defaults; the values remain editable afterwards
        private void ApplyDefaults()
        {
            Scenario? scenario = SelectedScenario;
            tbxScenarioDescription.Text = scenario?.Description ?? "";
            if (scenario is null)
            {
                return;
            }

            nudMembers.Value = Math.Clamp(scenario.DefaultMembers, (int)nudMembers.Minimum, (int)nudMembers.Maximum);
            nudYears.Value = Math.Clamp(scenario.DefaultPreparationYears, (int)nudYears.Minimum, (int)nudYears.Maximum);
            int treasury = SelectedDifficulty?.GetStartingTreasury(scenario) ?? scenario.DefaultTreasury;
            nudTreasury.Value = Math.Clamp(treasury, (int)nudTreasury.Minimum, (int)nudTreasury.Maximum);
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (SelectedScenario is null || SelectedDifficulty is null)
            {
                MessageBox.Show(this, "Select a scenario and a difficulty.", "New team", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
