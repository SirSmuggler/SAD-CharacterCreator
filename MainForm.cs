namespace SAD_Character_Creator
{
    public partial class frmMain : Form
    {
        private readonly Loader loader = new();
        private readonly Character character = new() { Name = "New character" };

        public frmMain()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                loader.LoadAll();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to load data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (int attributeId in loader.Attributes.Keys)
            {
                if (!character.AttributeValues.Any(a => a.AttributeId == attributeId))
                {
                    character.AttributeValues.Add(new AttributeValue { AttributeId = attributeId, Value = 0 });
                }
            }

            lbxActivities.DisplayMember = nameof(Activity.Name);
            lbxActivities.DataSource = loader.Activities.Values.ToList();
            lbxActivities.DoubleClick += LbxActivities_DoubleClick;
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
            using EditActivity form = new(activity, loader.Activities, loader.Attributes, loader.Traits);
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
                Id = loader.Activities.Count == 0 ? 1 : loader.Activities.Keys.Max() + 1,
                Name = "New activity"
            };

            using EditActivity form = new(activity, loader.Activities, loader.Attributes, loader.Traits);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            loader.Activities.Add(activity.Id, activity);
            SaveActivities();
            RefreshActivities(activity);
        }

        private void btnRemoveActivity_Click(object? sender, EventArgs e)
        {
            if (lbxActivities.SelectedItem is not Activity activity)
            {
                return;
            }

            List<Activity> dependents = loader.Activities.Values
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

            loader.Activities.Remove(activity.Id);
            SaveActivities();
            RefreshActivities(null);
        }

        private void btnEditCharacter_Click(object? sender, EventArgs e)
        {
            using EditCharacter form = new(character, loader.Attributes, loader.Activities, loader.Traits);
            form.ShowDialog(this);
        }

        private ActivityOverview? overview;

        private void btnOverview_Click(object? sender, EventArgs e)
        {
            if (overview is null || overview.IsDisposed)
            {
                overview = new ActivityOverview(loader.Activities, EditExistingActivity);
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
                loader.SaveActivities();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Failed to save data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshActivities(Activity? select)
        {
            lbxActivities.DataSource = loader.Activities.Values.ToList();
            if (select is not null)
            {
                lbxActivities.SelectedItem = select;
            }
        }
    }
}
