using System.Text.RegularExpressions;

namespace SAD_Character_Creator
{
    // Asks for the name of the mod and the folder where the mod folder is created
    internal class ExportModDialog : Form
    {
        public const int MaxNameLength = 50;
        private static readonly Regex NamePattern = new("^[A-Za-z0-9_]+$");

        private readonly TextBox txtName = new() { MaxLength = MaxNameLength, Width = 360 };
        private readonly TextBox txtPath = new() { Width = 280 };

        public string ModName => txtName.Text.Trim();
        public string ParentPath => txtPath.Text.Trim();

        public ExportModDialog(string defaultName = "SAD_CC_CompanionMod")
        {
            Text = "Export to mod";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(10);

            txtName.Text = defaultName;

            Button btnBrowse = new() { Text = "Browse...", AutoSize = true };
            btnBrowse.Click += (_, _) =>
            {
                using FolderBrowserDialog dialog = new() { SelectedPath = ParentPath };
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    txtPath.Text = dialog.SelectedPath;
                }
            };

            Button btnOk = new() { Text = "Export", AutoSize = true };
            Button btnCancel = new() { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
            btnOk.Click += (_, _) =>
            {
                string? error = Validate(ModName, ParentPath);
                if (error is not null)
                {
                    MessageBox.Show(this, error, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
            };
            AcceptButton = btnOk;
            CancelButton = btnCancel;

            TableLayoutPanel layout = new() { AutoSize = true, ColumnCount = 2, Dock = DockStyle.Fill };
            layout.Controls.Add(new Label { Text = "Mod name:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            layout.Controls.Add(txtName, 1, 0);
            layout.Controls.Add(new Label { Text = $"Letters, digits and _ only, max {MaxNameLength} characters.", AutoSize = true }, 1, 1);
            layout.Controls.Add(new Label { Text = "Save in:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            FlowLayoutPanel pathPanel = new() { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            pathPanel.Controls.Add(txtPath);
            pathPanel.Controls.Add(btnBrowse);
            layout.Controls.Add(pathPanel, 1, 2);
            FlowLayoutPanel buttons = new() { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Anchor = AnchorStyles.Right };
            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnOk);
            layout.Controls.Add(buttons, 1, 3);
            Controls.Add(layout);
        }

        public static bool IsValidName(string name) =>
            name.Length is > 0 and <= MaxNameLength && NamePattern.IsMatch(name);

        private static string? Validate(string name, string path)
        {
            if (!IsValidName(name))
                return $"The mod name may only contain letters, digits and _ and be 1-{MaxNameLength} characters long.";
            if (path.Length == 0 || !Directory.Exists(path))
                return "Select an existing folder to save the mod in.";
            return null;
        }
    }
}
