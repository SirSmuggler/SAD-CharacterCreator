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

            lbxMembers.DisplayMember = nameof(Character.FullName);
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
            switch (team.Phase)
            {
                case TeamPhase.Journey:
                    lblYear.Text = "Journey event:";
                    lblYearValue.Text = $"{team.JourneyIndex} of {team.JourneyClassifications.Count}";
                    btnPlayYear.Text = "Next event";
                    btnPlayYear.Enabled = hasTeam;
                    break;
                case TeamPhase.Done:
                    lblYear.Text = "Journey event:";
                    lblYearValue.Text = "Arrived";
                    btnPlayYear.Text = "Arrived";
                    btnPlayYear.Enabled = false;
                    break;
                default:
                    bool yearsLeft = team.CurrentYear < team.PreparationYears;
                    lblYear.Text = "Preparation year:";
                    lblYearValue.Text = hasTeam ? $"{team.CurrentYear} of {team.PreparationYears}" : "-";
                    btnPlayYear.Text = yearsLeft || !hasTeam ? "Play next year" : "Start journey";
                    btnPlayYear.Enabled = hasTeam;
                    break;
            }
            // The shop is only open during the preparation, the journey starts after the last chance to buy
            btnShop.Enabled = hasTeam && team.Phase == TeamPhase.Preparation;
            btnExportMod.Enabled = hasTeam;
        }

        private void RefreshAttributes()
        {
            lvwAttributes.BeginUpdate();
            lvwAttributes.Items.Clear();
            foreach (Attribute attribute in dataStore.Attributes.Values.OrderBy(a => a.Name))
            {
                var ranked = team.Characters
                    .Select(c => (Member: c, Value: c.AttributeValues.FirstOrDefault(v => v.AttributeId == attribute.Id)?.Value ?? 0))
                    .OrderByDescending(x => x.Value)
                    .ToList();
                var best = ranked.FirstOrDefault();
                List<string> tied = best.Value > 0 ? ranked.Where(x => x.Value == best.Value).Select(x => x.Member.FullName).ToList() : [];
                string value = best.Member is null ? "-" : best.Value.ToString();
                string member = tied.Count switch
                {
                    0 => "",
                    1 => tied[0],
                    _ => tied[0] + " *"
                };
                string toolTip = tied.Count > 1
                    ? $"{attribute.Description}{Environment.NewLine}{Environment.NewLine}* Tied: {string.Join(", ", tied)}"
                    : attribute.Description;
                lvwAttributes.Items.Add(new ListViewItem([attribute.Name, value, member]) { ToolTipText = toolTip });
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
                Character member = new() { FirstName = "Member", LastName = i.ToString() };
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

            // Relations are optional, cancelling leaves the new team without relations
            if (members.Count > 1)
            {
                using RelationsDialog relations = new(members);
                relations.ShowDialog(this);
            }

            team.Characters = members;
            team.ScenarioId = setup.SelectedScenario?.Id;
            team.DifficultyId = setup.SelectedDifficulty?.Id;
            team.Equipment = [];
            team.TeamTreasury = setup.StartingTreasury;
            team.PreparationYears = setup.PreparationYears;
            team.CurrentYear = 0;
            team.Phase = TeamPhase.Preparation;
            team.EventHistory = [];
            team.JourneyClassifications = [];
            team.JourneyIndex = 0;
            RefreshTeam();
        }

        private void btnPlayYear_Click(object? sender, EventArgs e)
        {
            if (team.Phase == TeamPhase.Journey)
            {
                PlayJourneyEvent();
            }
            else if (team.CurrentYear >= team.PreparationYears)
            {
                StartJourney();
            }
            else
            {
                PlayYear();
            }
        }

        private void PlayYear()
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

            EventRunner runner = new(this, dataStore, team);
            if (runner.Engine.SelectEndOfYearEvent(team) is GameEvent yearEvent)
            {
                runner.Run(yearEvent, $"End of year {year}", journey: false);
                RefreshTeam();
            }

            if (team.CurrentYear == team.PreparationYears)
            {
                MessageBox.Show(this, "All preparation years have been played. The team can now spend its treasury on equipment. This is the last chance to shop before the journey starts.", "Team ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OpenShop();
            }
        }

        private void StartJourney()
        {
            if (MessageBox.Show(this, "Start the journey? The equipment shop will no longer be available.", "Start journey", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            MessageBox.Show(this, "Space travel is a precision sport. Even a fractional error in the initial state can lead to missing your mark by millions of kilometers if the journey is just a few hundred light-years long. Needless to say, the boarding process is meticulous, and everyone is required to state their weight and height.", "Boarding", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Collected first so cancelling leaves every member and the team untouched
            List<(Character Member, int Height, int Weight)> measurements = [];
            for (int i = 0; i < team.Characters.Count; i++)
            {
                Character member = team.Characters[i];
                Character copy = new() { FirstName = member.FirstName, LastName = member.LastName, Height = member.Height, Weight = member.Weight };
                using BoardingDetails form = new(copy, $"Boarding - member {i + 1} of {team.Characters.Count}");
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                measurements.Add((member, copy.Height, copy.Weight));
            }
            foreach ((Character member, int height, int weight) in measurements)
            {
                member.Height = height;
                member.Weight = weight;
            }

            try
            {
                team.JourneyClassifications = new EventEngine(dataStore).PlanJourney(team);
            }
            catch (InvalidDataException ex)
            {
                MessageBox.Show(this, ex.Message, "Start journey", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            team.JourneyIndex = 0;
            team.Phase = team.JourneyClassifications.Count > 0 ? TeamPhase.Journey : TeamPhase.Done;
            RefreshTeam();
            if (team.Phase == TeamPhase.Done)
            {
                MessageBox.Show(this, "The journey was uneventful. The team has arrived.", "Journey", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void PlayJourneyEvent()
        {
            EventRunner runner = new(this, dataStore, team);
            // Slots without an available event of their classification when their turn comes are skipped
            while (team.JourneyIndex < team.JourneyClassifications.Count)
            {
                int index = team.JourneyIndex++;
                GameEvent? journeyEvent = runner.Engine.SelectJourneyEvent(team, team.JourneyClassifications[index]);
                if (journeyEvent is not null)
                {
                    runner.Run(journeyEvent, $"Journey event {index + 1} of {team.JourneyClassifications.Count}", journey: true);
                    break;
                }
            }

            if (team.JourneyIndex >= team.JourneyClassifications.Count)
            {
                team.Phase = TeamPhase.Done;
                MessageBox.Show(this, "The team has arrived at the planet and is ready to be exported.", "Journey complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            RefreshTeam();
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
            team.Phase = loaded.Phase;
            team.EventHistory = loaded.EventHistory;
            team.JourneyClassifications = loaded.JourneyClassifications;
            team.JourneyIndex = loaded.JourneyIndex;
            RefreshTeam();
        }

        private void btnExportMod_Click(object? sender, EventArgs e)
        {
            using ClothingDialog clothing = new(team, dataStore.Equipment);
            if (clothing.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            using ExportModDialog dialog = new();
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string modPath = Path.Combine(dialog.ParentPath, dialog.ModName);
            if (Directory.Exists(modPath)
                && MessageBox.Show(this, $"The folder '{modPath}' already exists. Overwrite the mod files?", "Export to mod", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                dataStore.ExportTeamToMod(dialog.ParentPath, dialog.ModName, team, clothing.Assignments);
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
