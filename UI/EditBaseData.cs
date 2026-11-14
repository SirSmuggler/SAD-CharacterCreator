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
                overview = new ActivityOverview(dataStore.Activities, EditExistingActivity);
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
