using System.Text;

namespace SAD_Character_Creator
{
    internal partial class EquipmentShop : Form
    {
        private readonly Team team;
        private readonly IReadOnlyDictionary<string, Equipment> equipment;
        // Purchases are made on copies so Cancel leaves the team untouched
        private readonly List<EquipmentStack> owned;
        private int treasury;

        public EquipmentShop(Team team, IReadOnlyDictionary<string, Equipment> equipment)
        {
            this.team = team;
            this.equipment = equipment;
            owned = team.Equipment
                .Select(s => new EquipmentStack { EquipmentId = s.EquipmentId, Quantity = s.Quantity })
                .ToList();
            treasury = team.TeamTreasury;
            InitializeComponent();

            lbxShop.Format += FormatEquipment;
            lbxOwned.Format += FormatStack;
            lbxShop.DataSource = equipment.Values.OrderBy(e => e.Name).ToList();
            lbxShop.SelectedIndexChanged += (_, _) => ShowDetails(lbxShop.SelectedItem as Equipment);
            lbxShop.DoubleClick += (_, _) => Buy();
            lbxOwned.SelectedIndexChanged += (_, _) => ShowDetails(GetEquipment(lbxOwned.SelectedItem as EquipmentStack));
            lbxOwned.DoubleClick += (_, _) => Return();

            RefreshShop(null);
            ShowDetails(lbxShop.SelectedItem as Equipment);
        }

        private Equipment? GetEquipment(EquipmentStack? stack)
        {
            return stack is not null && equipment.TryGetValue(stack.EquipmentId, out Equipment? item) ? item : null;
        }

        private static void FormatEquipment(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Equipment equipment)
            {
                e.Value = $"{equipment.Name} ({equipment.Cost:N0})";
            }
        }

        private void FormatStack(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is EquipmentStack stack)
            {
                string name = GetEquipment(stack)?.Name ?? $"Unknown ({stack.EquipmentId})";
                e.Value = $"{stack.Quantity} x {name}";
            }
        }

        private void RefreshShop(EquipmentStack? select)
        {
            lbxOwned.DataSource = owned.OrderBy(s => GetEquipment(s)?.Name ?? s.EquipmentId).ToList();
            if (select is not null && owned.Contains(select))
            {
                lbxOwned.SelectedItem = select;
            }
            lblTreasuryValue.Text = treasury.ToString("N0");
            btnBuy.Enabled = lbxShop.SelectedItem is Equipment;
            btnReturn.Enabled = owned.Count > 0;
        }

        private void ShowDetails(Equipment? equipment)
        {
            if (equipment is null)
            {
                tbxDetails.Text = "";
                return;
            }

            StringBuilder text = new();
            text.AppendLine(equipment.Name);
            text.AppendLine();
            text.AppendLine(equipment.Description);
            text.AppendLine();
            text.AppendLine($"Cost: {equipment.Cost:N0}");
            tbxDetails.Text = text.ToString();
            btnBuy.Enabled = lbxShop.SelectedItem is Equipment;
        }

        private void Buy()
        {
            if (lbxShop.SelectedItem is not Equipment item)
            {
                return;
            }

            int quantity = (int)nudQuantity.Value;
            long total = (long)item.Cost * quantity;
            if (total > treasury)
            {
                int affordable = item.Cost == 0 ? quantity : treasury / item.Cost;
                MessageBox.Show(this, $"The team cannot afford {quantity} x {item.Name} ({total:N0}). It can afford {affordable}.",
                    "Equipment shop", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            EquipmentStack? stack = owned.FirstOrDefault(s => s.EquipmentId == item.Id);
            if (stack is null)
            {
                stack = new EquipmentStack { EquipmentId = item.Id };
                owned.Add(stack);
            }
            stack.Quantity += quantity;
            treasury -= (int)total;
            RefreshShop(stack);
        }

        private void Return()
        {
            if (lbxOwned.SelectedItem is not EquipmentStack stack)
            {
                return;
            }

            int quantity = Math.Min((int)nudQuantity.Value, stack.Quantity);
            stack.Quantity -= quantity;
            treasury += (GetEquipment(stack)?.Cost ?? 0) * quantity;
            if (stack.Quantity == 0)
            {
                owned.Remove(stack);
            }
            RefreshShop(stack);
        }

        private void btnBuy_Click(object? sender, EventArgs e)
        {
            Buy();
        }

        private void btnReturn_Click(object? sender, EventArgs e)
        {
            Return();
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            team.Equipment = owned;
            team.TeamTreasury = treasury;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
