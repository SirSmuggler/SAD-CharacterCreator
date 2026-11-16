namespace SAD_Character_Creator
{
    internal partial class TeamForm : Form
    {
        private readonly DataStore dataStore;
        private readonly Team team;

        public TeamForm(DataStore dataStore, Team team)
        {
            this.dataStore = dataStore;
            this.team = team;
            InitializeComponent();

            lbxMembers.DisplayMember = nameof(Character.Name);
            lbxMembers.DoubleClick += (_, _) =>
            {
                if (lbxMembers.SelectedItem is Character member)
                {
                    using EditCharacter form = new(member, dataStore.Attributes, dataStore.Activities, dataStore.Traits, readOnly: true);
                    form.ShowDialog(this);
                }
            };
            lbxEquipment.Format += (_, e) =>
            {
                if (e.ListItem is EquipmentStack stack)
                {
                    string name = dataStore.Equipment.TryGetValue(stack.EquipmentId, out Equipment? item) ? item.Name : $"Unknown ({stack.EquipmentId})";
                    e.Value = $"{stack.Quantity} x {name}";
                }
            };
            RefreshTeam();
        }

        private void RefreshTeam()
        {
            lbxMembers.DataSource = team.Characters.ToList();
            lbxEquipment.DataSource = team.Equipment.ToList();
            lblTreasuryValue.Text = team.TeamTreasury.ToString("N0");
            RefreshAttributes();

            bool hasTeam = team.Characters.Count > 0;
            lblYearValue.Text = hasTeam ? $"{team.CurrentYear} of {team.PreparationYears}" : "-";
            btnPlayYear.Enabled = hasTeam && team.CurrentYear < team.PreparationYears;
            btnShop.Enabled = hasTeam;
            btnExportMod.Enabled = hasTeam;
        }

        private void RefreshAttributes()
        {
            lvwAttributes.BeginUpdate();
            lvwAttributes.Items.Clear();
            foreach (Attribute attribute in dataStore.Attributes.Values.OrderBy(a => a.Name))
            {
                var best = team.Characters
                    .Select(c => (Member: c, Value: c.AttributeValues.FirstOrDefault(v => v.AttributeId == attribute.Id)?.Value ?? 0))
                    .OrderByDescending(x => x.Value)
                    .FirstOrDefault();
                string value = best.Member is null ? "-" : best.Value.ToString();
                string member = best.Value > 0 ? best.Member?.Name ?? "" : "";
                lvwAttributes.Items.Add(new ListViewItem([attribute.Name, value, member]) { ToolTipText = attribute.Description });
            }
            lvwAttributes.EndUpdate();
        }

        private void btnNewTeam_Click(object? sender, EventArgs e)
        {
            if (team.Characters.Count > 0
                && MessageBox.Show(this, "Replace the current team?", "New team", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            using NewTeam setup = new(dataStore.Scenarios.Values, dataStore.Difficulties.Values);
            if (setup.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            // Members are created in a separate list so cancelling leaves the current team untouched
            List<Character> members = [];
            for (int i = 1; i <= setup.MemberCount; i++)
            {
                Character member = new() { Name = $"Member {i}" };
                foreach (int attributeId in dataStore.Attributes.Keys)
                {
                    member.AttributeValues.Add(new AttributeValue { AttributeId = attributeId, Value = 0 });
                }

                using CharacterDetails details = new(member, $"Team member {i} of {setup.MemberCount}");
                if (details.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                members.Add(member);
            }

            team.Characters = members;
            team.ScenarioId = setup.SelectedScenario?.Id;
            team.DifficultyId = setup.SelectedDifficulty?.Id;
            team.Equipment = [];
            team.TeamTreasury = setup.StartingTreasury;
            team.PreparationYears = setup.PreparationYears;
            team.CurrentYear = 0;
            RefreshTeam();
        }

        private void btnPlayYear_Click(object? sender, EventArgs e)
        {
            int year = team.CurrentYear + 1;

            // Collect every member's choices before applying any, so cancelling leaves the whole team on the same year
            List<(Character Member, List<Activity> Activities)> choices = [];
            foreach (Character member in team.Characters)
            {
                using TeamYear form = new(member, year, team.PreparationYears, dataStore.Activities, dataStore.Attributes, dataStore.Traits);
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                choices.Add((member, form.SelectedActivities));
            }

            foreach ((Character member, List<Activity> activities) in choices)
            {
                foreach (Activity activity in activities)
                {
                    member.ApplyActivity(activity, dataStore.Traits);
                    team.TeamTreasury += activity.Reward.Cash;
                }
                member.Age++;
            }

            team.CurrentYear = year;
            RefreshTeam();

            if (team.CurrentYear == team.PreparationYears)
            {
                MessageBox.Show(this, "All preparation years have been played. The team can now spend its treasury on equipment.", "Team ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OpenShop();
            }
        }

        private void btnSaveTeam_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new()
            {
                Filter = "Team files (*.json)|*.json|All files (*.*)|*.*",
                FileName = "Team.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                dataStore.SaveTeam(dialog.FileName, team);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to save team", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadTeam_Click(object? sender, EventArgs e)
        {
            if (team.Characters.Count > 0
                && MessageBox.Show(this, "Replace the current team?", "Load team", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            using OpenFileDialog dialog = new() { Filter = "Team files (*.json)|*.json|All files (*.*)|*.*" };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            Team loaded;
            try
            {
                loaded = dataStore.LoadTeam(dialog.FileName);
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to load team", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            team.Characters = loaded.Characters;
            team.ScenarioId = loaded.ScenarioId;
            team.DifficultyId = loaded.DifficultyId;
            team.Equipment = loaded.Equipment;
            team.TeamTreasury = loaded.TeamTreasury;
            team.PreparationYears = loaded.PreparationYears;
            team.CurrentYear = loaded.CurrentYear;
            RefreshTeam();
        }

        private void btnExportMod_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new()
            {
                Filter = "Lua files (*.lua)|*.lua|All files (*.*)|*.*",
                FileName = "items.lua"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                dataStore.ExportTeamToMod(dialog.FileName, team);
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to export team", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(this, "The team was exported.", "Export to mod", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnShop_Click(object? sender, EventArgs e)
        {
            OpenShop();
        }

        private void OpenShop()
        {
            string hint = team.ScenarioId is not null && dataStore.Scenarios.TryGetValue(team.ScenarioId, out Scenario? scenario)
                ? scenario.ShopHint
                : "";
            using EquipmentShop shop = new(team, dataStore.Equipment, hint);
            if (shop.ShowDialog(this) == DialogResult.OK)
            {
                RefreshTeam();
            }
        }
    }
}
