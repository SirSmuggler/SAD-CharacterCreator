using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SAD_Character_Creator
{
    internal partial class EditCharacter : Form
    {
        private readonly Character? character;
        private readonly IReadOnlyDictionary<int, Attribute> attributes = new Dictionary<int, Attribute>();
        private readonly IReadOnlyDictionary<int, Activity> activities = new Dictionary<int, Activity>();
        private readonly IReadOnlyDictionary<int, Trait> traits = new Dictionary<int, Trait>();

        public EditCharacter()
        {
            InitializeComponent();
        }

        public EditCharacter(Character character, IReadOnlyDictionary<int, Attribute> attributes,
            IReadOnlyDictionary<int, Activity> activities, IReadOnlyDictionary<int, Trait> traits, bool readOnly = false) : this()
        {
            this.character = character;
            this.attributes = attributes;
            this.activities = activities;
            this.traits = traits;

            Text = character.FullName;
            tbxName.Text = character.FirstName;
            tbxLastName.Text = character.LastName;
            tbxDescription.Text = character.Description;
            RefreshCharacterData();

            if (readOnly)
            {
                tbxName.ReadOnly = true;
                tbxLastName.ReadOnly = true;
                btnStartYear.Visible = false;
                FormClosing += (_, _) => character.Description = tbxDescription.Text;
                btnOk.Visible = false;
                btnCancel.Text = "Close";
                AcceptButton = btnCancel;
            }
        }

        private void RefreshCharacterData()
        {
            if (character is null)
            {
                return;
            }

            tbxCash.Text = character.Cash.ToString();
            tbxAge.Text = character.Age.ToString();
            tbxGender.Text = character.Gender.ToString();

            lbxAttributeValues.Items.Clear();
            foreach (AttributeValue attributeValue in character.AttributeValues)
            {
                string name = attributes.TryGetValue(attributeValue.AttributeId, out Attribute? attribute)
                    ? attribute.Name
                    : $"Unknown ({attributeValue.AttributeId})";
                lbxAttributeValues.Items.Add($"{name}: {attributeValue.Value}{(attributeValue.Inclination is null ? "" : $" ({attributeValue.Inclination})")}");
            }

            lbxCompletedActivities.Items.Clear();
            foreach (int id in character.CompletedActivityIds)
            {
                lbxCompletedActivities.Items.Add(activities.TryGetValue(id, out Activity? activity)
                    ? activity.Name
                    : $"Unknown ({id})");
            }

            lbxTraits.Items.Clear();
            foreach (Trait trait in character.Traits)
            {
                lbxTraits.Items.Add(trait.Name);
            }
        }

        private void btnStartYear_Click(object? sender, EventArgs e)
        {
            if (character is null)
            {
                return;
            }

            using StartYear form = new(character, activities);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            foreach (Activity activity in form.SelectedActivities)
            {
                ApplyActivity(activity);
            }
            character.Age++;

            RefreshCharacterData();
        }

        private void ApplyActivity(Activity activity)
        {
            if (character is null)
            {
                return;
            }

            character.Cash += activity.Reward.Cash;
            character.ApplyActivity(activity, traits);
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbxName.Text) || string.IsNullOrWhiteSpace(tbxLastName.Text))
            {
                MessageBox.Show(this, "First name and last name are required.", "Invalid character", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (character is not null)
            {
                character.FirstName = tbxName.Text.Trim();
                character.LastName = tbxLastName.Text.Trim();
                character.Description = tbxDescription.Text;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
