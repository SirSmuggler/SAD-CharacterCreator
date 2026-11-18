namespace SAD_Character_Creator
{
    internal partial class EditDifficulty : Form
    {
        private readonly Difficulty difficulty;
        private readonly IReadOnlyDictionary<string, Difficulty> allDifficulties;
        private readonly string originalId;

        public EditDifficulty(Difficulty difficulty, IReadOnlyDictionary<string, Difficulty> allDifficulties)
        {
            InitializeComponent();

            this.difficulty = difficulty;
            this.allDifficulties = allDifficulties;
            originalId = difficulty.Id;

            Text = difficulty.Name;
            tbxId.Text = difficulty.Id;
            tbxName.Text = difficulty.Name;
            nudMultiplier.Value = Math.Clamp(difficulty.TreasuryMultiplier, nudMultiplier.Minimum, nudMultiplier.Maximum);
            nudPositive.Value = Math.Clamp(difficulty.JourneyPositiveModifier, nudPositive.Minimum, nudPositive.Maximum);
            nudNeutral.Value = Math.Clamp(difficulty.JourneyNeutralModifier, nudNeutral.Minimum, nudNeutral.Maximum);
            nudNegative.Value = Math.Clamp(difficulty.JourneyNegativeModifier, nudNegative.Minimum, nudNegative.Maximum);
            new ToolTip().SetToolTip(nudPositive, "Percent adjustment to the scenario's number of positive journey events.");
            new ToolTip().SetToolTip(nudNeutral, "Percent adjustment to the scenario's number of neutral journey events.");
            new ToolTip().SetToolTip(nudNegative, "Percent adjustment to the scenario's number of negative journey events.");
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            string id = tbxId.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                ShowInvalid("Id is required.");
                return;
            }

            if (id != originalId && allDifficulties.ContainsKey(id))
            {
                ShowInvalid($"Id '{id}' is already used by another difficulty.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbxName.Text))
            {
                ShowInvalid("Name is required.");
                return;
            }

            difficulty.Id = id;
            difficulty.Name = tbxName.Text.Trim();
            difficulty.TreasuryMultiplier = nudMultiplier.Value;
            difficulty.JourneyPositiveModifier = (int)nudPositive.Value;
            difficulty.JourneyNeutralModifier = (int)nudNeutral.Value;
            difficulty.JourneyNegativeModifier = (int)nudNegative.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowInvalid(string message)
        {
            MessageBox.Show(this, message, "Invalid difficulty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
