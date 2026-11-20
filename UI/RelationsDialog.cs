namespace SAD_Character_Creator
{
    // Lets the user set relations between team members. Changes are applied to the members when OK is pressed.
    internal class RelationsDialog : Form
    {
        private readonly List<Character> members;
        private readonly Dictionary<Guid, List<CharacterRelation>> work;

        private readonly ComboBox cbxFrom = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
        private readonly ComboBox cbxType = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
        private readonly ComboBox cbxTo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
        private readonly NumericUpDown nudOpinion = new() { Minimum = RelationTypes.MinOpinion, Maximum = RelationTypes.MaxOpinion, Width = 55 };
        private readonly NumericUpDown nudCounterOpinion = new() { Minimum = RelationTypes.MinOpinion, Maximum = RelationTypes.MaxOpinion, Width = 55 };
        private readonly Label lblCounter = new() { AutoSize = true, Margin = new Padding(3, 6, 3, 0) };
        private readonly DataGridView dgvRelations = new()
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Dock = DockStyle.Fill
        };

        public RelationsDialog(List<Character> members)
        {
            this.members = members;
            work = members.ToDictionary(m => m.Id, m => m.Relations
                .Select(r => new CharacterRelation { CharacterId = r.CharacterId, Relationship = r.Relationship, Opinion = r.Opinion })
                .ToList());

            Text = "Team relations";
            ClientSize = new Size(1100, 460);
            MinimumSize = new Size(1000, 360);
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;

            cbxFrom.DisplayMember = nameof(Character.FullName);
            cbxFrom.DataSource = members.ToList();
            cbxTo.DisplayMember = nameof(Character.FullName);
            cbxTo.DataSource = members.ToList();
            cbxType.DisplayMember = nameof(RelationType.Name);
            cbxType.DataSource = RelationTypes.All.ToList();
            cbxType.SelectedIndexChanged += (_, _) => UpdateDefaults();
            UpdateDefaults();

            Button btnAdd = new() { Text = "Add", Size = new Size(75, 25) };
            btnAdd.Click += (_, _) => AddRelation();

            FlowLayoutPanel addRow = new() { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6), WrapContents = false };
            addRow.Controls.AddRange([cbxFrom, Caption("is"), cbxType, Caption("of"), cbxTo, Caption("Opinion"), nudOpinion, lblCounter, nudCounterOpinion, btnAdd]);

            dgvRelations.Columns.Add(new DataGridViewTextBoxColumn { Name = "From", HeaderText = "Character", ReadOnly = true });
            dgvRelations.Columns.Add(new DataGridViewTextBoxColumn { Name = "Relation", HeaderText = "Is", ReadOnly = true });
            dgvRelations.Columns.Add(new DataGridViewTextBoxColumn { Name = "To", HeaderText = "Of", ReadOnly = true });
            dgvRelations.Columns.Add(new DataGridViewTextBoxColumn { Name = "Opinion", HeaderText = "Opinion", ValueType = typeof(int) });
            dgvRelations.CellValidating += dgvRelations_CellValidating;
            dgvRelations.CellValueChanged += dgvRelations_CellValueChanged;

            Button btnRemove = new() { Text = "Remove", Size = new Size(90, 27) };
            btnRemove.Click += (_, _) => RemoveSelected();
            Button btnOk = new() { Text = "OK", Size = new Size(75, 27) };
            btnOk.Click += (_, _) => { Apply(); DialogResult = DialogResult.OK; Close(); };
            Button btnCancel = new() { Text = "Cancel", Size = new Size(75, 27), DialogResult = DialogResult.Cancel };

            FlowLayoutPanel buttons = new() { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(6), FlowDirection = FlowDirection.RightToLeft };
            buttons.Controls.AddRange([btnCancel, btnOk, btnRemove]);

            Controls.Add(dgvRelations);
            Controls.Add(addRow);
            Controls.Add(buttons);
            AcceptButton = btnOk;
            CancelButton = btnCancel;

            RefreshRelations();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Items are only populated from DataSource once the control has a BindingContext
            if (cbxTo.Items.Count > 1)
            {
                cbxTo.SelectedIndex = 1;
            }
            UpdateDefaults();
        }

        private static Label Caption(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(3, 6, 3, 0) };

        private void UpdateDefaults()
        {
            if (cbxType.SelectedItem is not RelationType type)
            {
                return;
            }

            nudOpinion.Value = type.DefaultOpinion;
            RelationType? counterpart = type.Counterpart is null ? null : RelationTypes.Find(type.Counterpart);
            nudCounterOpinion.Enabled = counterpart is not null;
            nudCounterOpinion.Value = counterpart?.DefaultOpinion ?? 0;
            lblCounter.Text = counterpart is null ? "(one-sided)" : $"{counterpart.Name} opinion";
        }

        private void AddRelation()
        {
            if (cbxFrom.SelectedItem is not Character from || cbxTo.SelectedItem is not Character to || cbxType.SelectedItem is not RelationType type)
            {
                return;
            }
            if (from == to)
            {
                MessageBox.Show(this, "A character cannot have a relation to themselves.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (work[from.Id].Any(r => r.CharacterId == to.Id && r.Relationship == type.Name))
            {
                MessageBox.Show(this, $"{from.FullName} is already {type.Name} of {to.FullName}.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            work[from.Id].Add(new CharacterRelation { CharacterId = to.Id, Relationship = type.Name, Opinion = (int)nudOpinion.Value });
            if (type.Counterpart is not null && !work[to.Id].Any(r => r.CharacterId == from.Id && r.Relationship == type.Counterpart))
            {
                work[to.Id].Add(new CharacterRelation { CharacterId = from.Id, Relationship = type.Counterpart, Opinion = (int)nudCounterOpinion.Value });
            }
            RefreshRelations();
        }

        private void RemoveSelected()
        {
            if (dgvRelations.CurrentRow?.Tag is not (Guid fromId, CharacterRelation relation))
            {
                return;
            }

            work[fromId].Remove(relation);
            string? counterpart = RelationTypes.Find(relation.Relationship)?.Counterpart;
            if (counterpart is not null && work.TryGetValue(relation.CharacterId, out List<CharacterRelation>? other))
            {
                other.RemoveAll(r => r.CharacterId == fromId && r.Relationship == counterpart);
            }
            RefreshRelations();
        }

        private void RefreshRelations()
        {
            dgvRelations.Rows.Clear();
            foreach (Character member in members)
            {
                foreach (CharacterRelation relation in work[member.Id].OrderBy(r => r.Relationship))
                {
                    string target = members.FirstOrDefault(m => m.Id == relation.CharacterId)?.FullName ?? "(unknown)";
                    int row = dgvRelations.Rows.Add(member.FullName, relation.Relationship, target, relation.Opinion);
                    dgvRelations.Rows[row].Tag = (member.Id, relation);
                }
            }
        }

        private void dgvRelations_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgvRelations.Columns[e.ColumnIndex].Name == "Opinion"
                && (!int.TryParse(e.FormattedValue?.ToString(), out int value) || value < RelationTypes.MinOpinion || value > RelationTypes.MaxOpinion))
            {
                MessageBox.Show(this, $"Opinion must be a number between {RelationTypes.MinOpinion} and {RelationTypes.MaxOpinion}.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void dgvRelations_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvRelations.Columns[e.ColumnIndex].Name == "Opinion"
                && dgvRelations.Rows[e.RowIndex].Tag is (Guid, CharacterRelation relation)
                && dgvRelations.Rows[e.RowIndex].Cells[e.ColumnIndex].Value is int value)
            {
                relation.Opinion = value;
            }
        }

        private void Apply()
        {
            foreach (Character member in members)
            {
                member.Relations = work[member.Id];
            }
        }
    }
}
