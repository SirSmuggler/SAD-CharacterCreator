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

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowInvalid(string message)
        {
            MessageBox.Show(this, message, "Invalid difficulty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
