namespace SAD_Character_Creator
{
    partial class CharacterDetails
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
            lblName = new Label();
            tbxName = new TextBox();
            lblDescription = new Label();
            tbxDescription = new TextBox();
            lblAge = new Label();
            nudAge = new NumericUpDown();
            lblGender = new Label();
            cbxGender = new ComboBox();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAge).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point( 12, 15 );
            lblName.Name = "lblName";
            lblName.Text = "Name";
            // 
            // tbxName
            // 
            tbxName.Location = new Point( 100, 12 );
            tbxName.Name = "tbxName";
            tbxName.Size = new Size( 322, 23 );
            tbxName.TabIndex = 0;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point( 12, 44 );
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Description";
            // 
            // tbxDescription
            // 
            tbxDescription.Location = new Point( 100, 41 );
            tbxDescription.AcceptsReturn = true;
            tbxDescription.Multiline = true;
            tbxDescription.Name = "tbxDescription";
            tbxDescription.ScrollBars = ScrollBars.Vertical;
            tbxDescription.Size = new Size( 322, 150 );
            tbxDescription.TabIndex = 1;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point( 12, 203 );
            lblAge.Name = "lblAge";
            lblAge.Text = "Age";
            // 
            // nudAge
            // 
            nudAge.Location = new Point( 100, 200 );
            nudAge.Name = "nudAge";
            nudAge.Size = new Size( 80, 23 );
            nudAge.TabIndex = 2;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point( 200, 203 );
            lblGender.Name = "lblGender";
            lblGender.Text = "Gender";
            // 
            // cbxGender
            // 
            cbxGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxGender.Location = new Point( 260, 200 );
            cbxGender.Name = "cbxGender";
            cbxGender.Size = new Size( 100, 23 );
            cbxGender.TabIndex = 3;
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 266, 235 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 3;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 347, 235 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 75, 27 );
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            // 
            // CharacterDetails
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size( 434, 274 );
            Controls.Add( lblName );
            Controls.Add( tbxName );
            Controls.Add( lblDescription );
            Controls.Add( tbxDescription );
            Controls.Add( lblAge );
            Controls.Add( nudAge );
            Controls.Add( lblGender );
            Controls.Add( cbxGender );
            Controls.Add( btnOk );
            Controls.Add( btnCancel );
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CharacterDetails";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Character";
            ((System.ComponentModel.ISupportInitialize)nudAge).EndInit();
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox tbxName;
        private Label lblDescription;
        private TextBox tbxDescription;
        private Label lblAge;
        private NumericUpDown nudAge;
        private Label lblGender;
        private ComboBox cbxGender;
        private Button btnOk;
        private Button btnCancel;
    }
}
