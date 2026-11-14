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
            // lblMembers
            // 
            lblMembers.AutoSize = true;
            lblMembers.Location = new Point( 12, 15 );
            lblMembers.Name = "lblMembers";
            lblMembers.Text = "Number of members";
            // 
            // nudMembers
            // 
            nudMembers.Location = new Point( 150, 12 );
            nudMembers.Minimum = new decimal( new int[] { 1, 0, 0, 0 } );
            nudMembers.Maximum = new decimal( new int[] { 20, 0, 0, 0 } );
            nudMembers.Value = new decimal( new int[] { 3, 0, 0, 0 } );
            nudMembers.Name = "nudMembers";
            nudMembers.Size = new Size( 120, 23 );
            nudMembers.TabIndex = 0;
            // 
            // lblYears
            // 
            lblYears.AutoSize = true;
            lblYears.Location = new Point( 12, 44 );
            lblYears.Name = "lblYears";
            lblYears.Text = "Preparation years";
            // 
            // nudYears
            // 
            nudYears.Location = new Point( 150, 41 );
            nudYears.Minimum = new decimal( new int[] { 1, 0, 0, 0 } );
            nudYears.Maximum = new decimal( new int[] { 50, 0, 0, 0 } );
            nudYears.Value = new decimal( new int[] { 5, 0, 0, 0 } );
            nudYears.Name = "nudYears";
            nudYears.Size = new Size( 120, 23 );
            nudYears.TabIndex = 1;
            // 
            // lblTreasury
            // 
            lblTreasury.AutoSize = true;
            lblTreasury.Location = new Point( 12, 73 );
            lblTreasury.Name = "lblTreasury";
            lblTreasury.Text = "Starting treasury";
            // 
            // nudTreasury
            // 
            nudTreasury.Location = new Point( 150, 70 );
            nudTreasury.Maximum = new decimal( new int[] { 100000000, 0, 0, 0 } );
            nudTreasury.Value = new decimal( new int[] { 100000, 0, 0, 0 } );
            nudTreasury.Name = "nudTreasury";
            nudTreasury.Size = new Size( 120, 23 );
            nudTreasury.TabIndex = 2;
            nudTreasury.ThousandsSeparator = true;
            // 
            // btnOk
            // 
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point( 114, 108 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 3;
            btnOk.Text = "OK";
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 195, 108 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 75, 27 );
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            // 
            // NewTeam
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size( 284, 147 );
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
