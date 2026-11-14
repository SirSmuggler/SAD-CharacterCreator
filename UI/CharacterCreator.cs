namespace SAD_Character_Creator
{
    public partial class CharacterCreator : Form
    {
        private readonly Loader loader;
        private readonly Character character;

        internal CharacterCreator(Loader loader, Character character)
        {
            this.loader = loader;
            this.character = character;
            InitializeComponent();
        }

        private void btnEditCharacter_Click(object? sender, EventArgs e)
        {
            using EditCharacter form = new(character, loader.Attributes, loader.Activities, loader.Traits);
            form.ShowDialog(this);
        }
    }
}
