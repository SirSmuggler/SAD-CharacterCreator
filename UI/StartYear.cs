using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SAD_Character_Creator
{
    internal partial class StartYear : Form
    {
        private readonly Character? character;
        private readonly IReadOnlyDictionary<int, Activity> activities = new Dictionary<int, Activity>();

        public List<Activity> SelectedActivities { get; } = [];

        public StartYear()
        {
            InitializeComponent();
        }

        public StartYear(Character character, IReadOnlyDictionary<int, Activity> activities) : this()
        {
            this.character = character;
            this.activities = activities;

            cbxSemester1.DisplayMember = nameof(Activity.Name);
            cbxSemester2.DisplayMember = nameof(Activity.Name);
            cbxSemester1.DataSource = GetAvailableActivities(character.CompletedActivityIds);
            cbxSemester1.SelectedIndexChanged += CbxSemester1_SelectedIndexChanged;
            RefreshSemester2();
        }

        private void CbxSemester1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshSemester2();
        }

        private void RefreshSemester2()
        {
            if (character is null)
            {
                return;
            }

            List<int> completed = new(character.CompletedActivityIds);
            if (cbxSemester1.SelectedItem is Activity first)
            {
                completed.Add(first.Id);
            }

            cbxSemester2.DataSource = GetAvailableActivities(completed);
        }

        // An Activity is available if it is repeatable or has not been completed, and either has no prerequisites
        // or all required activities of at least one alternative have been completed
        private List<Activity> GetAvailableActivities(ICollection<int> completed)
        {
            return activities.Values
                .Where(a => a.Repeatable || !completed.Contains(a.Id))
                .Where(a => a.Prerequisites.Count == 0
                    || a.Prerequisites.Any(p => p.RequiredActivityIds.All(completed.Contains)))
                .OrderBy(a => a.Name)
                .ToList();
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (cbxSemester1.SelectedItem is not Activity first || cbxSemester2.SelectedItem is not Activity second)
            {
                MessageBox.Show(this, "Select an activity for both semesters.", "Start new year", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedActivities.Add(first);
            SelectedActivities.Add(second);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
