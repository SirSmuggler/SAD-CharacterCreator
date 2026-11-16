namespace SAD_Character_Creator
{
    partial class EditEquipment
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
            lblCost = new Label();
            nudCost = new NumericUpDown();
            lblCategory = new Label();
            cbxCategory = new ComboBox();
            lblMultiplier = new Label();
            nudMultiplier = new NumericUpDown();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudCost).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMultiplier).BeginInit();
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
            tbxId.Location = new Point( 100, 12 );
            tbxId.Name = "tbxId";
            tbxId.Size = new Size( 272, 23 );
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
            tbxName.Location = new Point( 100, 41 );
            tbxName.Name = "tbxName";
            tbxName.Size = new Size( 272, 23 );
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
            tbxDescription.Location = new Point( 100, 70 );
            tbxDescription.AcceptsReturn = true;
            tbxDescription.Multiline = true;
            tbxDescription.Name = "tbxDescription";
            tbxDescription.ScrollBars = ScrollBars.Vertical;
            tbxDescription.Size = new Size( 272, 90 );
            tbxDescription.TabIndex = 2;
            // 
            // lblCost
            // 
            lblCost.AutoSize = true;
            lblCost.Location = new Point( 12, 171 );
            lblCost.Name = "lblCost";
            lblCost.Text = "Cost";
            // 
            // nudCost
            // 
            nudCost.Location = new Point( 100, 169 );
            nudCost.Maximum = new decimal( new int[] { 100000000, 0, 0, 0 } );
            nudCost.Name = "nudCost";
            nudCost.Size = new Size( 120, 23 );
            nudCost.TabIndex = 3;
            nudCost.ThousandsSeparator = true;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point( 12, 201 );
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Category";
            // 
            // cbxCategory
            // 
            cbxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxCategory.Location = new Point( 100, 198 );
            cbxCategory.Name = "cbxCategory";
            cbxCategory.Size = new Size( 120, 23 );
            cbxCategory.TabIndex = 4;
            // 
            // lblMultiplier
            // 
            lblMultiplier.AutoSize = true;
            lblMultiplier.Location = new Point( 12, 230 );
            lblMultiplier.Name = "lblMultiplier";
            lblMultiplier.Text = "Multiplier";
            // 
            // nudMultiplier
            // 
            nudMultiplier.Location = new Point( 100, 227 );
            nudMultiplier.Maximum = new decimal( new int[] { 1000000, 0, 0, 0 } );
            nudMultiplier.Name = "nudMultiplier";
            nudMultiplier.Size = new Size( 120, 23 );
            nudMultiplier.TabIndex = 5;
            nudMultiplier.ThousandsSeparator = true;
            toolTip = new ToolTip();
            toolTip.SetToolTip( nudMultiplier, "Amount per unit in the game's loot tables. 0 exports each unit as a separate entry." );
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 216, 265 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 6;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 297, 265 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 75, 27 );
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            // 
            // EditEquipment
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size( 384, 304 );
            Controls.Add( lblId );
            Controls.Add( tbxId );
            Controls.Add( lblName );
            Controls.Add( tbxName );
            Controls.Add( lblDescription );
            Controls.Add( tbxDescription );
            Controls.Add( lblCost );
            Controls.Add( nudCost );
            Controls.Add( lblCategory );
            Controls.Add( cbxCategory );
            Controls.Add( lblMultiplier );
            Controls.Add( nudMultiplier );
            Controls.Add( btnOk );
            Controls.Add( btnCancel );
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditEquipment";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit equipment";
            ((System.ComponentModel.ISupportInitialize)nudCost).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMultiplier).EndInit();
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
        private Label lblCost;
        private NumericUpDown nudCost;
        private Label lblCategory;
        private ComboBox cbxCategory;
        private Label lblMultiplier;
        private NumericUpDown nudMultiplier;
        private ToolTip toolTip;
        private Button btnOk;
        private Button btnCancel;
    }
}
