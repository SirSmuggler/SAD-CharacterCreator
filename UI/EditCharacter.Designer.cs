namespace SAD_Character_Creator
{
    partial class EditCharacter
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
            lblName = new Label();
            tbxName = new TextBox();
            tbxLastName = new TextBox();
            lblDescription = new Label();
            tbxDescription = new TextBox();
            lblCash = new Label();
            tbxCash = new TextBox();
            lblAge = new Label();
            tbxAge = new TextBox();
            lblGender = new Label();
            tbxGender = new TextBox();
            lblAttributeValues = new Label();
            lbxAttributeValues = new ListBox();
            lblCompletedActivities = new Label();
            lbxCompletedActivities = new ListBox();
            lblTraits = new Label();
            lbxTraits = new ListBox();
            btnStartYear = new Button();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point( 12, 15 );
            lblName.Name = "lblName";
            lblName.Size = new Size( 39, 15 );
            lblName.TabIndex = 0;
            lblName.Font = new Font( Font, FontStyle.Bold );
            lblName.Text = "Name";
            // 
            // tbxName
            // 
            tbxName.Location = new Point( 90, 12 );
            tbxName.Name = "tbxName";
            tbxName.Size = new Size( 138, 23 );
            tbxName.TabIndex = 1;
            tbxName.PlaceholderText = "First name";
            // 
            // tbxLastName
            // 
            tbxLastName.Location = new Point( 234, 12 );
            tbxLastName.Name = "tbxLastName";
            tbxLastName.Size = new Size( 138, 23 );
            tbxLastName.TabIndex = 2;
            tbxLastName.PlaceholderText = "Last name";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point( 12, 44 );
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size( 67, 15 );
            lblDescription.TabIndex = 2;
            lblDescription.Font = new Font( Font, FontStyle.Bold );
            lblDescription.Text = "Description";
            // 
            // tbxDescription
            // 
            tbxDescription.Location = new Point( 90, 41 );
            tbxDescription.AcceptsReturn = true;
            tbxDescription.Multiline = true;
            tbxDescription.Name = "tbxDescription";
            tbxDescription.ScrollBars = ScrollBars.Vertical;
            tbxDescription.Size = new Size( 282, 120 );
            tbxDescription.TabIndex = 3;
            // 
            // lblCash
            // 
            lblCash.AutoSize = true;
            lblCash.Location = new Point( 12, 173 );
            lblCash.Name = "lblCash";
            lblCash.Size = new Size( 33, 15 );
            lblCash.TabIndex = 6;
            lblCash.Font = new Font( Font, FontStyle.Bold );
            lblCash.Text = "Cash";
            // 
            // tbxCash
            // 
            tbxCash.Location = new Point( 90, 170 );
            tbxCash.Name = "tbxCash";
            tbxCash.ReadOnly = true;
            tbxCash.Size = new Size( 100, 23 );
            tbxCash.TabIndex = 7;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point( 210, 173 );
            lblAge.Name = "lblAge";
            lblAge.Font = new Font( Font, FontStyle.Bold );
            lblAge.Text = "Age";
            // 
            // tbxAge
            // 
            tbxAge.Location = new Point( 272, 170 );
            tbxAge.Name = "tbxAge";
            tbxAge.ReadOnly = true;
            tbxAge.Size = new Size( 100, 23 );
            tbxAge.TabStop = false;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point( 12, 448 );
            lblGender.Name = "lblGender";
            lblGender.Font = new Font( Font, FontStyle.Bold );
            lblGender.Text = "Gender";
            // 
            // tbxGender
            // 
            tbxGender.Location = new Point( 90, 445 );
            tbxGender.Name = "tbxGender";
            tbxGender.ReadOnly = true;
            tbxGender.Size = new Size( 100, 23 );
            tbxGender.TabStop = false;
            // 
            // lblAttributeValues
            // 
            lblAttributeValues.AutoSize = true;
            lblAttributeValues.Location = new Point( 12, 202 );
            lblAttributeValues.Name = "lblAttributeValues";
            lblAttributeValues.Size = new Size( 59, 15 );
            lblAttributeValues.TabIndex = 8;
            lblAttributeValues.Font = new Font( Font, FontStyle.Bold );
            lblAttributeValues.Text = "Attributes";
            // 
            // lbxAttributeValues
            // 
            lbxAttributeValues.Enabled = true;
            lbxAttributeValues.Location = new Point( 90, 202 );
            lbxAttributeValues.Name = "lbxAttributeValues";
            lbxAttributeValues.SelectionMode = SelectionMode.None;
            lbxAttributeValues.Size = new Size( 282, 124 );
            lbxAttributeValues.TabIndex = 9;
            // 
            // lblCompletedActivities
            // 
            lblCompletedActivities.AutoSize = true;
            lblCompletedActivities.Location = new Point( 390, 15 );
            lblCompletedActivities.Name = "lblCompletedActivities";
            lblCompletedActivities.Size = new Size( 66, 15 );
            lblCompletedActivities.TabIndex = 10;
            lblCompletedActivities.Font = new Font( Font, FontStyle.Bold );
            lblCompletedActivities.Text = "Completed";
            // 
            // lbxCompletedActivities
            // 
            lbxCompletedActivities.Location = new Point( 390, 41 );
            lbxCompletedActivities.Name = "lbxCompletedActivities";
            lbxCompletedActivities.SelectionMode = SelectionMode.None;
            lbxCompletedActivities.Size = new Size( 282, 394 );
            lbxCompletedActivities.TabIndex = 11;
            // 
            // lblTraits
            // 
            lblTraits.AutoSize = true;
            lblTraits.Location = new Point( 12, 335 );
            lblTraits.Name = "lblTraits";
            lblTraits.Size = new Size( 36, 15 );
            lblTraits.TabIndex = 12;
            lblTraits.Font = new Font( Font, FontStyle.Bold );
            lblTraits.Text = "Traits";
            // 
            // lbxTraits
            // 
            lbxTraits.Location = new Point( 90, 335 );
            lbxTraits.Name = "lbxTraits";
            lbxTraits.SelectionMode = SelectionMode.None;
            lbxTraits.Size = new Size( 282, 94 );
            lbxTraits.TabIndex = 13;
            // 
            // btnStartYear
            // 
            btnStartYear.Location = new Point( 12, 480 );
            btnStartYear.Name = "btnStartYear";
            btnStartYear.Size = new Size( 112, 27 );
            btnStartYear.TabIndex = 14;
            btnStartYear.Text = "Start new year";
            btnStartYear.Click += btnStartYear_Click;
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 516, 480 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 4;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 597, 480 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 75, 27 );
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            // 
            // EditCharacter
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size( 684, 519 );
            Controls.Add( btnStartYear );
            Controls.Add( lbxTraits );
            Controls.Add( lblTraits );
            Controls.Add( lbxCompletedActivities );
            Controls.Add( lblCompletedActivities );
            Controls.Add( lbxAttributeValues );
            Controls.Add( lblAttributeValues );
            Controls.Add( tbxCash );
            Controls.Add( lblCash );
            Controls.Add( lblAge );
            Controls.Add( tbxAge );
            Controls.Add( lblGender );
            Controls.Add( tbxGender );
            Controls.Add( btnCancel );
            Controls.Add( btnOk );
            Controls.Add( tbxDescription );
            Controls.Add( lblDescription );
            Controls.Add( tbxName );
            Controls.Add( tbxLastName );
            Controls.Add( lblName );
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditCharacter";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit character";
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox tbxName;
        private TextBox tbxLastName;
        private Label lblDescription;
        private TextBox tbxDescription;
        private Label lblCash;
        private TextBox tbxCash;
        private Label lblAge;
        private TextBox tbxAge;
        private Label lblGender;
        private TextBox tbxGender;
        private Label lblAttributeValues;
        private ListBox lbxAttributeValues;
        private Label lblCompletedActivities;
        private ListBox lbxCompletedActivities;
        private Label lblTraits;
        private ListBox lbxTraits;
        private Button btnStartYear;
        private Button btnOk;
        private Button btnCancel;
    }
}
