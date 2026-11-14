namespace SAD_Character_Creator
{
    public partial class CharacterCreator : Form
    {
        private readonly DataStore dataStore;
        private readonly Character character;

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
    }
}
