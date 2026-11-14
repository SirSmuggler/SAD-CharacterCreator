namespace SAD_Character_Creator
{
    partial class StartYear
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
            lblSemester1 = new Label();
            cbxSemester1 = new ComboBox();
            lblSemester2 = new Label();
            cbxSemester2 = new ComboBox();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblSemester1
            // 
            lblSemester1.AutoSize = true;
            lblSemester1.Location = new Point( 12, 15 );
            lblSemester1.Name = "lblSemester1";
            lblSemester1.Size = new Size( 64, 15 );
            lblSemester1.TabIndex = 0;
            lblSemester1.Font = new Font( Font, FontStyle.Bold );
            lblSemester1.Text = "Semester 1";
            // 
            // cbxSemester1
            // 
            cbxSemester1.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxSemester1.Location = new Point( 90, 12 );
            cbxSemester1.Name = "cbxSemester1";
            cbxSemester1.Size = new Size( 282, 23 );
            cbxSemester1.TabIndex = 1;
            // 
            // lblSemester2
            // 
            lblSemester2.AutoSize = true;
            lblSemester2.Location = new Point( 12, 44 );
            lblSemester2.Name = "lblSemester2";
            lblSemester2.Size = new Size( 64, 15 );
            lblSemester2.TabIndex = 2;
            lblSemester2.Font = new Font( Font, FontStyle.Bold );
            lblSemester2.Text = "Semester 2";
            // 
            // cbxSemester2
            // 
            cbxSemester2.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxSemester2.Location = new Point( 90, 41 );
            cbxSemester2.Name = "cbxSemester2";
            cbxSemester2.Size = new Size( 282, 23 );
            cbxSemester2.TabIndex = 3;
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 216, 75 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 4;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 297, 75 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 75, 27 );
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            // 
            // StartYear
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size( 384, 114 );
            Controls.Add( btnCancel );
            Controls.Add( btnOk );
            Controls.Add( cbxSemester2 );
            Controls.Add( lblSemester2 );
            Controls.Add( cbxSemester1 );
            Controls.Add( lblSemester1 );
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StartYear";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Start new year";
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private Label lblSemester1;
        private ComboBox cbxSemester1;
        private Label lblSemester2;
        private ComboBox cbxSemester2;
        private Button btnOk;
        private Button btnCancel;
    }
}
