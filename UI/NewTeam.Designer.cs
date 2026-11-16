namespace SAD_Character_Creator
{
    partial class NewTeam
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose( bool disposing )
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblScenario = new Label();
            cbxScenario = new ComboBox();
            tbxScenarioDescription = new TextBox();
            lblDifficulty = new Label();
            cbxDifficulty = new ComboBox();
            lblMembers = new Label();
            nudMembers = new NumericUpDown();
            lblYears = new Label();
            nudYears = new NumericUpDown();
            lblTreasury = new Label();
            nudTreasury = new NumericUpDown();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudMembers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYears).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTreasury).BeginInit();
            SuspendLayout();
            // 
            // lblScenario
            // 
            lblScenario.AutoSize = true;
            lblScenario.Location = new Point( 12, 15 );
            lblScenario.Name = "lblScenario";
            lblScenario.Text = "Scenario";
            // 
            // cbxScenario
            // 
            cbxScenario.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxScenario.Location = new Point( 150, 12 );
            cbxScenario.Name = "cbxScenario";
            cbxScenario.Size = new Size( 272, 23 );
            cbxScenario.TabIndex = 0;
            // 
            // tbxScenarioDescription
            // 
            tbxScenarioDescription.Location = new Point( 12, 41 );
            tbxScenarioDescription.Multiline = true;
            tbxScenarioDescription.Name = "tbxScenarioDescription";
            tbxScenarioDescription.ReadOnly = true;
            tbxScenarioDescription.ScrollBars = ScrollBars.Vertical;
            tbxScenarioDescription.Size = new Size( 410, 120 );
            tbxScenarioDescription.TabStop = false;
            // 
            // lblDifficulty
            // 
            lblDifficulty.AutoSize = true;
            lblDifficulty.Location = new Point( 12, 172 );
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Text = "Difficulty";
            // 
            // cbxDifficulty
            // 
            cbxDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxDifficulty.Location = new Point( 150, 169 );
            cbxDifficulty.Name = "cbxDifficulty";
            cbxDifficulty.Size = new Size( 120, 23 );
            cbxDifficulty.TabIndex = 1;
            // 
            // lblMembers
            // 
            lblMembers.AutoSize = true;
            lblMembers.Location = new Point( 12, 204 );
            lblMembers.Name = "lblMembers";
            lblMembers.Text = "Number of members";
            // 
            // nudMembers
            // 
            nudMembers.Location = new Point( 150, 201 );
            nudMembers.Minimum = new decimal( new int[] { 1, 0, 0, 0 } );
            nudMembers.Maximum = new decimal( new int[] { 20, 0, 0, 0 } );
            nudMembers.Value = new decimal( new int[] { 3, 0, 0, 0 } );
            nudMembers.Name = "nudMembers";
            nudMembers.Size = new Size( 120, 23 );
            nudMembers.TabIndex = 2;
            // 
            // lblYears
            // 
            lblYears.AutoSize = true;
            lblYears.Location = new Point( 12, 233 );
            lblYears.Name = "lblYears";
            lblYears.Text = "Preparation years";
            // 
            // nudYears
            // 
            nudYears.Location = new Point( 150, 230 );
            nudYears.Minimum = new decimal( new int[] { 1, 0, 0, 0 } );
            nudYears.Maximum = new decimal( new int[] { 50, 0, 0, 0 } );
            nudYears.Value = new decimal( new int[] { 5, 0, 0, 0 } );
            nudYears.Name = "nudYears";
            nudYears.Size = new Size( 120, 23 );
            nudYears.TabIndex = 3;
            // 
            // lblTreasury
            // 
            lblTreasury.AutoSize = true;
            lblTreasury.Location = new Point( 12, 262 );
            lblTreasury.Name = "lblTreasury";
            lblTreasury.Text = "Starting treasury";
            // 
            // nudTreasury
            // 
            nudTreasury.Location = new Point( 150, 259 );
            nudTreasury.Maximum = new decimal( new int[] { 100000000, 0, 0, 0 } );
            nudTreasury.Value = new decimal( new int[] { 100000, 0, 0, 0 } );
            nudTreasury.Name = "nudTreasury";
            nudTreasury.Size = new Size( 120, 23 );
            nudTreasury.TabIndex = 4;
            nudTreasury.ThousandsSeparator = true;
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 266, 297 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 5;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 347, 297 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 75, 27 );
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            // 
            // NewTeam
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size( 434, 336 );
            Controls.Add( lblScenario );
            Controls.Add( cbxScenario );
            Controls.Add( tbxScenarioDescription );
            Controls.Add( lblDifficulty );
            Controls.Add( cbxDifficulty );
            Controls.Add( lblMembers );
            Controls.Add( nudMembers );
            Controls.Add( lblYears );
            Controls.Add( nudYears );
            Controls.Add( lblTreasury );
            Controls.Add( nudTreasury );
            Controls.Add( btnOk );
            Controls.Add( btnCancel );
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NewTeam";
            StartPosition = FormStartPosition.CenterParent;
            Text = "New team";
            ((System.ComponentModel.ISupportInitialize)nudMembers).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYears).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTreasury).EndInit();
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private Label lblScenario;
        private ComboBox cbxScenario;
        private TextBox tbxScenarioDescription;
        private Label lblDifficulty;
        private ComboBox cbxDifficulty;
        private Label lblMembers;
        private NumericUpDown nudMembers;
        private Label lblYears;
        private NumericUpDown nudYears;
        private Label lblTreasury;
        private NumericUpDown nudTreasury;
        private Button btnOk;
        private Button btnCancel;
    }
}
