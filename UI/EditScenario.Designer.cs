namespace SAD_Character_Creator
{
    partial class EditScenario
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
            lblId = new Label();
            tbxId = new TextBox();
            lblName = new Label();
            tbxName = new TextBox();
            lblDescription = new Label();
            tbxDescription = new TextBox();
            lblMembers = new Label();
            nudMembers = new NumericUpDown();
            lblYears = new Label();
            nudYears = new NumericUpDown();
            lblTreasury = new Label();
            nudTreasury = new NumericUpDown();
            lblJourneyPositive = new Label();
            nudJourneyPositive = new NumericUpDown();
            lblJourneyNeutral = new Label();
            nudJourneyNeutral = new NumericUpDown();
            lblJourneyNegative = new Label();
            nudJourneyNegative = new NumericUpDown();
            lblShopHint = new Label();
            tbxShopHint = new TextBox();
            lblLootIdPrefix = new Label();
            tbxLootIdPrefix = new TextBox();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudMembers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYears).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTreasury).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudJourneyPositive).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudJourneyNeutral).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudJourneyNegative).BeginInit();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point( 12, 15 );
            lblId.Name = "lblId";
            lblId.Text = "Id";
            // 
            // tbxId
            // 
            tbxId.Location = new Point( 130, 12 );
            tbxId.Name = "tbxId";
            tbxId.Size = new Size( 392, 23 );
            tbxId.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point( 12, 44 );
            lblName.Name = "lblName";
            lblName.Text = "Name";
            // 
            // tbxName
            // 
            tbxName.Location = new Point( 130, 41 );
            tbxName.Name = "tbxName";
            tbxName.Size = new Size( 392, 23 );
            tbxName.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point( 12, 73 );
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Description";
            // 
            // tbxDescription
            // 
            tbxDescription.AcceptsReturn = true;
            tbxDescription.Location = new Point( 130, 70 );
            tbxDescription.Multiline = true;
            tbxDescription.Name = "tbxDescription";
            tbxDescription.ScrollBars = ScrollBars.Vertical;
            tbxDescription.Size = new Size( 392, 150 );
            tbxDescription.TabIndex = 2;
            // 
            // lblMembers
            // 
            lblMembers.AutoSize = true;
            lblMembers.Location = new Point( 12, 231 );
            lblMembers.Name = "lblMembers";
            lblMembers.Text = "Default members";
            // 
            // nudMembers
            // 
            nudMembers.Location = new Point( 130, 228 );
            nudMembers.Minimum = new decimal( new int[] { 1, 0, 0, 0 } );
            nudMembers.Maximum = new decimal( new int[] { 20, 0, 0, 0 } );
            nudMembers.Name = "nudMembers";
            nudMembers.Size = new Size( 120, 23 );
            nudMembers.TabIndex = 3;
            // 
            // lblYears
            // 
            lblYears.AutoSize = true;
            lblYears.Location = new Point( 12, 260 );
            lblYears.Name = "lblYears";
            lblYears.Text = "Default years";
            // 
            // nudYears
            // 
            nudYears.Location = new Point( 130, 257 );
            nudYears.Minimum = new decimal( new int[] { 1, 0, 0, 0 } );
            nudYears.Maximum = new decimal( new int[] { 50, 0, 0, 0 } );
            nudYears.Name = "nudYears";
            nudYears.Size = new Size( 120, 23 );
            nudYears.TabIndex = 4;
            // 
            // lblTreasury
            // 
            lblTreasury.AutoSize = true;
            lblTreasury.Location = new Point( 12, 289 );
            lblTreasury.Name = "lblTreasury";
            lblTreasury.Text = "Default treasury";
            // 
            // nudTreasury
            // 
            nudTreasury.Location = new Point( 130, 286 );
            nudTreasury.Maximum = new decimal( new int[] { 100000000, 0, 0, 0 } );
            nudTreasury.Name = "nudTreasury";
            nudTreasury.Size = new Size( 120, 23 );
            nudTreasury.TabIndex = 5;
            nudTreasury.ThousandsSeparator = true;
            // 
            // lblJourneyPositive
            // 
            lblJourneyPositive.AutoSize = true;
            lblJourneyPositive.Location = new Point( 270, 231 );
            lblJourneyPositive.Name = "lblJourneyPositive";
            lblJourneyPositive.Text = "Journey positive events";
            // 
            // nudJourneyPositive
            // 
            nudJourneyPositive.Location = new Point( 442, 228 );
            nudJourneyPositive.Maximum = new decimal( new int[] { 100, 0, 0, 0 } );
            nudJourneyPositive.Name = "nudJourneyPositive";
            nudJourneyPositive.Size = new Size( 80, 23 );
            nudJourneyPositive.TabIndex = 10;
            // 
            // lblJourneyNeutral
            // 
            lblJourneyNeutral.AutoSize = true;
            lblJourneyNeutral.Location = new Point( 270, 260 );
            lblJourneyNeutral.Name = "lblJourneyNeutral";
            lblJourneyNeutral.Text = "Journey neutral events";
            // 
            // nudJourneyNeutral
            // 
            nudJourneyNeutral.Location = new Point( 442, 257 );
            nudJourneyNeutral.Maximum = new decimal( new int[] { 100, 0, 0, 0 } );
            nudJourneyNeutral.Name = "nudJourneyNeutral";
            nudJourneyNeutral.Size = new Size( 80, 23 );
            nudJourneyNeutral.TabIndex = 11;
            // 
            // lblJourneyNegative
            // 
            lblJourneyNegative.AutoSize = true;
            lblJourneyNegative.Location = new Point( 270, 289 );
            lblJourneyNegative.Name = "lblJourneyNegative";
            lblJourneyNegative.Text = "Journey negative events";
            // 
            // nudJourneyNegative
            // 
            nudJourneyNegative.Location = new Point( 442, 286 );
            nudJourneyNegative.Maximum = new decimal( new int[] { 100, 0, 0, 0 } );
            nudJourneyNegative.Name = "nudJourneyNegative";
            nudJourneyNegative.Size = new Size( 80, 23 );
            nudJourneyNegative.TabIndex = 12;
            // 
            // lblShopHint
            // 
            lblShopHint.AutoSize = true;
            lblShopHint.Location = new Point( 12, 318 );
            lblShopHint.Name = "lblShopHint";
            lblShopHint.Text = "Shop hint";
            // 
            // tbxShopHint
            // 
            tbxShopHint.AcceptsReturn = true;
            tbxShopHint.Location = new Point( 130, 315 );
            tbxShopHint.Multiline = true;
            tbxShopHint.Name = "tbxShopHint";
            tbxShopHint.ScrollBars = ScrollBars.Vertical;
            tbxShopHint.Size = new Size( 392, 90 );
            tbxShopHint.TabIndex = 6;
            // 
            // lblLootIdPrefix
            // 
            lblLootIdPrefix.AutoSize = true;
            lblLootIdPrefix.Location = new Point( 12, 416 );
            lblLootIdPrefix.Name = "lblLootIdPrefix";
            lblLootIdPrefix.Text = "Loot id prefix";
            // 
            // tbxLootIdPrefix
            // 
            tbxLootIdPrefix.Location = new Point( 130, 413 );
            tbxLootIdPrefix.Name = "tbxLootIdPrefix";
            tbxLootIdPrefix.PlaceholderText = "e.g. Trading_StartingLoot";
            tbxLootIdPrefix.Size = new Size( 392, 23 );
            tbxLootIdPrefix.TabIndex = 7;
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 366, 450 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 8;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 447, 450 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 75, 27 );
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            // 
            // EditScenario
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size( 534, 489 );
            Controls.Add( lblId );
            Controls.Add( tbxId );
            Controls.Add( lblName );
            Controls.Add( tbxName );
            Controls.Add( lblDescription );
            Controls.Add( tbxDescription );
            Controls.Add( lblMembers );
            Controls.Add( nudMembers );
            Controls.Add( lblYears );
            Controls.Add( nudYears );
            Controls.Add( lblTreasury );
            Controls.Add( nudTreasury );
            Controls.Add( lblJourneyPositive );
            Controls.Add( nudJourneyPositive );
            Controls.Add( lblJourneyNeutral );
            Controls.Add( nudJourneyNeutral );
            Controls.Add( lblJourneyNegative );
            Controls.Add( nudJourneyNegative );
            Controls.Add( lblShopHint );
            Controls.Add( tbxShopHint );
            Controls.Add( lblLootIdPrefix );
            Controls.Add( tbxLootIdPrefix );
            Controls.Add( btnOk );
            Controls.Add( btnCancel );
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditScenario";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit scenario";
            ((System.ComponentModel.ISupportInitialize)nudMembers).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYears).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTreasury).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudJourneyPositive).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudJourneyNeutral).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudJourneyNegative).EndInit();
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private Label lblId;
        private TextBox tbxId;
        private Label lblName;
        private TextBox tbxName;
        private Label lblDescription;
        private TextBox tbxDescription;
        private Label lblMembers;
        private NumericUpDown nudMembers;
        private Label lblYears;
        private NumericUpDown nudYears;
        private Label lblTreasury;
        private NumericUpDown nudTreasury;
        private Label lblJourneyPositive;
        private NumericUpDown nudJourneyPositive;
        private Label lblJourneyNeutral;
        private NumericUpDown nudJourneyNeutral;
        private Label lblJourneyNegative;
        private NumericUpDown nudJourneyNegative;
        private Label lblShopHint;
        private TextBox tbxShopHint;
        private Label lblLootIdPrefix;
        private TextBox tbxLootIdPrefix;
        private Button btnOk;
        private Button btnCancel;
    }
}
