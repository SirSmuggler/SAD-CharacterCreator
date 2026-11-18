namespace SAD_Character_Creator
{
    partial class EditDifficulty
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
            lblMultiplier = new Label();
            nudMultiplier = new NumericUpDown();
            lblPositive = new Label();
            nudPositive = new NumericUpDown();
            lblNeutral = new Label();
            nudNeutral = new NumericUpDown();
            lblNegative = new Label();
            nudNegative = new NumericUpDown();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudMultiplier).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPositive).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNeutral).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNegative).BeginInit();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point( 12, 15 );
            lblId.Name = "lblId";
            lblId.Text = "Game id";
            // 
            // tbxId
            // 
            tbxId.Location = new Point( 130, 12 );
            tbxId.Name = "tbxId";
            tbxId.Size = new Size( 192, 23 );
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
            tbxName.Size = new Size( 192, 23 );
            tbxName.TabIndex = 1;
            // 
            // lblMultiplier
            // 
            lblMultiplier.AutoSize = true;
            lblMultiplier.Location = new Point( 12, 73 );
            lblMultiplier.Name = "lblMultiplier";
            lblMultiplier.Text = "Treasury multiplier";
            // 
            // nudMultiplier
            // 
            nudMultiplier.DecimalPlaces = 2;
            nudMultiplier.Increment = new decimal( new int[] { 5, 0, 0, 131072 } );
            nudMultiplier.Location = new Point( 130, 70 );
            nudMultiplier.Maximum = new decimal( new int[] { 10, 0, 0, 0 } );
            nudMultiplier.Name = "nudMultiplier";
            nudMultiplier.Size = new Size( 80, 23 );
            nudMultiplier.TabIndex = 2;
            // 
            // lblPositive
            // 
            lblPositive.AutoSize = true;
            lblPositive.Location = new Point( 12, 102 );
            lblPositive.Name = "lblPositive";
            lblPositive.Text = "Positive events %";
            // 
            // nudPositive
            // 
            nudPositive.Location = new Point( 130, 99 );
            nudPositive.Maximum = new decimal( new int[] { 500, 0, 0, 0 } );
            nudPositive.Minimum = new decimal( new int[] { 100, 0, 0, int.MinValue } );
            nudPositive.Name = "nudPositive";
            nudPositive.Size = new Size( 80, 23 );
            nudPositive.TabIndex = 3;
            // 
            // lblNeutral
            // 
            lblNeutral.AutoSize = true;
            lblNeutral.Location = new Point( 12, 131 );
            lblNeutral.Name = "lblNeutral";
            lblNeutral.Text = "Neutral events %";
            // 
            // nudNeutral
            // 
            nudNeutral.Location = new Point( 130, 128 );
            nudNeutral.Maximum = new decimal( new int[] { 500, 0, 0, 0 } );
            nudNeutral.Minimum = new decimal( new int[] { 100, 0, 0, int.MinValue } );
            nudNeutral.Name = "nudNeutral";
            nudNeutral.Size = new Size( 80, 23 );
            nudNeutral.TabIndex = 4;
            // 
            // lblNegative
            // 
            lblNegative.AutoSize = true;
            lblNegative.Location = new Point( 12, 160 );
            lblNegative.Name = "lblNegative";
            lblNegative.Text = "Negative events %";
            // 
            // nudNegative
            // 
            nudNegative.Location = new Point( 130, 157 );
            nudNegative.Maximum = new decimal( new int[] { 500, 0, 0, 0 } );
            nudNegative.Minimum = new decimal( new int[] { 100, 0, 0, int.MinValue } );
            nudNegative.Name = "nudNegative";
            nudNegative.Size = new Size( 80, 23 );
            nudNegative.TabIndex = 5;
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 166, 195 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 6;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 247, 195 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 75, 27 );
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            // 
            // EditDifficulty
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size( 334, 234 );
            Controls.Add( lblId );
            Controls.Add( tbxId );
            Controls.Add( lblName );
            Controls.Add( tbxName );
            Controls.Add( lblMultiplier );
            Controls.Add( nudMultiplier );
            Controls.Add( lblPositive );
            Controls.Add( nudPositive );
            Controls.Add( lblNeutral );
            Controls.Add( nudNeutral );
            Controls.Add( lblNegative );
            Controls.Add( nudNegative );
            Controls.Add( btnOk );
            Controls.Add( btnCancel );
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditDifficulty";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit difficulty";
            ((System.ComponentModel.ISupportInitialize)nudMultiplier).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPositive).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNeutral).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNegative).EndInit();
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private Label lblId;
        private TextBox tbxId;
        private Label lblName;
        private TextBox tbxName;
        private Label lblMultiplier;
        private NumericUpDown nudMultiplier;
        private Label lblPositive;
        private NumericUpDown nudPositive;
        private Label lblNeutral;
        private NumericUpDown nudNeutral;
        private Label lblNegative;
        private NumericUpDown nudNegative;
        private Button btnOk;
        private Button btnCancel;
    }
}
