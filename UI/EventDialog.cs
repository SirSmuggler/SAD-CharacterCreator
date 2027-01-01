namespace SAD_Character_Creator
{
    // Presents an event with one button per option. Options the team cannot afford are disabled
    internal class EventDialog : Form
    {
        public EventOption? SelectedOption { get; private set; }

        public EventDialog(GameEvent gameEvent, string description, string caption, Team team)
        {
            Text = caption;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ControlBox = false;
            ClientSize = new Size(460, 300);

            Label title = new()
            {
                Text = gameEvent.Name,
                Font = new Font(Font.FontFamily, 12f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 32,
                Padding = new Padding(8, 8, 8, 0)
            };
            Label classification = new()
            {
                Text = gameEvent.Classification.ToString(),
                ForeColor = gameEvent.Classification switch
                {
                    EventClassification.Positive => Color.DarkGreen,
                    EventClassification.Negative => Color.DarkRed,
                    _ => SystemColors.GrayText
                },
                Dock = DockStyle.Top,
                Height = 20,
                Padding = new Padding(8, 0, 8, 0)
            };
            TextBox text = new()
            {
                Text = description.ReplaceLineEndings(Environment.NewLine),
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = SystemColors.Control,
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Vertical,
                TabStop = false
            };
            Panel textPanel = new() { Dock = DockStyle.Fill, Padding = new Padding(8) };
            textPanel.Controls.Add(text);

            FlowLayoutPanel buttons = new()
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Padding = new Padding(8)
            };
            foreach (EventOption option in gameEvent.Options.AsEnumerable().Reverse())
            {
                Button button = new()
                {
                    Text = option.ToString(),
                    AutoSize = true,
                    MinimumSize = new Size(90, 30),
                    Enabled = EventEngine.CanAfford(option, team)
                };
                if (!button.Enabled)
                {
                    new ToolTip().SetToolTip(button, "The team cannot afford this.");
                }
                button.Click += (_, _) =>
                {
                    SelectedOption = option;
                    DialogResult = DialogResult.OK;
                    Close();
                };
                buttons.Controls.Add(button);
            }

            Controls.Add(textPanel);
            Controls.Add(buttons);
            Controls.Add(classification);
            Controls.Add(title);
        }
    }

    // A small dialog that forces the user to pick one of the given items
    internal class SelectionDialog<T> : Form where T : class
    {
        private readonly ListBox list = new() { Dock = DockStyle.Fill, IntegralHeight = false, FormattingEnabled = true };

        public T? SelectedItem => list.SelectedItem as T;

        public SelectionDialog(string caption, string prompt, IEnumerable<T> items, Func<T, string> display)
        {
            Text = caption;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ControlBox = false;
            ClientSize = new Size(320, 320);

            Label label = new() { Text = prompt, Dock = DockStyle.Top, Height = 48, Padding = new Padding(8) };
            list.Format += (_, e) => e.Value = e.ListItem is T item ? display(item) : "";
            list.DataSource = items.ToList();

            Button ok = new() { Text = "OK", Dock = DockStyle.Bottom, Height = 30 };
            ok.Click += (_, _) =>
            {
                if (SelectedItem is not null)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };
            list.DoubleClick += (_, _) => ok.PerformClick();

            Panel listPanel = new() { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 8, 8) };
            listPanel.Controls.Add(list);
            Controls.Add(listPanel);
            Controls.Add(ok);
            Controls.Add(label);
            AcceptButton = ok;
        }
    }

    // Runs a single event from start to finish: targets, choice, effects and a summary
    internal class EventRunner : IEventInteraction
    {
        private readonly IWin32Window owner;
        private readonly DataStore dataStore;
        private readonly EventEngine engine;
        private readonly Team team;

        public EventRunner(IWin32Window owner, DataStore dataStore, Team team)
        {
            this.owner = owner;
            this.dataStore = dataStore;
            this.team = team;
            engine = new EventEngine(dataStore);
        }

        public EventEngine Engine => engine;

        // The dialogs below are modal, so every interaction completes synchronously and the results can be read directly
        public void Run(GameEvent gameEvent, string caption, bool journey)
        {
            List<Character> targets = engine.ResolveTargets(gameEvent, team, this).GetAwaiter().GetResult();
            string description = EventEngine.FormatDescription(gameEvent, gameEvent.Target.Type == EventTargetType.Team ? [] : targets);

            EventOption option;
            using (EventDialog dialog = new(gameEvent, description, caption, team))
            {
                dialog.ShowDialog(owner);
                option = dialog.SelectedOption ?? gameEvent.Options[0];
            }

            List<string> log = engine.ApplyOption(gameEvent, option, team, targets, this).GetAwaiter().GetResult();
            EventEngine.Record(gameEvent, team, journey);
            if (log.Count > 0)
            {
                MessageBox.Show(owner, string.Join(Environment.NewLine, log), gameEvent.Name, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public ValueTask<Character> SelectMember(GameEvent gameEvent, IReadOnlyList<Character> candidates)
        {
            if (candidates.Count == 1)
                return ValueTask.FromResult(candidates[0]);
            using SelectionDialog<Character> dialog = new(gameEvent.Name, "Select a team member.", candidates, c => c.FullName);
            dialog.ShowDialog(owner);
            return ValueTask.FromResult(dialog.SelectedItem ?? candidates[0]);
        }

        public ValueTask<int> SelectAttribute(GameEvent gameEvent, Character member, EventEffect effect)
        {
            List<Attribute> attributes = dataStore.Attributes.Values.OrderBy(a => a.Name).ToList();
            string prompt = effect.Type == EventEffectType.SetInclination
                ? $"Select the attribute {member.FullName} becomes {effect.Inclination?.ToString().ToLowerInvariant() ?? "neutral"} towards."
                : $"Select the attribute that changes by {effect.Value:+0;-0;0} for {member.FullName}.";
            using SelectionDialog<Attribute> dialog = new(gameEvent.Name, prompt, attributes,
                a => $"{a.Name} ({member.GetAttribute(a.Id)}{FormatInclination(member, a.Id)})");
            dialog.ShowDialog(owner);
            return ValueTask.FromResult((dialog.SelectedItem ?? attributes[0]).Id);
        }

        public ValueTask<Food?> SelectFood(GameEvent gameEvent, Character member, IReadOnlyList<Food> foods)
        {
            using SelectionDialog<Food> dialog = new(gameEvent.Name, $"Select a new favorite food for {member.FullName}.", foods.ToList(), f => f.Name);
            dialog.ShowDialog(owner);
            return ValueTask.FromResult<Food?>(dialog.SelectedItem ?? foods[0]);
        }

        public ValueTask<RelaxationActivity?> SelectRelaxation(GameEvent gameEvent, Character member, IReadOnlyList<RelaxationActivity> activities)
        {
            using SelectionDialog<RelaxationActivity> dialog = new(gameEvent.Name, $"Select a new favorite relaxation for {member.FullName}.", activities.ToList(), r => r.Name);
            dialog.ShowDialog(owner);
            return ValueTask.FromResult<RelaxationActivity?>(dialog.SelectedItem ?? activities[0]);
        }

        private static string FormatInclination(Character member, int attributeId)
        {
            Inclination? inclination = member.AttributeValues.FirstOrDefault(v => v.AttributeId == attributeId)?.Inclination;
            return inclination is null ? "" : $", {inclination}";
        }

        public ValueTask OpenBlackMarket(GameEvent gameEvent, IReadOnlyList<Equipment> items, int markupPercent)
        {
            using EquipmentShop shop = EquipmentShop.CreateBlackMarket(team, dataStore.Equipment, items, gameEvent.Name, markupPercent);
            shop.ShowDialog(owner);
            return ValueTask.CompletedTask;
        }
    }
}
