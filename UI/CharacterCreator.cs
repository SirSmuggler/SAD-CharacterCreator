namespace SAD_Character_Creator
{
    public partial class CharacterCreator : Form
    {
        private readonly DataStore dataStore;
        private readonly Character character;
        private readonly Team team = new();

        internal CharacterCreator(DataStore dataStore, Character character)
        {
            this.dataStore = dataStore;
            this.character = character;
            InitializeComponent();
        }

        private void btnEditCharacter_Click(object? sender, EventArgs e)
        {
            using EditCharacter form = new(character, dataStore.Attributes, dataStore.Activities, dataStore.Traits);
            form.ShowDialog(this);
        }

        private void btnSaveCharacter_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new()
            {
                Filter = "Character files (*.json)|*.json|All files (*.*)|*.*",
                FileName = character.FullName + ".json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                dataStore.SaveCharacter(dialog.FileName, character);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to save character", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadCharacter_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new() { Filter = "Character files (*.json)|*.json|All files (*.*)|*.*" };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            Character loaded;
            try
            {
                loaded = dataStore.LoadCharacter(dialog.FileName);
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to load character", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // The character instance is shared with the main form, so copy the loaded values into it
            character.FirstName = loaded.FirstName;
            character.LastName = loaded.LastName;
            character.Description = loaded.Description;
            character.Cash = loaded.Cash;
            character.CompletedActivityIds = loaded.CompletedActivityIds;
            character.AttributeValues = loaded.AttributeValues;
            character.Traits = loaded.Traits;
        }

        private void btnTeam_Click(object? sender, EventArgs e)
        {
            using TeamForm form = new(dataStore, team);
            form.ShowDialog(this);
        }
    }
}
