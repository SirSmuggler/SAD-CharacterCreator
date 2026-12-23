namespace SAD_Character_Creator
{
    // Lets the user hand out clothing from the team's common equipment before export
    internal class ClothingDialog : Form
    {
        public static readonly string[] Categories = ["Hat", "Shirt", "Pants", "Jacket", "Shoes"];

        private const string None = "(none)";

        private readonly Team team;
        private readonly Dictionary<(Guid CharacterId, string Category), ComboBox> selectors = [];

        public Dictionary<Guid, List<string>> Assignments { get; } = [];

        public ClothingDialog(Team team, IReadOnlyDictionary<string, Equipment> equipment)
        {
            this.team = team;

            Text = "Hand out clothing";
            ClientSize = new Size(1000, 400);
            MinimumSize = new Size(700, 250);
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;

            TableLayoutPanel grid = new()
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(6),
                ColumnCount = Categories.Length + 1,
                RowCount = team.Characters.Count + 1
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            foreach (string _ in Categories)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / Categories.Length));
            }

            grid.Controls.Add(Caption("Character"), 0, 0);
            for (int c = 0; c < Categories.Length; c++)
            {
                grid.Controls.Add(Caption(Categories[c]), c + 1, 0);
            }

            // Preselect what the team has available, handing out each item no more times than its quantity
            Dictionary<string, int> remaining = team.Equipment
                .GroupBy(s => s.EquipmentId)
                .ToDictionary(g => g.Key, g => g.Sum(s => s.Quantity));

            for (int r = 0; r < team.Characters.Count; r++)
            {
                Character character = team.Characters[r];
                grid.Controls.Add(Caption(character.FullName), 0, r + 1);
                for (int c = 0; c < Categories.Length; c++)
                {
                    string category = Categories[c];
                    List<ClothingOption> options = [new ClothingOption(None, None)];
                    options.AddRange(team.Equipment
                        .Where(s => s.Quantity > 0 && CategoryOf(s.EquipmentId) == category)
                        .Select(s => new ClothingOption(s.EquipmentId,
                            equipment.TryGetValue(s.EquipmentId, out Equipment? item) ? item.Name : s.EquipmentId))
                        .OrderBy(o => o.Name));

                    ComboBox selector = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, DisplayMember = nameof(ClothingOption.Name) };
                    selector.Items.AddRange([.. options]);
                    int selected = options.FindIndex(1, o => remaining.GetValueOrDefault(o.Id) > 0);
                    if (selected > 0)
                    {
                        remaining[options[selected].Id]--;
                    }
                    selector.SelectedIndex = Math.Max(selected, 0);
                    selector.Enabled = options.Count > 1;
                    selectors[(character.Id, category)] = selector;
                    grid.Controls.Add(selector, c + 1, r + 1);
                }
            }

            Button btnOk = new() { Text = "OK", Size = new Size(75, 27) };
            btnOk.Click += (_, _) => Accept();
            Button btnCancel = new() { Text = "Cancel", Size = new Size(75, 27), DialogResult = DialogResult.Cancel };

            FlowLayoutPanel buttons = new() { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(6), FlowDirection = FlowDirection.RightToLeft };
            buttons.Controls.AddRange([btnCancel, btnOk]);

            Controls.Add(grid);
            Controls.Add(buttons);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        public static string? CategoryOf(string equipmentId) =>
            Categories.FirstOrDefault(c => equipmentId.Contains(c, StringComparison.OrdinalIgnoreCase));

        private static Label Caption(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(3, 6, 3, 0) };

        private void Accept()
        {
            Dictionary<Guid, List<string>> result = [];
            Dictionary<string, int> used = [];
            foreach (((Guid characterId, string _), ComboBox selector) in selectors)
            {
                if (selector.SelectedItem is ClothingOption option && option.Id != None)
                {
                    if (!result.TryGetValue(characterId, out List<string>? items))
                    {
                        result[characterId] = items = [];
                    }
                    items.Add(option.Id);
                    used[option.Id] = used.GetValueOrDefault(option.Id) + 1;
                }
            }

            foreach ((string id, int count) in used)
            {
                int available = team.Equipment.Where(s => s.EquipmentId == id).Sum(s => s.Quantity);
                if (count > available)
                {
                    MessageBox.Show(this, $"Only {available} of {id} available, but {count} were handed out.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            Assignments.Clear();
            foreach ((Guid id, List<string> items) in result)
            {
                Assignments[id] = items;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private sealed record ClothingOption(string Id, string Name);
    }
}
