namespace SAD_Character_Creator
{
    internal class BoardingDetails : Form
    {
        private readonly Character character;
        private readonly NumericUpDown nudHeight = new() { Minimum = 100, Maximum = 250, Value = 175, Location = new Point(120, 42), Size = new Size(80, 23), TabIndex = 0 };
        private readonly NumericUpDown nudWeight = new() { Minimum = 30, Maximum = 250, Value = 75, Location = new Point(120, 71), Size = new Size(80, 23), TabIndex = 1 };

        public BoardingDetails(Character character, string title)
        {
            this.character = character;

            if (character.Height > 0)
            {
                nudHeight.Value = Math.Clamp(character.Height, (int)nudHeight.Minimum, (int)nudHeight.Maximum);
            }
            if (character.Weight > 0)
            {
                nudWeight.Value = Math.Clamp(character.Weight, (int)nudWeight.Minimum, (int)nudWeight.Maximum);
            }

            Button btnOk = new() { Text = "OK", Location = new Point(126, 108), Size = new Size(75, 27), TabIndex = 2 };
            btnOk.Click += btnOk_Click;
            Button btnCancel = new() { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(207, 108), Size = new Size(75, 27), TabIndex = 3 };

            Controls.Add(new Label { Text = character.FullName, AutoSize = true, Location = new Point(12, 15), Font = new Font(Font, FontStyle.Bold) });
            Controls.Add(new Label { Text = "Height (cm)", AutoSize = true, Location = new Point(12, 45) });
            Controls.Add(nudHeight);
            Controls.Add(new Label { Text = "Weight (kg)", AutoSize = true, Location = new Point(12, 74) });
            Controls.Add(nudWeight);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);

            Text = title;
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            ClientSize = new Size(294, 147);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            character.Height = (int)nudHeight.Value;
            character.Weight = (int)nudWeight.Value;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
