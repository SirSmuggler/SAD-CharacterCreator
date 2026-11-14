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
            lbxEquipment = new ListBox();
            btnAddEquipment = new Button();
            btnRemoveEquipment = new Button();
            btnAddActivity = new Button();
            btnRemoveActivity = new Button();
            btnOverview = new Button();
            grpActivities = new GroupBox();
            grpEquipment = new GroupBox();
            grpActivities.SuspendLayout();
            grpEquipment.SuspendLayout();
            SuspendLayout();
            // 
            // grpActivities
            // 
            grpActivities.Controls.Add( btnOverview );
            grpActivities.Controls.Add( lbxActivities );
            grpActivities.Controls.Add( btnAddActivity );
            grpActivities.Controls.Add( btnRemoveActivity );
            grpActivities.Location = new Point( 12, 12 );
            grpActivities.Name = "grpActivities";
            grpActivities.Size = new Size( 254, 390 );
            grpActivities.TabIndex = 0;
            grpActivities.TabStop = false;
            grpActivities.Text = "Activities";
            // 
            // grpEquipment
            // 
            grpEquipment.Controls.Add( lbxEquipment );
            grpEquipment.Controls.Add( btnAddEquipment );
            grpEquipment.Controls.Add( btnRemoveEquipment );
            grpEquipment.Location = new Point( 278, 12 );
            grpEquipment.Name = "grpEquipment";
            grpEquipment.Size = new Size( 254, 390 );
            grpEquipment.TabIndex = 1;
            grpEquipment.TabStop = false;
            grpEquipment.Text = "Equipment";
            // 
            // btnOverview
            // 
            btnOverview.Location = new Point( 10, 22 );
            btnOverview.Name = "btnOverview";
            btnOverview.Size = new Size( 112, 27 );
            btnOverview.TabIndex = 0;
            btnOverview.Text = "Overview";
            btnOverview.Click += btnOverview_Click;
            // 
            // lbxActivities
            // 
            lbxActivities.FormattingEnabled = true;
            lbxActivities.Location = new Point( 10, 55 );
            lbxActivities.Name = "lbxActivities";
            lbxActivities.Size = new Size( 234, 289 );
            lbxActivities.TabIndex = 1;
            // 
            // btnAddActivity
            // 
            btnAddActivity.Location = new Point( 10, 352 );
            btnAddActivity.Name = "btnAddActivity";
            btnAddActivity.Size = new Size( 112, 27 );
            btnAddActivity.TabIndex = 2;
            btnAddActivity.Text = "Add activity";
            btnAddActivity.Click += btnAddActivity_Click;
            // 
            // btnRemoveActivity
            // 
            btnRemoveActivity.Location = new Point( 132, 352 );
            btnRemoveActivity.Name = "btnRemoveActivity";
            btnRemoveActivity.Size = new Size( 112, 27 );
            btnRemoveActivity.TabIndex = 3;
            btnRemoveActivity.Text = "Remove activity";
            btnRemoveActivity.Click += btnRemoveActivity_Click;
            // 
            // lbxEquipment
            // 
            lbxEquipment.FormattingEnabled = true;
            lbxEquipment.Location = new Point( 10, 55 );
            lbxEquipment.Name = "lbxEquipment";
            lbxEquipment.Size = new Size( 234, 289 );
            lbxEquipment.TabIndex = 0;
            // 
            // btnAddEquipment
            // 
            btnAddEquipment.Location = new Point( 10, 352 );
            btnAddEquipment.Name = "btnAddEquipment";
            btnAddEquipment.Size = new Size( 112, 27 );
            btnAddEquipment.TabIndex = 1;
            btnAddEquipment.Text = "Add equipment";
            btnAddEquipment.Click += btnAddEquipment_Click;
            // 
            // btnRemoveEquipment
            // 
            btnRemoveEquipment.Location = new Point( 132, 352 );
            btnRemoveEquipment.Name = "btnRemoveEquipment";
            btnRemoveEquipment.Size = new Size( 112, 27 );
            btnRemoveEquipment.TabIndex = 2;
            btnRemoveEquipment.Text = "Remove equipment";
            btnRemoveEquipment.Click += btnRemoveEquipment_Click;
            // 
            // EditBaseData
            // 
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size( 544, 414 );
            Controls.Add( grpActivities );
            Controls.Add( grpEquipment );
            Name = "EditBaseData";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit base data";
            grpActivities.ResumeLayout( false );
            grpEquipment.ResumeLayout( false );
            ResumeLayout( false );
        }

        #endregion

        private ListBox lbxActivities;
        private ListBox lbxEquipment;
        private Button btnAddEquipment;
        private Button btnRemoveEquipment;
        private Button btnAddActivity;
        private Button btnRemoveActivity;
        private Button btnOverview;
        private GroupBox grpActivities;
        private GroupBox grpEquipment;
    }
}
