namespace SAD_Character_Creator
{
    partial class EditBaseData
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
            btnOverview = new Button();
            SuspendLayout();
            // 
            // btnOverview
            // 
            btnOverview.Location = new Point( 12, 12 );
            btnOverview.Name = "btnOverview";
            btnOverview.Size = new Size( 112, 27 );
            btnOverview.TabIndex = 0;
            btnOverview.Text = "Overview";
            btnOverview.Click += btnOverview_Click;
            // 
            // lbxActivities
            // 
            lbxActivities.FormattingEnabled = true;
            lbxActivities.Location = new Point( 12, 48 );
            lbxActivities.Name = "lbxActivities";
            lbxActivities.Size = new Size( 234, 289 );
            lbxActivities.TabIndex = 1;
            // 
            // btnAddActivity
            // 
            btnAddActivity.Location = new Point( 12, 347 );
            btnAddActivity.Name = "btnAddActivity";
            btnAddActivity.Size = new Size( 112, 27 );
            btnAddActivity.TabIndex = 2;
            btnAddActivity.Text = "Add activity";
            btnAddActivity.Click += btnAddActivity_Click;
            // 
            // btnRemoveActivity
            // 
            btnRemoveActivity.Location = new Point( 134, 347 );
            btnRemoveActivity.Name = "btnRemoveActivity";
            btnRemoveActivity.Size = new Size( 112, 27 );
            btnRemoveActivity.TabIndex = 3;
            btnRemoveActivity.Text = "Remove activity";
            btnRemoveActivity.Click += btnRemoveActivity_Click;
            // 
            // EditBaseData
            // 
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size( 260, 386 );
            Controls.Add( btnOverview );
            Controls.Add( lbxActivities );
            Controls.Add( btnAddActivity );
            Controls.Add( btnRemoveActivity );
            Name = "EditBaseData";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit base data";
            ResumeLayout( false );
        }

        #endregion

        private ListBox lbxActivities;
        private Button btnAddActivity;
        private Button btnRemoveActivity;
        private Button btnOverview;
    }
}
