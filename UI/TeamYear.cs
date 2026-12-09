using System.Text;

namespace SAD_Character_Creator
{
    internal partial class TeamYear : Form
    {
        private readonly Character character;
        private readonly IReadOnlyDictionary<int, Activity> activities;
        private readonly IReadOnlyDictionary<int, Attribute> attributes;
        private readonly IReadOnlyDictionary<int, Trait> traits;
        private Activity? semester1;
        private Activity? semester2;

        public List<Activity> SelectedActivities { get; } = [];

        public TeamYear(Character character, int year, int totalYears, IReadOnlyDictionary<int, Activity> activities,
            IReadOnlyDictionary<int, Attribute> attributes, IReadOnlyDictionary<int, Trait> traits)
        {
            this.character = character;
            this.activities = activities;
            this.attributes = attributes;
            this.traits = traits;
            InitializeComponent();

            Text = $"{character.FullName} - year {year} of {totalYears}";
            lblCharacter.Text = $"{character.FullName} - year {year} of {totalYears}";
            lblCharacterDescription.Text = character.Description;
            ShowCharacterStatus();
            ShowCompletedActivities();

            lbxActivities.DisplayMember = nameof(Activity.SelectionName);
            lbxActivities.SelectedIndexChanged += (_, _) => ShowDetails(lbxActivities.SelectedItem as Activity);
            lbxActivities.DoubleClick += (_, _) => AddSelectedActivity();
            tbxSemester1.Click += (_, _) => ShowDetails(semester1);
            tbxSemester2.Click += (_, _) => ShowDetails(semester2);
            RefreshActivities();

            ShowDetails(lbxActivities.SelectedItem as Activity);
        }

        // The list shows
        // semester 1 count as completed so they unlock follow-ups and non-repeatables are not offered twice
        private void RefreshActivities()
        {
            List<int> completed = new(character.CompletedActivityIds);
            if (semester1 is not null)
            {
                completed.Add(semester1.Id);
            }

            Activity? selected = lbxActivities.SelectedItem as Activity;
            lbxActivities.DataSource = GetAvailableActivities(completed);
            if (selected is not null && lbxActivities.Items.Contains(selected))
            {
                lbxActivities.SelectedItem = selected;
            }

            tbxSemester1.Text = semester1?.Name ?? "";
            tbxSemester2.Text = semester2?.Name ?? "";
            btnClearSemester1.Enabled = semester1 is not null;
            btnClearSemester2.Enabled = semester2 is not null;
            btnAddActivity.Enabled = semester1 is null || semester2 is null;
        }

        private void AddSelectedActivity()
        {
            if (lbxActivities.SelectedItem is not Activity activity)
            {
                return;
            }

            if (semester1 is null)
            {
                semester1 = activity;
            }
            else if (semester2 is null)
            {
                semester2 = activity;
            }
            else
            {
                return;
            }

            RefreshActivities();
        }

        private void btnAddActivity_Click(object? sender, EventArgs e)
        {
            AddSelectedActivity();
        }

        private void btnClearSemester1_Click(object? sender, EventArgs e)
        {
            // Semester 2 may depend on semester 1, so both are cleared
            semester1 = null;
            semester2 = null;
            RefreshActivities();
        }

        private void btnClearSemester2_Click(object? sender, EventArgs e)
        {
            semester2 = null;
            RefreshActivities();
        }

        private void ShowCharacterStatus()
        {
            lbxStatus.Items.Clear();
            foreach (AttributeValue attributeValue in character.AttributeValues)
            {
                string name = attributes.TryGetValue(attributeValue.AttributeId, out Attribute? attribute)
                    ? attribute.Name
                    : $"Unknown ({attributeValue.AttributeId})";
                lbxStatus.Items.Add($"{name}: {attributeValue.Value}{(attributeValue.Inclination is null ? "" : $" ({attributeValue.Inclination})")}");
            }
            foreach (Trait trait in character.Traits)
            {
                lbxStatus.Items.Add($"Trait: {trait.Name}");
            }
        }

        private void ShowCompletedActivities()
        {
            lbxCompleted.Items.Clear();
            foreach (int id in character.CompletedActivityIds)
            {
                lbxCompleted.Items.Add(activities.TryGetValue(id, out Activity? activity) ? activity : $"Unknown ({id})");
            }
            lbxCompleted.DisplayMember = nameof(Activity.Name);
            lbxCompleted.SelectedIndexChanged += (_, _) =>
            {
                if (lbxCompleted.SelectedItem is Activity activity)
                {
                    ShowDetails(activity);
                }
            };
        }

        private List<Activity> GetAvailableActivities(ICollection<int> completed)
        {
            return activities.Values
                .Where(a => a.IsAvailable(completed))
                .OrderBy(a => a.SelectionName)
                .ToList();
        }

        private void ShowDetails(Activity? activity)
        {
            if (activity is null)
            {
                tbxDetails.Text = "";
                return;
            }

            StringBuilder text = new();
            text.AppendLine(activity.Name);
            text.AppendLine();
            text.AppendLine(activity.Description);
            text.AppendLine();
            text.AppendLine("Reward:");
            if (activity.Reward.Cash != 0)
            {
                text.AppendLine($"  Cash to team treasury: {activity.Reward.Cash:N0}");
            }
            foreach (AttributeValue value in activity.Reward.AttributeValues)
            {
                string name = attributes.TryGetValue(value.AttributeId, out Attribute? attribute) ? attribute.Name : $"Unknown ({value.AttributeId})";
                text.AppendLine($"  {name} {value.Value:+#;-#;0}{(value.Inclination is null ? "" : $" ({value.Inclination})")}");
            }
            foreach (int traitId in activity.Reward.TraitIds)
            {
                if (traits.TryGetValue(traitId, out Trait? trait))
                {
                    text.AppendLine($"  Trait: {trait.Name} - {trait.Description}");
                }
            }
            if (activity.Repeatable)
            {
                text.AppendLine();
                text.AppendLine("Repeatable.");
            }

            List<Activity> unlocks = activities.Values
                .Where(a => a.Prerequisites.Any(p => p.RequiredActivityIds.Contains(activity.Id)))
                .OrderBy(a => a.Name)
                .ToList();
            text.AppendLine();
            text.AppendLine("Leads to:");
            if (unlocks.Count == 0)
            {
                text.AppendLine("  Nothing");
            }
            foreach (Activity unlock in unlocks)
            {
                text.AppendLine($"  {unlock.Name}");
            }

            tbxDetails.Text = text.ToString();
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (semester1 is not Activity first || semester2 is not Activity second)
            {
                MessageBox.Show(this, "Select an activity for both semesters.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedActivities.Add(first);
            SelectedActivities.Add(second);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
