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
        // Black market: limited stock, marked up prices and only items bought here can be returned
        private readonly bool blackMarket;
        private readonly int markupPercent;
        private readonly Dictionary<string, int> boughtHere = [];

        public EquipmentShop(Team team, IReadOnlyDictionary<string, Equipment> equipment, string hint = "")
            : this(team, equipment, equipment.Values, hint, false, 0)
        {
        }

        public static EquipmentShop CreateBlackMarket(Team team, IReadOnlyDictionary<string, Equipment> equipment, IEnumerable<Equipment> stock, string name, int markupPercent)
        {
            EquipmentShop shop = new(team, equipment, stock, $"Prices are {markupPercent}% above normal. The dealer does not buy anything.", true, markupPercent);
            shop.Text = name;
            return shop;
        }

        private EquipmentShop(Team team, IReadOnlyDictionary<string, Equipment> equipment, IEnumerable<Equipment> stock, string hint, bool blackMarket, int markupPercent)
        {
            this.team = team;
            this.equipment = equipment;
            this.blackMarket = blackMarket;
            this.markupPercent = markupPercent;
            owned = team.Equipment
                .Select(s => new EquipmentStack { EquipmentId = s.EquipmentId, Quantity = s.Quantity })
                .ToList();
            treasury = team.TeamTreasury;
            InitializeComponent();

            lblHint.Text = hint;
            new ToolTip().SetToolTip(lblHint, hint);

            lbxOwned.Format += FormatStack;
            foreach (Equipment item in stock.OrderBy(e => e.Category).ThenBy(e => e.Id, StringComparer.OrdinalIgnoreCase))
            {
                lvwShop.Items.Add(new ListViewItem([item.Category.ToString(), item.Name, Price(item).ToString("N0")]) { Tag = item });
            }
            if (lvwShop.Items.Count > 0)
            {
                lvwShop.Items[0].Selected = true;
            }
            lvwShop.SelectedIndexChanged += (_, _) => ShowDetails(SelectedShopItem);
            lvwShop.DoubleClick += (_, _) => Buy(1);
            lbxOwned.SelectedIndexChanged += (_, _) => ShowDetails(GetEquipment(lbxOwned.SelectedItem as EquipmentStack));
            lbxOwned.DoubleClick += (_, _) => Return(1);

            RefreshShop(null);
            ShowDetails(SelectedShopItem);
        }

        private Equipment? SelectedShopItem => lvwShop.SelectedItems.Count > 0 ? lvwShop.SelectedItems[0].Tag as Equipment : null;

        private int Price(Equipment item) =>
            blackMarket ? (int)Math.Round(item.Cost * (100 + markupPercent) / 100m, MidpointRounding.AwayFromZero) : item.Cost;

        private Equipment? GetEquipment(EquipmentStack? stack)
        {
            return stack is not null && equipment.TryGetValue(stack.EquipmentId, out Equipment? item) ? item : null;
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
            lbxOwned.DataSource = owned
                .OrderBy(s => GetEquipment(s) is Equipment e ? (int)e.Category : int.MaxValue)
                .ThenBy(s => s.EquipmentId, StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (select is not null && owned.Contains(select))
            {
                lbxOwned.SelectedItem = select;
            }
            lblTreasuryValue.Text = treasury.ToString("N0");
            btnBuy.Enabled = SelectedShopItem is not null;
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
            text.AppendLine($"Cost: {Price(equipment):N0}");
            tbxDetails.Text = text.ToString();
            btnBuy.Enabled = SelectedShopItem is not null;
        }

        private void Buy(int quantity)
        {
            if (SelectedShopItem is not Equipment item)
            {
                return;
            }

            int price = Price(item);
            long total = (long)price * quantity;
            if (total > treasury)
            {
                int affordable = price == 0 ? quantity : treasury / price;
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
            boughtHere[item.Id] = boughtHere.GetValueOrDefault(item.Id) + quantity;
            RefreshShop(stack);
        }

        private void Return(int requested)
        {
            if (lbxOwned.SelectedItem is not EquipmentStack stack)
            {
                return;
            }

            int quantity = Math.Min(requested, stack.Quantity);
            Equipment? item = GetEquipment(stack);
            if (blackMarket)
            {
                quantity = Math.Min(quantity, boughtHere.GetValueOrDefault(stack.EquipmentId));
                if (quantity == 0)
                {
                    MessageBox.Show(this, "The dealer only takes back items bought here.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            boughtHere[stack.EquipmentId] = Math.Max(0, boughtHere.GetValueOrDefault(stack.EquipmentId) - quantity);
            stack.Quantity -= quantity;
            treasury += (item is null ? 0 : Price(item)) * quantity;
            if (stack.Quantity == 0)
            {
                owned.Remove(stack);
            }
            RefreshShop(stack);
        }

        private void btnBuy_Click(object? sender, EventArgs e)
        {
            Buy((int)nudQuantity.Value);
        }

        private void btnReturn_Click(object? sender, EventArgs e)
        {
            Return((int)nudQuantity.Value);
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
