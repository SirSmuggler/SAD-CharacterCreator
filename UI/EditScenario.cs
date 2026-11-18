namespace SAD_Character_Creator
{
    internal partial class EditScenario : Form
    {
        private readonly Scenario scenario;
        private readonly IReadOnlyDictionary<string, Scenario> allScenarios;
        private readonly string originalId;

        public EditScenario(Scenario scenario, IReadOnlyDictionary<string, Scenario> allScenarios)
        {
            InitializeComponent();

            this.scenario = scenario;
            this.allScenarios = allScenarios;
            originalId = scenario.Id;

            Text = scenario.Name;
            tbxId.Text = scenario.Id;
            tbxName.Text = scenario.Name;
            tbxDescription.Text = scenario.Description;
            nudMembers.Value = Math.Clamp(scenario.DefaultMembers, (int)nudMembers.Minimum, (int)nudMembers.Maximum);
            nudYears.Value = Math.Clamp(scenario.DefaultPreparationYears, (int)nudYears.Minimum, (int)nudYears.Maximum);
            nudTreasury.Value = Math.Clamp(scenario.DefaultTreasury, (int)nudTreasury.Minimum, (int)nudTreasury.Maximum);
            tbxShopHint.Text = scenario.ShopHint;
            tbxLootIdPrefix.Text = scenario.LootIdPrefix;
            nudJourneyPositive.Value = Math.Clamp(scenario.JourneyPositiveEvents, (int)nudJourneyPositive.Minimum, (int)nudJourneyPositive.Maximum);
            nudJourneyNeutral.Value = Math.Clamp(scenario.JourneyNeutralEvents, (int)nudJourneyNeutral.Minimum, (int)nudJourneyNeutral.Maximum);
            nudJourneyNegative.Value = Math.Clamp(scenario.JourneyNegativeEvents, (int)nudJourneyNegative.Minimum, (int)nudJourneyNegative.Maximum);
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            string id = tbxId.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                ShowInvalid("Id is required.");
                return;
            }

            if (id != originalId && allScenarios.ContainsKey(id))
            {
                ShowInvalid($"Id '{id}' is already used by another scenario.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbxName.Text))
            {
                ShowInvalid("Name is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbxLootIdPrefix.Text))
            {
                ShowInvalid("Loot id prefix is required.");
                return;
            }

            scenario.Id = id;
            scenario.Name = tbxName.Text.Trim();
            scenario.Description = tbxDescription.Text;
            scenario.DefaultMembers = (int)nudMembers.Value;
            scenario.DefaultPreparationYears = (int)nudYears.Value;
            scenario.DefaultTreasury = (int)nudTreasury.Value;
            scenario.ShopHint = tbxShopHint.Text;
            scenario.LootIdPrefix = tbxLootIdPrefix.Text.Trim();
            scenario.JourneyPositiveEvents = (int)nudJourneyPositive.Value;
            scenario.JourneyNeutralEvents = (int)nudJourneyNeutral.Value;
            scenario.JourneyNegativeEvents = (int)nudJourneyNegative.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowInvalid(string message)
        {
            MessageBox.Show(this, message, "Invalid scenario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
