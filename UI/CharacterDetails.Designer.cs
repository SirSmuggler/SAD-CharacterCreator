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
            btnOk = new Button();
            btnCancel = new Button();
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
            tbxDescription.Multiline = true;
            tbxDescription.Name = "tbxDescription";
            tbxDescription.ScrollBars = ScrollBars.Vertical;
            tbxDescription.Size = new Size( 322, 150 );
            tbxDescription.TabIndex = 1;
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 266, 203 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 2;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 347, 203 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 75, 27 );
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            // 
            // CharacterDetails
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size( 434, 242 );
            Controls.Add( lblName );
            Controls.Add( tbxName );
            Controls.Add( lblDescription );
            Controls.Add( tbxDescription );
            Controls.Add( btnOk );
            Controls.Add( btnCancel );
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CharacterDetails";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Character";
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox tbxName;
        private Label lblDescription;
        private TextBox tbxDescription;
        private Button btnOk;
        private Button btnCancel;
    }
}
