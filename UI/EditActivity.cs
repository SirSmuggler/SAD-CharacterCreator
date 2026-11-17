using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SAD_Character_Creator
{
    internal partial class EditActivity : Form
    {
        private readonly Activity? activity;
        private readonly IReadOnlyDictionary<int, Activity> allActivities = new Dictionary<int, Activity>();

        private readonly ToolTip traitToolTip = new();
        private int hoveredTraitIndex = -1;

        public EditActivity()
        {
            InitializeComponent();
        }

        private void ClbTraits_MouseMove(object? sender, MouseEventArgs e)
        {
            int index = clbTraits.IndexFromPoint(e.Location);
            if (index == hoveredTraitIndex)
            {
                return;
            }

            hoveredTraitIndex = index;
            if (index >= 0 && clbTraits.Items[index] is Trait trait)
            {
                traitToolTip.SetToolTip(clbTraits, trait.Description);
            }
            else
            {
                traitToolTip.SetToolTip(clbTraits, null);
            }
        }

        public EditActivity(Activity activity, IReadOnlyDictionary<int, Activity> allActivities,
            IReadOnlyDictionary<int, Attribute> attributes, IReadOnlyDictionary<int, Trait> traits) : this()
        {
            this.activity = activity;
            this.allActivities = allActivities;

            Text = activity.Name;
            tbxName.Text = activity.Name;
            tbxDescription.Text = activity.Description;
            cbxRepeatable.Checked = activity.Repeatable;

            LoadReward(activity.Reward, attributes, traits);

            cbxActivity.DisplayMember = nameof(Activity.Name);
            cbxActivity.DataSource = allActivities.Values
                .Where(c => c.Id != activity.Id)
                .OrderBy(c => c.Name)
                .ToList();

            // Top level nodes are alternative paths (OR); their child nodes must all be completed (AND)
            tvwPrerequisites.BeginUpdate();
            foreach (Prerequisite prerequisite in activity.Prerequisites)
            {
                TreeNode alternative = AddAlternativeNode();
                foreach (int id in prerequisite.RequiredActivityIds)
                {
                    AddActivityNode(alternative, id);
                }
            }
            tvwPrerequisites.ExpandAll();
            tvwPrerequisites.EndUpdate();
        }

        private void LoadReward(Reward reward, IReadOnlyDictionary<int, Attribute> attributes, IReadOnlyDictionary<int, Trait> traits)
        {
            nudCash.Value = reward.Cash;

            colAttribute.DisplayMember = nameof(Attribute.Name);
            colAttribute.ValueMember = nameof(Attribute.Id);
            colAttribute.ValueType = typeof(int);
            colAttribute.DataSource = attributes.Values.OrderBy(a => a.Name).ToList();
            foreach (AttributeValue attributeValue in reward.AttributeValues)
            {
                dgvAttributes.Rows.Add(attributeValue.AttributeId, attributeValue.Value, attributeValue.Inclination?.ToString() ?? "");
            }

            dgvAttributes.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvAttributes.EditingControlShowing += (_, e) =>
            {
                if (e.Control is ComboBox comboBox && dgvAttributes.CurrentCell?.OwningColumn == colAttribute)
                {
                    BeginInvoke(() => comboBox.DroppedDown = true);
                }
            };

            clbTraits.DisplayMember = nameof(Trait.Name);
            clbTraits.ItemBackColorSelector = item => item is Trait t
                ? (t.IsNegative ? Color.FromArgb(255, 220, 220) : Color.FromArgb(220, 255, 220))
                : null;
            clbTraits.MouseMove += ClbTraits_MouseMove;
            clbTraits.MouseLeave += (_, _) => { traitToolTip.Hide(clbTraits); hoveredTraitIndex = -1; };
            foreach (Trait trait in traits.Values.OrderBy(p => p.Name))
            {
                clbTraits.Items.Add(trait, reward.TraitIds.Contains(trait.Id));
            }
        }

        // Returns null and shows a message if the grid contains invalid rows
        private List<AttributeValue>? ReadAttributeValues()
        {
            List<AttributeValue> result = [];
            foreach (DataGridViewRow row in dgvAttributes.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                if (row.Cells[colAttribute.Index].Value is not int attributeId)
                {
                    ShowInvalid("Every attribute reward row must have an attribute selected.");
                    return null;
                }

                if (row.Cells[colValue.Index].Value is not int value)
                {
                    value = 0;
                    if (row.Cells[colValue.Index].Value is not null)
                    {
                        ShowInvalid("Every attribute reward row must have a whole number value.");
                        return null;
                    }
                }

                Inclination? inclination = Enum.TryParse(row.Cells[colInclination.Index].Value as string, out Inclination parsed)
                    ? parsed
                    : null;

                if (result.Any(a => a.AttributeId == attributeId))
                {
                    ShowInvalid("The same attribute is listed more than once in the reward.");
                    return null;
                }

                result.Add(new AttributeValue { AttributeId = attributeId, Value = value, Inclination = inclination });
            }
            return result;
        }

        private void ShowInvalid(string message)
        {
            MessageBox.Show(this, message, "Invalid activity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void dgvAttributes_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Context.HasFlag(DataGridViewDataErrorContexts.Commit) || e.Context.HasFlag(DataGridViewDataErrorContexts.Parsing))
            {
                ShowInvalid("Value must be a whole number.");
            }
            e.Cancel = true;
        }

        private TreeNode AddAlternativeNode()
        {
            TreeNode node = tvwPrerequisites.Nodes.Add("");
            RenumberAlternatives();
            return node;
        }

        private void AddActivityNode(TreeNode alternative, int id)
        {
            string name = allActivities.TryGetValue(id, out Activity? required) ? required.Name : $"<unknown #{id}>";
            alternative.Nodes.Add(new TreeNode(name) { Tag = id });
        }

        private void RenumberAlternatives()
        {
            for (int i = 0; i < tvwPrerequisites.Nodes.Count; i++)
            {
                tvwPrerequisites.Nodes[i].Text = $"Alternative {i + 1} (all of)";
            }
        }

        private void btnAddAlternative_Click(object? sender, EventArgs e)
        {
            TreeNode alternative = AddAlternativeNode();
            tvwPrerequisites.SelectedNode = alternative;
        }

        private void btnAddActivity_Click(object? sender, EventArgs e)
        {
            if (cbxActivity.SelectedItem is not Activity selected)
            {
                return;
            }

            // Add to the selected alternative (or the alternative of the selected activity), or create a new one
            TreeNode alternative = tvwPrerequisites.SelectedNode?.Parent
                ?? tvwPrerequisites.SelectedNode
                ?? AddAlternativeNode();

            if (alternative.Nodes.Cast<TreeNode>().Any(n => (int)n.Tag! == selected.Id))
            {
                return;
            }

            AddActivityNode(alternative, selected.Id);
            alternative.Expand();
            tvwPrerequisites.SelectedNode = alternative;
        }

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            TreeNode? node = tvwPrerequisites.SelectedNode;
            if (node is null)
            {
                return;
            }

            bool isAlternative = node.Parent is null;
            node.Remove();
            if (isAlternative)
            {
                RenumberAlternatives();
            }
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbxName.Text))
            {
                ShowInvalid("Name is required.");
                return;
            }

            dgvAttributes.EndEdit();
            List<AttributeValue>? attributeValues = ReadAttributeValues();
            if (attributeValues is null)
            {
                return;
            }

            if (activity is not null)
            {
                activity.Name = tbxName.Text.Trim();
                activity.Description = tbxDescription.Text;
                activity.Repeatable = cbxRepeatable.Checked;
                activity.Reward = new Reward
                {
                    Cash = (int)nudCash.Value,
                    AttributeValues = attributeValues,
                    TraitIds = clbTraits.CheckedItems.Cast<Trait>().Select(p => p.Id).ToList()
                };
                activity.Prerequisites = tvwPrerequisites.Nodes
                    .Cast<TreeNode>()
                    .Where(alternative => alternative.Nodes.Count > 0)
                    .Select(alternative => new Prerequisite
                    {
                        RequiredActivityIds = alternative.Nodes.Cast<TreeNode>().Select(n => (int)n.Tag!).ToList()
                    })
                    .ToList();
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
