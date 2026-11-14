namespace SAD_Character_Creator
{
    public partial class frmMain : Form
    {
        private readonly Loader loader = new();
        private readonly Character character = new() { Name = "New character" };

        public frmMain()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                loader.LoadAll();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to load data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (int attributeId in loader.Attributes.Keys)
            {
                if (!character.AttributeValues.Any(a => a.AttributeId == attributeId))
                {
                    character.AttributeValues.Add(new AttributeValue { AttributeId = attributeId, Value = 0 });
                }
            }

            }

            private void btnCharacterCreator_Click(object? sender, EventArgs e)
            {
                using CharacterCreator form = new(loader, character);
                form.ShowDialog(this);
            }

            private void btnEditBaseData_Click(object? sender, EventArgs e)
            {
                using EditBaseData form = new(loader);
                form.ShowDialog(this);
            }
    }
}
