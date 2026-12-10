namespace SAD_Character_Creator
{
    public partial class EditBaseData : Form
    {
        private readonly DataStore dataStore;
        private ActivityOverview? overview;

        internal EditBaseData(DataStore dataStore)
        {
            this.dataStore = dataStore;
            InitializeComponent();

            lbxActivities.DisplayMember = nameof(Activity.Name);
            lbxActivities.DataSource = dataStore.Activities.Values.ToList();
            lbxActivities.DoubleClick += LbxActivities_DoubleClick;

            lbxEquipment.DisplayMember = nameof(Equipment.Name);
            lbxEquipment.DataSource = dataStore.Equipment.Values.ToList();
            lbxEquipment.DoubleClick += LbxEquipment_DoubleClick;

            lbxScenarios.DisplayMember = nameof(Scenario.Name);
            lbxScenarios.DataSource = dataStore.Scenarios.Values.ToList();
            lbxScenarios.DoubleClick += LbxScenarios_DoubleClick;

            lbxDifficulties.DisplayMember = nameof(Difficulty.Name);
            lbxDifficulties.DataSource = dataStore.Difficulties.Values.ToList();
            lbxDifficulties.DoubleClick += LbxDifficulties_DoubleClick;

            AddEventsTab();
        }

        private readonly ListView lvwEvents = new()
        {
            View = View.Details,
            FullRowSelect = true,
            MultiSelect = false,
            HideSelection = false,
            ShowItemToolTips = true,
            Location = new Point(10, 22),
            Size = new Size(534, 322)
        };

        // Events are listed with their classification and availability so the list doubles as an overview
        private void AddEventsTab()
        {
            lvwEvents.Columns.Add("Name", 300);
            lvwEvents.Columns.Add("Type", 100);
            lvwEvents.Columns.Add("When", 100);
            lvwEvents.DoubleClick += (_, _) => EditSelectedEvent();
            lvwEvents.ColumnClick += LvwEvents_ColumnClick;

            Button btnAdd = new() { Text = "Add", Location = new Point(10, 352), Size = new Size(112, 27) };
            Button btnRemove = new() { Text = "Remove", Location = new Point(132, 352), Size = new Size(112, 27) };
            btnAdd.Click += (_, _) => AddEvent();
            btnRemove.Click += (_, _) => RemoveEvent();

            GroupBox group = new() { Text = "Events", Location = new Point(6, 6), Size = new Size(554, 390) };
            group.Controls.AddRange([lvwEvents, btnAdd, btnRemove]);
            TabPage page = new("Events") { UseVisualStyleBackColor = true };
            page.Controls.Add(group);
            tabBaseData.TabPages.Add(page);

            RefreshEvents(null);
        }

        private void LvwEvents_ColumnClick(object? sender, ColumnClickEventArgs e)
        {
            if (lvwEvents.ListViewItemSorter is EventColumnComparer current && current.Column == e.Column)
            {
                current.Descending = !current.Descending;
            }
            else
            {
                lvwEvents.ListViewItemSorter = new EventColumnComparer { Column = e.Column };
            }
            lvwEvents.Sort();
            lvwEvents.SelectedItems.Cast<ListViewItem>().FirstOrDefault()?.EnsureVisible();
        }

        private sealed class EventColumnComparer : System.Collections.IComparer
        {
            public int Column { get; init; }
            public bool Descending { get; set; }

            public int Compare(object? x, object? y)
            {
                if (x is not ListViewItem a || y is not ListViewItem b)
                {
                    return 0;
                }
                int result = string.Compare(a.SubItems[Column].Text, b.SubItems[Column].Text, StringComparison.CurrentCultureIgnoreCase);
                if (result == 0 && Column != 0)
                {
                    result = string.Compare(a.Text, b.Text, StringComparison.CurrentCultureIgnoreCase);
                }
                return Descending ? -result : result;
            }
        }

        private GameEvent? SelectedEvent => lvwEvents.SelectedItems.Count > 0 ? lvwEvents.SelectedItems[0].Tag as GameEvent : null;

        private void RefreshEvents(GameEvent? select)
        {
            lvwEvents.BeginUpdate();
            lvwEvents.Items.Clear();
            foreach (GameEvent gameEvent in dataStore.Events.Values.OrderBy(e => e.Classification).ThenBy(e => e.Name))
            {
                string when = (gameEvent.EndOfYear, gameEvent.Journey) switch
                {
                    (true, true) => "Both",
                    (true, false) => "Year",
                    _ => "Journey"
                };
                ListViewItem item = new([gameEvent.Name, gameEvent.Classification.ToString(), when]) { Tag = gameEvent, ToolTipText = gameEvent.Description };
                lvwEvents.Items.Add(item);
                item.Selected = gameEvent == select;
            }
            lvwEvents.EndUpdate();
        }

        private void EditSelectedEvent()
        {
            if (SelectedEvent is not GameEvent gameEvent)
            {
                return;
            }

            using EditEvent form = new(gameEvent, dataStore);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            SaveBaseData(dataStore.SaveEvents);
            RefreshEvents(gameEvent);
        }

        private void AddEvent()
        {
            GameEvent gameEvent = new()
            {
                Id = dataStore.Events.Count == 0 ? 1 : dataStore.Events.Keys.Max() + 1,
                Name = "New event",
                Options = [new EventOption()]
            };

            using EditEvent form = new(gameEvent, dataStore);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            dataStore.Events.Add(gameEvent.Id, gameEvent);
            SaveBaseData(dataStore.SaveEvents);
            RefreshEvents(gameEvent);
        }

        private void RemoveEvent()
        {
            if (SelectedEvent is not GameEvent gameEvent)
            {
                return;
            }

            if (MessageBox.Show(this, $"Remove '{gameEvent.Name}'?", "Remove event", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            dataStore.Events.Remove(gameEvent.Id);
            SaveBaseData(dataStore.SaveEvents);
            RefreshEvents(null);
        }

        private void LbxScenarios_DoubleClick(object? sender, EventArgs e)
        {
            if (lbxScenarios.SelectedItem is not Scenario scenario)
            {
                return;
            }

            string originalId = scenario.Id;
            using EditScenario form = new(scenario, dataStore.Scenarios);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            if (scenario.Id != originalId)
            {
                dataStore.Scenarios.Remove(originalId);
                dataStore.Scenarios.Add(scenario.Id, scenario);
            }

            SaveBaseData(dataStore.SaveScenarios);
            RefreshList(lbxScenarios, dataStore.Scenarios.Values, scenario);
        }

        private void btnAddScenario_Click(object? sender, EventArgs e)
        {
            Scenario scenario = new() { Name = "New scenario" };

            using EditScenario form = new(scenario, dataStore.Scenarios);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            dataStore.Scenarios.Add(scenario.Id, scenario);
            SaveBaseData(dataStore.SaveScenarios);
            RefreshList(lbxScenarios, dataStore.Scenarios.Values, scenario);
        }

        private void btnRemoveScenario_Click(object? sender, EventArgs e)
        {
            if (lbxScenarios.SelectedItem is not Scenario scenario)
            {
                return;
            }

            if (MessageBox.Show(this, $"Remove '{scenario.Name}'?", "Remove scenario", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            dataStore.Scenarios.Remove(scenario.Id);
            SaveBaseData(dataStore.SaveScenarios);
            RefreshList(lbxScenarios, dataStore.Scenarios.Values, null);
        }

        private void LbxDifficulties_DoubleClick(object? sender, EventArgs e)
        {
            if (lbxDifficulties.SelectedItem is not Difficulty difficulty)
            {
                return;
            }

            string originalId = difficulty.Id;
            using EditDifficulty form = new(difficulty, dataStore.Difficulties);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            if (difficulty.Id != originalId)
            {
                dataStore.Difficulties.Remove(originalId);
                dataStore.Difficulties.Add(difficulty.Id, difficulty);
            }

            SaveBaseData(dataStore.SaveDifficulties);
            RefreshList(lbxDifficulties, dataStore.Difficulties.Values, difficulty);
        }

        private void btnAddDifficulty_Click(object? sender, EventArgs e)
        {
            Difficulty difficulty = new() { Name = "New difficulty" };

            using EditDifficulty form = new(difficulty, dataStore.Difficulties);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            dataStore.Difficulties.Add(difficulty.Id, difficulty);
            SaveBaseData(dataStore.SaveDifficulties);
            RefreshList(lbxDifficulties, dataStore.Difficulties.Values, difficulty);
        }

        private void btnRemoveDifficulty_Click(object? sender, EventArgs e)
        {
            if (lbxDifficulties.SelectedItem is not Difficulty difficulty)
            {
                return;
            }

            if (MessageBox.Show(this, $"Remove '{difficulty.Name}'?", "Remove difficulty", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            dataStore.Difficulties.Remove(difficulty.Id);
            SaveBaseData(dataStore.SaveDifficulties);
            RefreshList(lbxDifficulties, dataStore.Difficulties.Values, null);
        }

        private void SaveBaseData(Action save)
        {
            try
            {
                save();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to save data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void RefreshList<T>(ListBox listBox, IEnumerable<T> items, T? select) where T : class
        {
            listBox.DataSource = items.ToList();
            if (select is not null)
            {
                listBox.SelectedItem = select;
            }
        }

        private void LbxEquipment_DoubleClick(object? sender, EventArgs e)
        {
            if (lbxEquipment.SelectedItem is not Equipment equipment)
            {
                return;
            }

            string originalId = equipment.Id;
            using EditEquipment form = new(equipment, dataStore.Equipment);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            if (equipment.Id != originalId)
            {
                dataStore.Equipment.Remove(originalId);
                dataStore.Equipment.Add(equipment.Id, equipment);
            }

            SaveEquipment();
            RefreshEquipment(equipment);
        }

        private void btnAddEquipment_Click(object? sender, EventArgs e)
        {
            Equipment equipment = new() { Name = "New equipment" };

            using EditEquipment form = new(equipment, dataStore.Equipment);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            dataStore.Equipment.Add(equipment.Id, equipment);
            SaveEquipment();
            RefreshEquipment(equipment);
        }

        private void btnRemoveEquipment_Click(object? sender, EventArgs e)
        {
            if (lbxEquipment.SelectedItem is not Equipment equipment)
            {
                return;
            }

            if (MessageBox.Show(this, $"Remove '{equipment.Name}'?", "Remove equipment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            dataStore.Equipment.Remove(equipment.Id);
            SaveEquipment();
            RefreshEquipment(null);
        }

        private void SaveEquipment()
        {
            try
            {
                dataStore.SaveEquipment();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to save data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshEquipment(Equipment? select)
        {
            lbxEquipment.DataSource = dataStore.Equipment.Values.ToList();
            if (select is not null)
            {
                lbxEquipment.SelectedItem = select;
            }
        }

        private void LbxActivities_DoubleClick(object? sender, EventArgs e)
        {
            if (lbxActivities.SelectedItem is not Activity activity)
            {
                return;
            }

            EditExistingActivity(activity, this);
        }

        private bool EditExistingActivity(Activity activity, IWin32Window owner)
        {
            using EditActivity form = new(activity, dataStore.Activities, dataStore.Attributes, dataStore.Traits);
            if (form.ShowDialog(owner) != DialogResult.OK)
            {
                return false;
            }

            SaveActivities();
            RefreshActivities(activity);
            return true;
        }

        private void btnAddActivity_Click(object? sender, EventArgs e)
        {
            Activity activity = new()
            {
                Id = dataStore.Activities.Count == 0 ? 1 : dataStore.Activities.Keys.Max() + 1,
                Name = "New activity"
            };

            using EditActivity form = new(activity, dataStore.Activities, dataStore.Attributes, dataStore.Traits);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            dataStore.Activities.Add(activity.Id, activity);
            SaveActivities();
            RefreshActivities(activity);
        }

        private void btnRemoveActivity_Click(object? sender, EventArgs e)
        {
            if (lbxActivities.SelectedItem is not Activity activity)
            {
                return;
            }

            List<Activity> dependents = dataStore.Activities.Values
                .Where(c => c.Prerequisites.Any(p => p.RequiredActivityIds.Contains(activity.Id)))
                .ToList();

            string message = $"Remove '{activity.Name}'?";
            if (dependents.Count > 0)
            {
                message += $"{Environment.NewLine}{Environment.NewLine}It will also be removed as a prerequisite from:{Environment.NewLine}"
                    + string.Join(Environment.NewLine, dependents.Select(c => " - " + c.Name));
            }

            if (MessageBox.Show(this, message, "Remove activity", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            foreach (Activity dependent in dependents)
            {
                foreach (Prerequisite prerequisite in dependent.Prerequisites)
                {
                    prerequisite.RequiredActivityIds.Remove(activity.Id);
                }
                // An alternative with no remaining requirements would make the Activity freely available, so drop it
                dependent.Prerequisites.RemoveAll(p => p.RequiredActivityIds.Count == 0);
            }

            dataStore.Activities.Remove(activity.Id);
            SaveActivities();
            RefreshActivities(null);
        }

        private void btnOverview_Click(object? sender, EventArgs e)
        {
            if (overview is null || overview.IsDisposed)
            {
                overview = new ActivityOverview(dataStore.Activities, dataStore.Attributes, dataStore.Traits, EditExistingActivity);
                overview.Show(this);
            }
            else
            {
                overview.Activate();
            }
        }

        private void SaveActivities()
        {
            try
            {
                dataStore.SaveActivities();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to save data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshActivities(Activity? select)
        {
            lbxActivities.DataSource = dataStore.Activities.Values.ToList();
            if (select is not null)
            {
                lbxActivities.SelectedItem = select;
            }
        }
    }
}
