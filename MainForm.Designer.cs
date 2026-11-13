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
            lbxActivities = new ListBox();
            btnAddActivity = new Button();
            btnRemoveActivity = new Button();
            btnEditCharacter = new Button();
            btnOverview = new Button();
            SuspendLayout();
            // 
            // lbxActivities
            // 
            lbxActivities.FormattingEnabled = true;
            lbxActivities.Location = new Point( 135, 66 );
            lbxActivities.Name = "lbxActivities";
            lbxActivities.Size = new Size( 234, 289 );
            lbxActivities.TabIndex = 0;
            // 
            // btnAddActivity
            // 
            btnAddActivity.Location = new Point( 135, 365 );
            btnAddActivity.Name = "btnAddActivity";
            btnAddActivity.Size = new Size( 112, 27 );
            btnAddActivity.TabIndex = 1;
            btnAddActivity.Text = "Add activity";
            btnAddActivity.Click += btnAddActivity_Click;
            // 
            // btnRemoveActivity
            // 
            btnRemoveActivity.Location = new Point( 257, 365 );
            btnRemoveActivity.Name = "btnRemoveActivity";
            btnRemoveActivity.Size = new Size( 112, 27 );
            btnRemoveActivity.TabIndex = 2;
            btnRemoveActivity.Text = "Remove activity";
            btnRemoveActivity.Click += btnRemoveActivity_Click;
            // 
            // btnEditCharacter
            // 
            btnEditCharacter.Location = new Point( 135, 30 );
            btnEditCharacter.Name = "btnEditCharacter";
            btnEditCharacter.Size = new Size( 112, 27 );
            btnEditCharacter.TabIndex = 3;
            btnEditCharacter.Text = "Edit character";
            btnEditCharacter.Click += btnEditCharacter_Click;
            // 
            // btnOverview
            // 
            btnOverview.Location = new Point( 257, 30 );
            btnOverview.Name = "btnOverview";
            btnOverview.Size = new Size( 112, 27 );
            btnOverview.TabIndex = 4;
            btnOverview.Text = "Overview";
            btnOverview.Click += btnOverview_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size( 800, 450 );
            Controls.Add( btnOverview );
            Controls.Add( btnEditCharacter );
            Controls.Add( btnRemoveActivity );
            Controls.Add( btnAddActivity );
            Controls.Add( lbxActivities );
            Name = "frmMain";
            Text = "Form1";
            ResumeLayout( false );
        }

        #endregion

        private ListBox lbxActivities;
        private Button btnAddActivity;
        private Button btnRemoveActivity;
        private Button btnEditCharacter;
        private Button btnOverview;
    }
}
