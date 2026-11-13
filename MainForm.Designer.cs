namespace SAD_Character_Creator
{
    partial class frmMain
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
            lbxCources = new ListBox();
            btnAddCource = new Button();
            btnRemoveCource = new Button();
            SuspendLayout();
            // 
            // lbxCources
            // 
            lbxCources.FormattingEnabled = true;
            lbxCources.Location = new Point( 135, 66 );
            lbxCources.Name = "lbxCources";
            lbxCources.Size = new Size( 234, 289 );
            lbxCources.TabIndex = 0;
            // 
            // btnAddCource
            // 
            btnAddCource.Location = new Point( 135, 365 );
            btnAddCource.Name = "btnAddCource";
            btnAddCource.Size = new Size( 112, 27 );
            btnAddCource.TabIndex = 1;
            btnAddCource.Text = "Add cource";
            btnAddCource.Click += btnAddCource_Click;
            // 
            // btnRemoveCource
            // 
            btnRemoveCource.Location = new Point( 257, 365 );
            btnRemoveCource.Name = "btnRemoveCource";
            btnRemoveCource.Size = new Size( 112, 27 );
            btnRemoveCource.TabIndex = 2;
            btnRemoveCource.Text = "Remove cource";
            btnRemoveCource.Click += btnRemoveCource_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size( 800, 450 );
            Controls.Add( btnRemoveCource );
            Controls.Add( btnAddCource );
            Controls.Add( lbxCources );
            Name = "frmMain";
            Text = "Form1";
            ResumeLayout( false );
        }

        #endregion

        private ListBox lbxCources;
        private Button btnAddCource;
        private Button btnRemoveCource;
    }
}
