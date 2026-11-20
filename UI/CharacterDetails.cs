namespace SAD_Character_Creator
{
    internal partial class CharacterDetails : Form
    {
        private readonly Character character;

        public CharacterDetails(Character character, string title)
        {
            this.character = character;
            InitializeComponent();

            Text = title;
            tbxName.Text = character.FirstName;
            tbxLastName.Text = character.LastName;
            tbxDescription.Text = character.Description;
            nudAge.Minimum = Character.MinStartingAge;
            nudAge.Maximum = Character.MaxStartingAge;
            nudAge.Value = Math.Clamp(character.Age, Character.MinStartingAge, Character.MaxStartingAge);
            cbxGender.DataSource = Enum.GetValues<Gender>();
            cbxGender.SelectedItem = character.Gender;
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbxName.Text) || string.IsNullOrWhiteSpace(tbxLastName.Text))
            {
                MessageBox.Show(this, "First name and last name are required.", "Invalid character", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            character.FirstName = tbxName.Text.Trim();
            character.LastName = tbxLastName.Text.Trim();
            character.Description = tbxDescription.Text;
            character.Age = (int)nudAge.Value;
            character.Gender = cbxGender.SelectedItem is Gender gender ? gender : Gender.Male;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
