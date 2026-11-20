using System.Text.Json;

namespace SAD_Character_Creator
{
    // Editor for a single event. Changes are made on a copy and only written back on OK
    internal class EditEvent : Form
    {
        private sealed record Choice(string Key, string Text);

        private const string None = "";

        private readonly GameEvent target;
        private readonly GameEvent work;
        private readonly DataStore dataStore;
        private readonly List<Choice> attributeChoices;
        private readonly List<Choice> effectAttributeChoices;
        private readonly List<Choice> traitChoices;
        private readonly List<Choice> equipmentChoices;
        private readonly List<Choice> foodChoices;
        private readonly List<Choice> relaxationChoices;

        private readonly TextBox tbxName = new() { Dock = DockStyle.Fill };
        private readonly TextBox tbxDescription = new() { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, Height = 70 };
        private readonly ComboBox cbxClassification = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
        private readonly CheckBox chkRepeatable = new() { Text = "Repeatable", AutoSize = true };
        private readonly CheckBox chkEndOfYear = new() { Text = "End of year", AutoSize = true };
        private readonly CheckBox chkJourney = new() { Text = "Journey", AutoSize = true };
        private readonly CheckedListBox clbScenarios = new() { Dock = DockStyle.Fill, CheckOnClick = true, IntegralHeight = false, Height = 70 };
        private readonly CheckedListBox clbDifficulties = new() { Dock = DockStyle.Fill, CheckOnClick = true, IntegralHeight = false, Height = 70 };
        private readonly ComboBox cbxTargetType = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
        private readonly NumericUpDown nudTargetCount = new() { Minimum = 1, Maximum = 20, Width = 50 };
        private readonly ComboBox cbxTargetAttribute = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
        private readonly ComboBox cbxTargetTrait = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
        private readonly DataGridView dgvConditions = CreateGrid();
        private readonly ListBox lbxOptions = new() { Dock = DockStyle.Fill, IntegralHeight = false };
        private readonly TextBox tbxOptionLabel = new() { Width = 200 };
        private readonly NumericUpDown nudOptionCost = new() { Maximum = 10_000_000, Width = 100, ThousandsSeparator = true };
        private readonly DataGridView dgvEffects = CreateGrid();
        private EventOption? currentOption;

        public EditEvent(GameEvent gameEvent, DataStore dataStore)
        {
            target = gameEvent;
            this.dataStore = dataStore;
            work = Clone(gameEvent);

            attributeChoices = [new(None, "(none / user selects)"), .. dataStore.Attributes.Values.OrderBy(a => a.Name).Select(a => new Choice(a.Id.ToString(), a.Name))];
            effectAttributeChoices = [attributeChoices[0], new(EventEffect.RandomAttribute.ToString(), "(random)"), .. attributeChoices.Skip(1)];
            traitChoices = [new(None, "(none)"), .. dataStore.Traits.Values.OrderBy(t => t.Name).Select(t => new Choice(t.Id.ToString(), t.Name))];
            equipmentChoices = [new(None, "(none)"), .. dataStore.Equipment.Values.OrderBy(e => e.Name).Select(e => new Choice(e.Id, e.Name))];
            foodChoices = [new(None, "(none)"), new(EventEffect.UserSelectsFood, "(user selects)"), new(EventEffect.RandomFood, "(random)"),
                .. dataStore.Foods.Values.OrderBy(f => f.Name).Select(f => new Choice(f.Id, f.Name))];
            relaxationChoices = [new(None, "(none)"), new(EventEffect.UserSelectsRelaxation, "(user selects)"), new(EventEffect.RandomRelaxation, "(random)"),
                .. dataStore.RelaxationActivities.Values.OrderBy(r => r.Name).Select(r => new Choice(r.Id, r.Name))];

            Text = $"Edit event {work.Id}";
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            ClientSize = new Size(900, 720);
            MinimumSize = new Size(760, 600);
            WindowState = FormWindowState.Maximized;

            BuildLayout();
            // Data bound combo boxes reset their selection when the binding context is created, so values are set on Load
            Load += (_, _) => LoadValues();
        }

        private static GameEvent Clone(GameEvent gameEvent) =>
            JsonSerializer.Deserialize<GameEvent>(JsonSerializer.Serialize(gameEvent))!;

        private static DataGridView CreateGrid() => new()
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = true,
            AllowUserToDeleteRows = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersWidth = 24,
            EditMode = DataGridViewEditMode.EditOnEnter
        };

        private static DataGridViewComboBoxColumn ComboColumn(string name, string header, IEnumerable<Choice> choices) => new()
        {
            Name = name,
            HeaderText = header,
            DataSource = choices.ToList(),
            DisplayMember = nameof(Choice.Text),
            ValueMember = nameof(Choice.Key),
            DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton,
            FlatStyle = FlatStyle.Flat
        };

        private static List<Choice> EnumChoices<T>() where T : struct, Enum =>
            Enum.GetNames<T>().Select(n => new Choice(n, n)).ToList();

        private static DataGridViewTextBoxColumn IntColumn(string name, string header) => new()
        {
            Name = name,
            HeaderText = header,
            ValueType = typeof(int)
        };

        private void BuildLayout()
        {
            TableLayoutPanel main = new() { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(8), AutoScroll = true };
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            void AddRow(string label, Control control, SizeType sizeType = SizeType.AutoSize, float height = 0)
            {
                main.RowStyles.Add(new RowStyle(sizeType, height));
                main.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Top, Margin = new Padding(3, 6, 3, 3) });
                main.Controls.Add(control);
            }

            FlowLayoutPanel Flow(params Control[] controls)
            {
                FlowLayoutPanel flow = new() { AutoSize = true, Dock = DockStyle.Fill, WrapContents = true };
                flow.Controls.AddRange(controls);
                return flow;
            }

            Label Caption(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(8, 6, 0, 0) };

            cbxClassification.DataSource = Enum.GetValues<EventClassification>();
            cbxTargetType.DataSource = Enum.GetValues<EventTargetType>();
            foreach (ComboBox combo in new[] { cbxTargetAttribute })
            {
                combo.DisplayMember = nameof(Choice.Text);
                combo.ValueMember = nameof(Choice.Key);
                combo.DataSource = attributeChoices.ToList();
            }
            cbxTargetTrait.DisplayMember = nameof(Choice.Text);
            cbxTargetTrait.ValueMember = nameof(Choice.Key);
            cbxTargetTrait.DataSource = traitChoices.ToList();

            TableLayoutPanel availability = new() { Dock = DockStyle.Fill, ColumnCount = 2, AutoSize = true };
            availability.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            availability.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            availability.Controls.Add(new Label { Text = "Scenarios (none checked = all)", AutoSize = true });
            availability.Controls.Add(new Label { Text = "Difficulties (none checked = all)", AutoSize = true });
            availability.Controls.Add(clbScenarios);
            availability.Controls.Add(clbDifficulties);

            dgvConditions.Columns.Add(ComboColumn("Type", "Condition", EnumChoices<EventConditionType>()));
            dgvConditions.Columns.Add(ComboColumn("Attribute", "Attribute", attributeChoices));
            dgvConditions.Columns.Add(ComboColumn("Trait", "Trait", traitChoices));
            dgvConditions.Columns.Add(IntColumn("Value", "Value"));
            dgvConditions.DataError += (_, e) => e.ThrowException = false;

            dgvEffects.Columns.Add(ComboColumn("Type", "Effect", EnumChoices<EventEffectType>()));
            dgvEffects.Columns.Add(IntColumn("Value", "Value"));
            dgvEffects.Columns.Add(ComboColumn("Attribute", "Attribute", effectAttributeChoices));
            dgvEffects.Columns.Add(ComboColumn("Inclination", "Inclination", [new(None, "(none)"), .. EnumChoices<Inclination>()]));
            dgvEffects.Columns.Add(ComboColumn("Trait", "Trait", traitChoices));
            dgvEffects.Columns.Add(ComboColumn("Equipment", "Equipment", equipmentChoices));
            dgvEffects.Columns.Add(ComboColumn("Food", "Food", foodChoices));
            dgvEffects.Columns.Add(ComboColumn("Relaxation", "Relaxation", relaxationChoices));
            dgvEffects.Columns.Add(IntColumn("Markup", "Markup %"));
            dgvEffects.Columns.Add(IntColumn("Items", "Items/category"));
            dgvEffects.DataError += (_, e) => e.ThrowException = false;

            Button btnAddOption = new() { Text = "Add option", AutoSize = true };
            Button btnRemoveOption = new() { Text = "Remove option", AutoSize = true };
            btnAddOption.Click += (_, _) =>
            {
                StoreOption();
                EventOption option = new() { Label = "New option" };
                work.Options.Add(option);
                RefreshOptions(option);
            };
            btnRemoveOption.Click += (_, _) =>
            {
                if (currentOption is not null)
                {
                    work.Options.Remove(currentOption);
                    currentOption = null;
                    RefreshOptions(null);
                }
            };
            lbxOptions.SelectedIndexChanged += (_, _) =>
            {
                if (lbxOptions.SelectedItem is EventOption option && option != currentOption)
                {
                    StoreOption();
                    ShowOption(option);
                }
            };

            TableLayoutPanel options = new() { Dock = DockStyle.Fill, ColumnCount = 2 };
            options.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
            options.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            options.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            options.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            options.Controls.Add(Flow(btnAddOption, btnRemoveOption), 0, 0);
            options.Controls.Add(Flow(Caption("Label"), tbxOptionLabel, Caption("Cost"), nudOptionCost), 1, 0);
            options.Controls.Add(lbxOptions, 0, 1);
            options.Controls.Add(dgvEffects, 1, 1);

            AddRow("Name", tbxName);
            AddRow("Description", tbxDescription);
            AddRow("", new Label { Text = $"{EventEngine.CharacterPlaceholder} is replaced with the targeted member's name.", AutoSize = true, ForeColor = SystemColors.GrayText });
            AddRow("Classification", Flow(cbxClassification, chkRepeatable, chkEndOfYear, chkJourney));
            AddRow("Availability", availability);
            AddRow("Target", Flow(cbxTargetType, Caption("Count"), nudTargetCount, Caption("Attribute"), cbxTargetAttribute, Caption("Trait"), cbxTargetTrait));
            AddRow("Conditions", dgvConditions, SizeType.Absolute, 120);
            AddRow("Options", options, SizeType.Percent, 100);

            Button btnOk = new() { Text = "OK", Width = 90, Height = 30 };
            Button btnCancel = new() { Text = "Cancel", Width = 90, Height = 30, DialogResult = DialogResult.Cancel };
            btnOk.Click += BtnOk_Click;
            FlowLayoutPanel buttons = new() { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Padding = new Padding(8) };
            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnOk);
            CancelButton = btnCancel;

            Controls.Add(main);
            Controls.Add(buttons);
        }

        private void LoadValues()
        {
            tbxName.Text = work.Name;
            tbxDescription.Text = work.Description.ReplaceLineEndings(Environment.NewLine);
            cbxClassification.SelectedItem = work.Classification;
            chkRepeatable.Checked = work.Repeatable;
            chkEndOfYear.Checked = work.EndOfYear;
            chkJourney.Checked = work.Journey;

            foreach (Scenario scenario in dataStore.Scenarios.Values)
            {
                clbScenarios.Items.Add(scenario.Id, work.ScenarioIds.Contains(scenario.Id));
            }
            foreach (Difficulty difficulty in dataStore.Difficulties.Values)
            {
                clbDifficulties.Items.Add(difficulty.Id, work.DifficultyIds.Contains(difficulty.Id));
            }

            cbxTargetType.SelectedItem = work.Target.Type;
            nudTargetCount.Value = Math.Clamp(work.Target.Count, (int)nudTargetCount.Minimum, (int)nudTargetCount.Maximum);
            cbxTargetAttribute.SelectedValue = Key(work.Target.AttributeId);
            cbxTargetTrait.SelectedValue = Key(work.Target.TraitId);

            foreach (EventCondition condition in work.Conditions)
            {
                dgvConditions.Rows.Add(condition.Type.ToString(), Key(condition.AttributeId), Key(condition.TraitId), condition.Value);
            }

            RefreshOptions(work.Options.FirstOrDefault());
        }

        private static string Key(int? id) => id?.ToString() ?? None;

        private static int? ParseId(object? value) => int.TryParse(value as string, out int id) ? id : null;

        private static int ParseInt(object? value) => value switch
        {
            int i => i,
            string s when int.TryParse(s, out int i) => i,
            _ => 0
        };

        private void RefreshOptions(EventOption? select)
        {
            lbxOptions.DataSource = null;
            lbxOptions.DataSource = work.Options.ToList();
            if (select is not null)
            {
                lbxOptions.SelectedItem = select;
                ShowOption(select);
            }
            else
            {
                ShowOption(work.Options.FirstOrDefault());
            }
        }

        private void ShowOption(EventOption? option)
        {
            currentOption = option;
            dgvEffects.Rows.Clear();
            tbxOptionLabel.Enabled = nudOptionCost.Enabled = dgvEffects.Enabled = option is not null;
            tbxOptionLabel.Text = option?.Label ?? "";
            nudOptionCost.Value = Math.Clamp(option?.Cost ?? 0, 0, (int)nudOptionCost.Maximum);
            if (option is null)
                return;

            foreach (EventEffect effect in option.Effects)
            {
                dgvEffects.Rows.Add(effect.Type.ToString(), effect.Value, Key(effect.AttributeId), effect.Inclination?.ToString() ?? None,
                    Key(effect.TraitId), effect.EquipmentId ?? None, effect.FoodId ?? None, effect.RelaxationId ?? None, effect.MarkupPercent, effect.ItemsPerCategory);
            }
        }

        // Writes the effect grid back to the option that is currently shown
        private void StoreOption()
        {
            if (currentOption is null)
                return;

            dgvEffects.EndEdit();
            currentOption.Label = tbxOptionLabel.Text.Trim();
            currentOption.Cost = (int)nudOptionCost.Value;
            currentOption.Effects = dgvEffects.Rows.Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow && Enum.TryParse<EventEffectType>(r.Cells["Type"].Value as string, out _))
                .Select(r => new EventEffect
                {
                    Type = Enum.Parse<EventEffectType>((string)r.Cells["Type"].Value),
                    Value = ParseInt(r.Cells["Value"].Value),
                    AttributeId = ParseId(r.Cells["Attribute"].Value),
                    Inclination = Enum.TryParse(r.Cells["Inclination"].Value as string, out Inclination inclination) ? inclination : null,
                    TraitId = ParseId(r.Cells["Trait"].Value),
                    EquipmentId = r.Cells["Equipment"].Value is string id && id != None ? id : null,
                    FoodId = r.Cells["Food"].Value is string foodId && foodId != None ? foodId : null,
                    RelaxationId = r.Cells["Relaxation"].Value is string relaxationId && relaxationId != None ? relaxationId : null,
                    MarkupPercent = ParseInt(r.Cells["Markup"].Value),
                    ItemsPerCategory = r.Cells["Items"].Value is null ? 2 : ParseInt(r.Cells["Items"].Value)
                })
                .ToList();
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            StoreOption();
            dgvConditions.EndEdit();

            if (string.IsNullOrWhiteSpace(tbxName.Text))
            {
                MessageBox.Show(this, "The event needs a name.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (work.Options.Count == 0)
            {
                MessageBox.Show(this, "The event needs at least one option.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!chkEndOfYear.Checked && !chkJourney.Checked)
            {
                MessageBox.Show(this, "The event must be available at the end of year, during the journey or both.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            target.Name = tbxName.Text.Trim();
            target.Description = tbxDescription.Text.Trim();
            target.Classification = (EventClassification)cbxClassification.SelectedItem!;
            target.Repeatable = chkRepeatable.Checked;
            target.EndOfYear = chkEndOfYear.Checked;
            target.Journey = chkJourney.Checked;
            target.ScenarioIds = clbScenarios.CheckedItems.Cast<string>().ToList();
            target.DifficultyIds = clbDifficulties.CheckedItems.Cast<string>().ToList();
            target.Target = new EventTarget
            {
                Type = (EventTargetType)cbxTargetType.SelectedItem!,
                Count = (int)nudTargetCount.Value,
                AttributeId = ParseId(cbxTargetAttribute.SelectedValue),
                TraitId = ParseId(cbxTargetTrait.SelectedValue)
            };
            target.Conditions = dgvConditions.Rows.Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow && Enum.TryParse<EventConditionType>(r.Cells["Type"].Value as string, out _))
                .Select(r => new EventCondition
                {
                    Type = Enum.Parse<EventConditionType>((string)r.Cells["Type"].Value),
                    AttributeId = ParseId(r.Cells["Attribute"].Value),
                    TraitId = ParseId(r.Cells["Trait"].Value),
                    Value = ParseInt(r.Cells["Value"].Value)
                })
                .ToList();
            target.Options = work.Options;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
