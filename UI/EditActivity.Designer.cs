namespace SAD_Character_Creator
{
    partial class EditActivity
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
            cbxRepeatable = new CheckBox();
            lblDescription = new Label();
            lblPrerequisites = new Label();
            tvwPrerequisites = new TreeView();
            cbxActivity = new ComboBox();
            btnAddAlternative = new Button();
            btnAddActivity = new Button();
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
            colInclination = new DataGridViewComboBoxColumn();
            lblTraits = new Label();
            clbTraits = new TintedCheckedListBox();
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
            lblName.Font = new Font( Font, FontStyle.Bold );
            lblName.Text = "Name";
            // 
            // tbxDescription
            // 
            tbxDescription.Location = new Point( 29, 159 );
            tbxDescription.AcceptsReturn = true;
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
            lblDescription.Font = new Font( Font, FontStyle.Bold );
            lblDescription.Text = "Description";
            // 
            // lblPrerequisites
            // 
            lblPrerequisites.AutoSize = true;
            lblPrerequisites.Location = new Point( 400, 34 );
            lblPrerequisites.Name = "lblPrerequisites";
            lblPrerequisites.Size = new Size( 74, 15 );
            lblPrerequisites.TabIndex = 4;
            lblPrerequisites.Font = new Font( Font, FontStyle.Bold );
            lblPrerequisites.Text = "Prerequisites";
            // 
            // tvwPrerequisites
            // 
            tvwPrerequisites.HideSelection = false;
            tvwPrerequisites.Location = new Point( 400, 57 );
            tvwPrerequisites.Name = "tvwPrerequisites";
            tvwPrerequisites.Size = new Size( 380, 150 );
            tvwPrerequisites.TabIndex = 5;
            // 
            // cbxActivity
            // 
            cbxActivity.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxActivity.Location = new Point( 400, 215 );
            cbxActivity.Name = "cbxActivity";
            cbxActivity.Size = new Size( 380, 23 );
            cbxActivity.TabIndex = 6;
            // 
            // btnAddAlternative
            // 
            btnAddAlternative.Location = new Point( 400, 245 );
            btnAddAlternative.Name = "btnAddAlternative";
            btnAddAlternative.Size = new Size( 120, 27 );
            btnAddAlternative.TabIndex = 7;
            btnAddAlternative.Text = "Add alternative";
            btnAddAlternative.Click += btnAddAlternative_Click;
            // 
            // btnAddActivity
            // 
            btnAddActivity.Location = new Point( 530, 245 );
            btnAddActivity.Name = "btnAddActivity";
            btnAddActivity.Size = new Size( 120, 27 );
            btnAddActivity.TabIndex = 8;
            btnAddActivity.Text = "Add activity";
            btnAddActivity.Click += btnAddActivity_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point( 660, 245 );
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
            lblCash.Font = new Font( Font, FontStyle.Bold );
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
            lblAttributes.Font = new Font( Font, FontStyle.Bold );
            lblAttributes.Text = "Attributes";
            // 
            // dgvAttributes
            // 
            dgvAttributes.AllowUserToResizeRows = false;
            dgvAttributes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttributes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAttributes.Columns.AddRange( new DataGridViewColumn[] { colAttribute, colValue, colInclination } );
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
            // colInclination
            // 
            colInclination.FillWeight = 40F;
            colInclination.HeaderText = "Inclination";
            colInclination.Name = "colInclination";
            colInclination.Items.AddRange( new object[] { "", "Interested", "Indifferent" } );
            // 
            // lblTraits
            // 
            lblTraits.AutoSize = true;
            lblTraits.Location = new Point( 400, 290 );
            lblTraits.Name = "lblTraits";
            lblTraits.TabIndex = 17;
            lblTraits.Font = new Font( Font, FontStyle.Bold );
            lblTraits.Text = "Traits";
            // 
            // clbTraits
            // 
            clbTraits.CheckOnClick = true;
            clbTraits.FormattingEnabled = true;
            clbTraits.Location = new Point( 400, 318 );
            clbTraits.Name = "clbTraits";
            clbTraits.Size = new Size( 380, 320 );
            clbTraits.TabIndex = 18;
            // 
            // cbxRepeatable
            // 
            cbxRepeatable.AutoSize = true;
            cbxRepeatable.Location = new Point( 29, 318 );
            cbxRepeatable.Name = "cbxRepeatable";
            cbxRepeatable.Size = new Size( 84, 19 );
            cbxRepeatable.TabIndex = 19;
            cbxRepeatable.Text = "Repeatable";
            cbxRepeatable.UseVisualStyleBackColor = true;
            // 
            // EditActivity
            // 
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size( 800, 700 );
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            Controls.Add( clbTraits );
            Controls.Add( lblTraits );
            Controls.Add( dgvAttributes );
            Controls.Add( lblAttributes );
            Controls.Add( nudCash );
            Controls.Add( lblCash );
            Controls.Add( lblReward );
            Controls.Add( btnCancel );
            Controls.Add( btnOk );
            Controls.Add( btnRemove );
            Controls.Add( btnAddActivity );
            Controls.Add( btnAddAlternative );
            Controls.Add( cbxActivity );
            Controls.Add( tvwPrerequisites );
            Controls.Add( lblPrerequisites );
            Controls.Add( cbxRepeatable );
            Controls.Add( lblDescription );
            Controls.Add( tbxDescription );
            Controls.Add( lblName );
            Controls.Add( tbxName );
            Name = "EditActivity";
            Text = "EditActivity";
            ((System.ComponentModel.ISupportInitialize)nudCash).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAttributes).EndInit();
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private TextBox tbxName;
        private Label lblName;
        private TextBox tbxDescription;
        private CheckBox cbxRepeatable;
        private Label lblDescription;
        private Label lblPrerequisites;
        private TreeView tvwPrerequisites;
        private ComboBox cbxActivity;
        private Button btnAddAlternative;
        private Button btnAddActivity;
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
        private DataGridViewComboBoxColumn colInclination;
        private Label lblTraits;
        private TintedCheckedListBox clbTraits;
    }
}