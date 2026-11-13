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
            IReadOnlyDictionary<int, Activity> activities, IReadOnlyDictionary<int, Trait> traits) : this()
        {
            this.character = character;
            this.attributes = attributes;
            this.activities = activities;
            this.traits = traits;

            Text = character.Name;
            tbxName.Text = character.Name;
            tbxDescription.Text = character.Description;
            RefreshCharacterData();
        }

        private void RefreshCharacterData()
        {
            if (character is null)
            {
                return;
            }

            tbxCash.Text = character.Cash.ToString();

            lbxAttributeValues.Items.Clear();
            foreach (AttributeValue attributeValue in character.AttributeValues)
            {
                string name = attributes.TryGetValue(attributeValue.AttributeId, out Attribute? attribute)
                    ? attribute.Name
                    : $"Unknown ({attributeValue.AttributeId})";
                lbxAttributeValues.Items.Add($"{name}: {attributeValue.Value}");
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

            RefreshCharacterData();
        }

        private void ApplyActivity(Activity activity)
        {
            if (character is null)
            {
                return;
            }

            character.CompletedActivityIds.Add(activity.Id);
            character.Cash += activity.Reward.Cash;

            foreach (AttributeValue reward in activity.Reward.AttributeValues)
            {
                AttributeValue? existing = character.AttributeValues.FirstOrDefault(a => a.AttributeId == reward.AttributeId);
                if (existing is null)
                {
                    character.AttributeValues.Add(new AttributeValue { AttributeId = reward.AttributeId, Value = reward.Value });
                }
                else
                {
                    existing.Value += reward.Value;
                }
            }

            foreach (int traitId in activity.Reward.TraitIds)
            {
                if (traits.TryGetValue(traitId, out Trait? trait) && !character.Traits.Any(t => t.Id == traitId))
                {
                    character.Traits.Add(trait);
                }
            }
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbxName.Text))
            {
                MessageBox.Show(this, "Name is required.", "Invalid character", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (character is not null)
            {
                character.Name = tbxName.Text.Trim();
                character.Description = tbxDescription.Text;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
