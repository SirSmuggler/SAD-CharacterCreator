namespace SAD_Character_Creator
{
    // Read-only overview of all loaded activities and how they unlock each other via prerequisites
    internal class ActivityOverview : Form
    {
        private readonly Dictionary<int, Activity> activities;
        private readonly IReadOnlyDictionary<int, Attribute> attributes;
        private readonly IReadOnlyDictionary<int, Trait> traits;
        private readonly Func<Activity, IWin32Window, bool> editActivity;
        private readonly TreeView tvwTree = new();
        private readonly RichTextBox txtDetails = new();

        public ActivityOverview(Dictionary<int, Activity> activities, IReadOnlyDictionary<int, Attribute> attributes,
            IReadOnlyDictionary<int, Trait> traits, Func<Activity, IWin32Window, bool> editActivity)
        {
            this.activities = activities;
            this.attributes = attributes;
            this.traits = traits;
            this.editActivity = editActivity;

            Text = "Activity overview";
            ClientSize = new Size(900, 550);
            StartPosition = FormStartPosition.CenterParent;

            SplitContainer split = new() { Dock = DockStyle.Fill, SplitterDistance = 450 };

            tvwTree.Dock = DockStyle.Fill;
            tvwTree.HideSelection = false;
            tvwTree.AfterSelect += (_, e) => ShowDetails(e.Node?.Tag as Activity);
            tvwTree.NodeMouseDoubleClick += (_, e) =>
            {
                if (e.Node.Tag is Activity activity && editActivity(activity, this))
                {
                    RefreshTree();
                }
            };

            txtDetails.Dock = DockStyle.Fill;
            txtDetails.ReadOnly = true;
            txtDetails.BackColor = SystemColors.Control;
            txtDetails.ScrollBars = RichTextBoxScrollBars.Vertical;

            split.Panel1.Controls.Add(tvwTree);

            FlowLayoutPanel pnlButtons = new() { Dock = DockStyle.Top, AutoSize = true };
            Button btnExpandAll = new() { Text = "Expand all", AutoSize = true };
            Button btnCollapseAll = new() { Text = "Collapse all", AutoSize = true };
            btnExpandAll.Click += (_, _) => ExpandAll();
            btnCollapseAll.Click += (_, _) => tvwTree.CollapseAll();
            pnlButtons.Controls.Add(btnExpandAll);
            pnlButtons.Controls.Add(btnCollapseAll);
            Button btnRefresh = new() { Text = "Refresh", AutoSize = true };
            btnRefresh.Click += (_, _) => RefreshTree();
            pnlButtons.Controls.Add(btnRefresh);
            split.Panel1.Controls.Add(pnlButtons);
            split.Panel2.Controls.Add(txtDetails);
            Controls.Add(split);

            BuildTree();
        }

        private string NameOf(int id) =>
            activities.TryGetValue(id, out Activity? a) ? a.Name : $"<missing #{id}>";

        private IEnumerable<Activity> UnlockedBy(Activity activity) =>
            activities.Values
                .Where(a => a.Prerequisites.Any(p => p.RequiredActivityIds.Contains(activity.Id)))
                .OrderBy(a => a.Name);

        private void BuildTree()
        {
            tvwTree.BeginUpdate();
            tvwTree.Nodes.Clear();

            HashSet<int> reached = [];
            List<Activity> roots = activities.Values
                .Where(a => a.Prerequisites.Count == 0)
                .OrderBy(a => a.Name)
                .ToList();

            TreeNode rootNode = tvwTree.Nodes.Add("Available from start");
            foreach (Activity root in roots)
            {
                rootNode.Nodes.Add(CreateNode(root, null, [], reached));
            }

            // Activities whose prerequisites can never be met from a starting activity (cycles or missing ids)
            List<Activity> unreachable = activities.Values
                .Where(a => !reached.Contains(a.Id))
                .OrderBy(a => a.Name)
                .ToList();
            if (unreachable.Count > 0)
            {
                TreeNode unreachableNode = tvwTree.Nodes.Add($"Not reachable from start ({unreachable.Count})");
                foreach (Activity activity in unreachable)
                {
                    unreachableNode.Nodes.Add(new TreeNode(activity.Name) { Tag = activity });
                }
            }

            tvwTree.ExpandAll();
            if (tvwTree.Nodes.Count > 0)
            {
                tvwTree.Nodes[0].EnsureVisible();
            }
            tvwTree.EndUpdate();
        }

        private void RefreshTree()
        {
            int? selectedId = (tvwTree.SelectedNode?.Tag as Activity)?.Id;
            BuildTree();
            txtDetails.Clear();
            if (selectedId is int id)
            {
                TreeNode? match = FindNode(tvwTree.Nodes, id);
                if (match is not null)
                {
                    tvwTree.SelectedNode = match;
                    match.EnsureVisible();
                }
            }
        }

        private static TreeNode? FindNode(TreeNodeCollection nodes, int id)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Tag is Activity a && a.Id == id)
                {
                    return node;
                }
                TreeNode? found = FindNode(node.Nodes, id);
                if (found is not null)
                {
                    return found;
                }
            }
            return null;
        }

        private void ExpandAll()
        {
            tvwTree.BeginUpdate();
            tvwTree.ExpandAll();
            if (tvwTree.Nodes.Count > 0)
            {
                tvwTree.Nodes[0].EnsureVisible();
            }
            tvwTree.EndUpdate();
        }

        private TreeNode CreateNode(Activity activity, Activity? parent, HashSet<int> path, HashSet<int> reached)
        {
            reached.Add(activity.Id);
            string label = activity.Name;

            if (parent is not null)
            {
                // Show any other activities that must also be completed in the matching AND-group
                List<string> others = activity.Prerequisites
                    .Where(p => p.RequiredActivityIds.Contains(parent.Id))
                    .SelectMany(p => p.RequiredActivityIds.Where(id => id != parent.Id))
                    .Distinct()
                    .Select(NameOf)
                    .ToList();
                if (others.Count > 0)
                {
                    label += $"  (+ {string.Join(", ", others)})";
                }
                if (activity.Prerequisites.Count > 1)
                {
                    label += "  [alt. paths]";
                }
            }

            TreeNode node = new(label) { Tag = activity };

            if (!path.Add(activity.Id))
            {
                node.Text += "  [cycle]";
                return node;
            }

            foreach (Activity child in UnlockedBy(activity))
            {
                node.Nodes.Add(CreateNode(child, activity, path, reached));
            }

            path.Remove(activity.Id);
            return node;
        }

        private void ShowDetails(Activity? activity)
        {
            txtDetails.Clear();
            if (activity is null)
            {
                return;
            }

            using Font bold = new(txtDetails.Font, FontStyle.Bold);
            void Append(string text, Font? font = null)
            {
                txtDetails.SelectionStart = txtDetails.TextLength;
                txtDetails.SelectionFont = font ?? txtDetails.Font;
                txtDetails.AppendText(text);
            }

            string nl = Environment.NewLine;
            Append(activity.Name, bold);
            Append($" (#{activity.Id}){nl}");
            if (activity.Repeatable)
            {
                Append($"Repeatable{nl}");
            }
            if (!string.IsNullOrWhiteSpace(activity.Description))
            {
                Append($"{nl}{activity.Description}{nl}");
            }

            Append($"{nl}Prerequisites:{nl}", bold);
            if (activity.Prerequisites.Count == 0)
            {
                Append($"  None{nl}");
            }
            else
            {
                Append(string.Join($"  OR{nl}", activity.Prerequisites.Select(p =>
                    "  " + string.Join(" AND ", p.RequiredActivityIds.Select(NameOf)) + nl)));
            }

            Reward reward = activity.Reward;
            Append($"{nl}Rewards:{nl}", bold);
            List<string> rewardLines = [];
            if (reward.Cash != 0)
            {
                rewardLines.Add($"Cash: {reward.Cash}");
            }
            foreach (AttributeValue av in reward.AttributeValues)
            {
                string attrName = attributes.TryGetValue(av.AttributeId, out Attribute? attr) ? attr.Name : $"<missing #{av.AttributeId}>";
                string line = $"{attrName}: {(av.Value >= 0 ? "+" : "")}{av.Value}";
                if (av.Inclination is not null)
                {
                    line += $" ({av.Inclination})";
                }
                rewardLines.Add(line);
            }
            foreach (int traitId in reward.TraitIds)
            {
                rewardLines.Add("Trait: " + (traits.TryGetValue(traitId, out Trait? trait) ? trait.Name : $"<missing #{traitId}>"));
            }
            Append(rewardLines.Count == 0
                ? $"  None{nl}"
                : string.Concat(rewardLines.Select(l => $"  {l}{nl}")));

            List<Activity> unlocks = UnlockedBy(activity).ToList();
            Append($"{nl}Leads to:{nl}", bold);
            Append(unlocks.Count == 0
                ? $"  Nothing{nl}"
                : string.Concat(unlocks.Select(a => $"  {a.Name}{nl}")));

            txtDetails.SelectionStart = 0;
        }
    }
}
