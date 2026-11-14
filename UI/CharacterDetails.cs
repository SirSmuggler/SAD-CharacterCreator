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
            tbxName.Text = character.Name;
            tbxDescription.Text = character.Description;
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbxName.Text))
            {
                MessageBox.Show(this, "Name is required.", "Invalid character", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            character.Name = tbxName.Text.Trim();
            character.Description = tbxDescription.Text;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
