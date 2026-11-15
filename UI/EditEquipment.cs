namespace SAD_Character_Creator
{
    internal partial class EditEquipment : Form
    {
        private readonly Equipment equipment;
        private readonly IReadOnlyDictionary<string, Equipment> allEquipment;
        private readonly string originalId;

        public EditEquipment(Equipment equipment, IReadOnlyDictionary<string, Equipment> allEquipment)
        {
            InitializeComponent();

            this.equipment = equipment;
            this.allEquipment = allEquipment;
            originalId = equipment.Id;

            Text = equipment.Name;
            tbxId.Text = equipment.Id;
            tbxName.Text = equipment.Name;
            tbxDescription.Text = equipment.Description;
            nudCost.Value = Math.Clamp(equipment.Cost, (int)nudCost.Minimum, (int)nudCost.Maximum);
            cbxCategory.DataSource = Enum.GetValues<EquipmentCategory>();
            cbxCategory.SelectedItem = equipment.Category;
            nudMultiplier.Value = Math.Clamp(equipment.Multiplier, (int)nudMultiplier.Minimum, (int)nudMultiplier.Maximum);
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            string id = tbxId.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                ShowInvalid("Id is required.");
                return;
            }

            if (id != originalId && allEquipment.ContainsKey(id))
            {
                ShowInvalid($"Id '{id}' is already used by another equipment.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbxName.Text))
            {
                ShowInvalid("Name is required.");
                return;
            }

            equipment.Id = id;
            equipment.Name = tbxName.Text.Trim();
            equipment.Description = tbxDescription.Text;
            equipment.Cost = (int)nudCost.Value;
            equipment.Category = cbxCategory.SelectedItem is EquipmentCategory category ? category : EquipmentCategory.Misc;
            equipment.Multiplier = (int)nudMultiplier.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowInvalid(string message)
        {
            MessageBox.Show(this, message, "Invalid equipment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
