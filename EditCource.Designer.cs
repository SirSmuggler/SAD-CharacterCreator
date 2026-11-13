namespace SAD_Character_Creator
{
    partial class EditCource
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tbxName = new TextBox();
            lblName = new Label();
            tbxDescription = new TextBox();
            lblDescription = new Label();
            lblPrerequisites = new Label();
            tvwPrerequisites = new TreeView();
            cbxCource = new ComboBox();
            btnAddAlternative = new Button();
            btnAddCource = new Button();
            btnRemove = new Button();
            btnOk = new Button();
            btnCancel = new Button();
            lblReward = new Label();
            lblCash = new Label();
            nudCash = new NumericUpDown();
            lblAttributes = new Label();
            dgvAttributes = new DataGridView();
            colAttribute = new DataGridViewComboBoxColumn();
            colValue = new DataGridViewTextBoxColumn();
            lblPerqs = new Label();
            clbPerqs = new CheckedListBox();
            ((System.ComponentModel.ISupportInitialize)nudCash).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAttributes).BeginInit();
            SuspendLayout();
            // 
            // tbxName
            // 
            tbxName.Location = new Point( 25, 57 );
            tbxName.Name = "tbxName";
            tbxName.Size = new Size( 343, 23 );
            tbxName.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point( 32, 23 );
            lblName.Name = "lblName";
            lblName.Size = new Size( 38, 15 );
            lblName.TabIndex = 1;
            lblName.Text = "Name";
            // 
            // tbxDescription
            // 
            tbxDescription.Location = new Point( 29, 159 );
            tbxDescription.Multiline = true;
            tbxDescription.ScrollBars = ScrollBars.Vertical;
            tbxDescription.Name = "tbxDescription";
            tbxDescription.Size = new Size( 343, 148 );
            tbxDescription.TabIndex = 2;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point( 32, 121 );
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size( 38, 15 );
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Description";
            // 
            // lblPrerequisites
            // 
            lblPrerequisites.AutoSize = true;
            lblPrerequisites.Location = new Point( 400, 34 );
            lblPrerequisites.Name = "lblPrerequisites";
            lblPrerequisites.Size = new Size( 74, 15 );
            lblPrerequisites.TabIndex = 4;
            lblPrerequisites.Text = "Prerequisites";
            // 
            // tvwPrerequisites
            // 
            tvwPrerequisites.HideSelection = false;
            tvwPrerequisites.Location = new Point( 400, 57 );
            tvwPrerequisites.Name = "tvwPrerequisites";
            tvwPrerequisites.Size = new Size( 380, 250 );
            tvwPrerequisites.TabIndex = 5;
            // 
            // cbxCource
            // 
            cbxCource.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxCource.Location = new Point( 400, 315 );
            cbxCource.Name = "cbxCource";
            cbxCource.Size = new Size( 380, 23 );
            cbxCource.TabIndex = 6;
            // 
            // btnAddAlternative
            // 
            btnAddAlternative.Location = new Point( 400, 345 );
            btnAddAlternative.Name = "btnAddAlternative";
            btnAddAlternative.Size = new Size( 120, 27 );
            btnAddAlternative.TabIndex = 7;
            btnAddAlternative.Text = "Add alternative";
            btnAddAlternative.Click += btnAddAlternative_Click;
            // 
            // btnAddCource
            // 
            btnAddCource.Location = new Point( 530, 345 );
            btnAddCource.Name = "btnAddCource";
            btnAddCource.Size = new Size( 120, 27 );
            btnAddCource.TabIndex = 8;
            btnAddCource.Text = "Add cource";
            btnAddCource.Click += btnAddCource_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point( 660, 345 );
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size( 120, 27 );
            btnRemove.TabIndex = 9;
            btnRemove.Text = "Remove";
            btnRemove.Click += btnRemove_Click;
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 600, 655 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 85, 27 );
            btnOk.TabIndex = 10;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 695, 655 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 85, 27 );
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            // 
            // lblReward
            // 
            lblReward.AutoSize = true;
            lblReward.Font = new Font( Font, FontStyle.Bold );
            lblReward.Location = new Point( 29, 390 );
            lblReward.Name = "lblReward";
            lblReward.TabIndex = 12;
            lblReward.Text = "Reward";
            // 
            // lblCash
            // 
            lblCash.AutoSize = true;
            lblCash.Location = new Point( 29, 420 );
            lblCash.Name = "lblCash";
            lblCash.TabIndex = 13;
            lblCash.Text = "Cash";
            // 
            // nudCash
            // 
            nudCash.Location = new Point( 100, 418 );
            nudCash.Maximum = new decimal( new int[] { int.MaxValue, 0, 0, 0 } );
            nudCash.Minimum = new decimal( new int[] { int.MinValue, 0, 0, int.MinValue } );
            nudCash.Name = "nudCash";
            nudCash.Size = new Size( 120, 23 );
            nudCash.TabIndex = 14;
            nudCash.ThousandsSeparator = true;
            // 
            // lblAttributes
            // 
            lblAttributes.AutoSize = true;
            lblAttributes.Location = new Point( 29, 455 );
            lblAttributes.Name = "lblAttributes";
            lblAttributes.TabIndex = 15;
            lblAttributes.Text = "Attributes";
            // 
            // dgvAttributes
            // 
            dgvAttributes.AllowUserToResizeRows = false;
            dgvAttributes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttributes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAttributes.Columns.AddRange( new DataGridViewColumn[] { colAttribute, colValue } );
            dgvAttributes.Location = new Point( 29, 475 );
            dgvAttributes.Name = "dgvAttributes";
            dgvAttributes.RowHeadersWidth = 25;
            dgvAttributes.Size = new Size( 343, 165 );
            dgvAttributes.TabIndex = 16;
            dgvAttributes.DataError += dgvAttributes_DataError;
            // 
            // colAttribute
            // 
            colAttribute.FillWeight = 70F;
            colAttribute.HeaderText = "Attribute";
            colAttribute.Name = "colAttribute";
            // 
            // colValue
            // 
            colValue.FillWeight = 30F;
            colValue.HeaderText = "Value";
            colValue.Name = "colValue";
            colValue.ValueType = typeof( int );
            // 
            // lblPerqs
            // 
            lblPerqs.AutoSize = true;
            lblPerqs.Location = new Point( 400, 390 );
            lblPerqs.Name = "lblPerqs";
            lblPerqs.TabIndex = 17;
            lblPerqs.Text = "Perqs";
            // 
            // clbPerqs
            // 
            clbPerqs.CheckOnClick = true;
            clbPerqs.FormattingEnabled = true;
            clbPerqs.Location = new Point( 400, 418 );
            clbPerqs.Name = "clbPerqs";
            clbPerqs.Size = new Size( 380, 220 );
            clbPerqs.TabIndex = 18;
            // 
            // EditCource
            // 
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size( 800, 700 );
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            Controls.Add( clbPerqs );
            Controls.Add( lblPerqs );
            Controls.Add( dgvAttributes );
            Controls.Add( lblAttributes );
            Controls.Add( nudCash );
            Controls.Add( lblCash );
            Controls.Add( lblReward );
            Controls.Add( btnCancel );
            Controls.Add( btnOk );
            Controls.Add( btnRemove );
            Controls.Add( btnAddCource );
            Controls.Add( btnAddAlternative );
            Controls.Add( cbxCource );
            Controls.Add( tvwPrerequisites );
            Controls.Add( lblPrerequisites );
            Controls.Add( lblDescription );
            Controls.Add( tbxDescription );
            Controls.Add( lblName );
            Controls.Add( tbxName );
            Name = "EditCource";
            Text = "EditCource";
            ((System.ComponentModel.ISupportInitialize)nudCash).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAttributes).EndInit();
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private TextBox tbxName;
        private Label lblName;
        private TextBox tbxDescription;
        private Label lblDescription;
        private Label lblPrerequisites;
        private TreeView tvwPrerequisites;
        private ComboBox cbxCource;
        private Button btnAddAlternative;
        private Button btnAddCource;
        private Button btnRemove;
        private Button btnOk;
        private Button btnCancel;
        private Label lblReward;
        private Label lblCash;
        private NumericUpDown nudCash;
        private Label lblAttributes;
        private DataGridView dgvAttributes;
        private DataGridViewComboBoxColumn colAttribute;
        private DataGridViewTextBoxColumn colValue;
        private Label lblPerqs;
        private CheckedListBox clbPerqs;
    }
}