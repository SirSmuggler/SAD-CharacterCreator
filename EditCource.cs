using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SAD_Character_Creator
{
    internal partial class EditCource : Form
    {
        private readonly Cource? cource;
        private readonly IReadOnlyDictionary<int, Cource> allCources = new Dictionary<int, Cource>();

        public EditCource()
        {
            InitializeComponent();
        }

        public EditCource(Cource cource, IReadOnlyDictionary<int, Cource> allCources,
            IReadOnlyDictionary<int, Attribute> attributes, IReadOnlyDictionary<int, Perq> perqs) : this()
        {
            this.cource = cource;
            this.allCources = allCources;

            Text = cource.Name;
            tbxName.Text = cource.Name;
            tbxDescription.Text = cource.Description;

            LoadReward(cource.Reward, attributes, perqs);

            cbxCource.DisplayMember = nameof(Cource.Name);
            cbxCource.DataSource = allCources.Values
                .Where(c => c.Id != cource.Id)
                .OrderBy(c => c.Name)
                .ToList();

            // Top level nodes are alternative paths (OR); their child nodes must all be completed (AND)
            tvwPrerequisites.BeginUpdate();
            foreach (Prerequisite prerequisite in cource.Prerequisites)
            {
                TreeNode alternative = AddAlternativeNode();
                foreach (int id in prerequisite.RequiredCourceIds)
                {
                    AddCourceNode(alternative, id);
                }
            }
            tvwPrerequisites.ExpandAll();
            tvwPrerequisites.EndUpdate();
        }

        private void LoadReward(Reward reward, IReadOnlyDictionary<int, Attribute> attributes, IReadOnlyDictionary<int, Perq> perqs)
        {
            nudCash.Value = reward.Cash;

            colAttribute.DisplayMember = nameof(Attribute.Name);
            colAttribute.ValueMember = nameof(Attribute.Id);
            colAttribute.ValueType = typeof(int);
            colAttribute.DataSource = attributes.Values.OrderBy(a => a.Name).ToList();
            foreach (AttributeValue attributeValue in reward.AttributeValues)
            {
                dgvAttributes.Rows.Add(attributeValue.AttributeId, attributeValue.Value);
            }

            clbPerqs.DisplayMember = nameof(Perq.Name);
            foreach (Perq perq in perqs.Values.OrderBy(p => p.Name))
            {
                clbPerqs.Items.Add(perq, reward.PerqIds.Contains(perq.Id));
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
                    ShowInvalid("Every attribute reward row must have a whole number value.");
                    return null;
                }

                if (result.Any(a => a.AttributeId == attributeId))
                {
                    ShowInvalid("The same attribute is listed more than once in the reward.");
                    return null;
                }

                result.Add(new AttributeValue { AttributeId = attributeId, Value = value });
            }
            return result;
        }

        private void ShowInvalid(string message)
        {
            MessageBox.Show(this, message, "Invalid cource", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void AddCourceNode(TreeNode alternative, int id)
        {
            string name = allCources.TryGetValue(id, out Cource? required) ? required.Name : $"<unknown #{id}>";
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

        private void btnAddCource_Click(object? sender, EventArgs e)
        {
            if (cbxCource.SelectedItem is not Cource selected)
            {
                return;
            }

            // Add to the selected alternative (or the alternative of the selected cource), or create a new one
            TreeNode alternative = tvwPrerequisites.SelectedNode?.Parent
                ?? tvwPrerequisites.SelectedNode
                ?? AddAlternativeNode();

            if (alternative.Nodes.Cast<TreeNode>().Any(n => (int)n.Tag! == selected.Id))
            {
                return;
            }

            AddCourceNode(alternative, selected.Id);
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

            if (cource is not null)
            {
                cource.Name = tbxName.Text.Trim();
                cource.Description = tbxDescription.Text;
                cource.Reward = new Reward
                {
                    Cash = (int)nudCash.Value,
                    AttributeValues = attributeValues,
                    PerqIds = clbPerqs.CheckedItems.Cast<Perq>().Select(p => p.Id).ToList()
                };
                cource.Prerequisites = tvwPrerequisites.Nodes
                    .Cast<TreeNode>()
                    .Where(alternative => alternative.Nodes.Count > 0)
                    .Select(alternative => new Prerequisite
                    {
                        RequiredCourceIds = alternative.Nodes.Cast<TreeNode>().Select(n => (int)n.Tag!).ToList()
                    })
                    .ToList();
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
