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
            grpScenarios = new GroupBox();
            lbxScenarios = new ListBox();
            btnAddScenario = new Button();
            btnRemoveScenario = new Button();
            grpDifficulties = new GroupBox();
            lbxDifficulties = new ListBox();
            btnAddDifficulty = new Button();
            btnRemoveDifficulty = new Button();
            tabBaseData = new TabControl();
            tabActivities = new TabPage();
            tabEquipment = new TabPage();
            tabScenarios = new TabPage();
            tabDifficulties = new TabPage();
            tabBaseData.SuspendLayout();
            grpScenarios.SuspendLayout();
            grpDifficulties.SuspendLayout();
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
            grpActivities.Location = new Point( 6, 6 );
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
            grpEquipment.Location = new Point( 6, 6 );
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
            // grpScenarios
            // 
            grpScenarios.Controls.Add( lbxScenarios );
            grpScenarios.Controls.Add( btnAddScenario );
            grpScenarios.Controls.Add( btnRemoveScenario );
            grpScenarios.Location = new Point( 6, 6 );
            grpScenarios.Name = "grpScenarios";
            grpScenarios.Size = new Size( 254, 390 );
            grpScenarios.TabIndex = 0;
            grpScenarios.TabStop = false;
            grpScenarios.Text = "Scenarios";
            // 
            // lbxScenarios
            // 
            lbxScenarios.FormattingEnabled = true;
            lbxScenarios.Location = new Point( 10, 55 );
            lbxScenarios.Name = "lbxScenarios";
            lbxScenarios.Size = new Size( 234, 289 );
            lbxScenarios.TabIndex = 0;
            // 
            // btnAddScenario
            // 
            btnAddScenario.Location = new Point( 10, 352 );
            btnAddScenario.Name = "btnAddScenario";
            btnAddScenario.Size = new Size( 112, 27 );
            btnAddScenario.TabIndex = 1;
            btnAddScenario.Text = "Add scenario";
            btnAddScenario.Click += btnAddScenario_Click;
            // 
            // btnRemoveScenario
            // 
            btnRemoveScenario.Location = new Point( 132, 352 );
            btnRemoveScenario.Name = "btnRemoveScenario";
            btnRemoveScenario.Size = new Size( 112, 27 );
            btnRemoveScenario.TabIndex = 2;
            btnRemoveScenario.Text = "Remove scenario";
            btnRemoveScenario.Click += btnRemoveScenario_Click;
            // 
            // grpDifficulties
            // 
            grpDifficulties.Controls.Add( lbxDifficulties );
            grpDifficulties.Controls.Add( btnAddDifficulty );
            grpDifficulties.Controls.Add( btnRemoveDifficulty );
            grpDifficulties.Location = new Point( 6, 6 );
            grpDifficulties.Name = "grpDifficulties";
            grpDifficulties.Size = new Size( 254, 390 );
            grpDifficulties.TabIndex = 0;
            grpDifficulties.TabStop = false;
            grpDifficulties.Text = "Difficulties";
            // 
            // lbxDifficulties
            // 
            lbxDifficulties.FormattingEnabled = true;
            lbxDifficulties.Location = new Point( 10, 55 );
            lbxDifficulties.Name = "lbxDifficulties";
            lbxDifficulties.Size = new Size( 234, 289 );
            lbxDifficulties.TabIndex = 0;
            // 
            // btnAddDifficulty
            // 
            btnAddDifficulty.Location = new Point( 10, 352 );
            btnAddDifficulty.Name = "btnAddDifficulty";
            btnAddDifficulty.Size = new Size( 112, 27 );
            btnAddDifficulty.TabIndex = 1;
            btnAddDifficulty.Text = "Add difficulty";
            btnAddDifficulty.Click += btnAddDifficulty_Click;
            // 
            // btnRemoveDifficulty
            // 
            btnRemoveDifficulty.Location = new Point( 132, 352 );
            btnRemoveDifficulty.Name = "btnRemoveDifficulty";
            btnRemoveDifficulty.Size = new Size( 112, 27 );
            btnRemoveDifficulty.TabIndex = 2;
            btnRemoveDifficulty.Text = "Remove difficulty";
            btnRemoveDifficulty.Click += btnRemoveDifficulty_Click;
            // 
            // tabActivities
            // 
            tabActivities.Controls.Add( grpActivities );
            tabActivities.Name = "tabActivities";
            tabActivities.Text = "Activities";
            // 
            // tabEquipment
            // 
            tabEquipment.Controls.Add( grpEquipment );
            tabEquipment.Name = "tabEquipment";
            tabEquipment.Text = "Equipment";
            // 
            // tabScenarios
            // 
            tabScenarios.Controls.Add( grpScenarios );
            tabScenarios.Name = "tabScenarios";
            tabScenarios.Text = "Scenarios";
            // 
            // tabDifficulties
            // 
            tabDifficulties.Controls.Add( grpDifficulties );
            tabDifficulties.Name = "tabDifficulties";
            tabDifficulties.Text = "Difficulties";
            // 
            // tabBaseData
            // 
            tabBaseData.Controls.Add( tabActivities );
            tabBaseData.Controls.Add( tabEquipment );
            tabBaseData.Controls.Add( tabScenarios );
            tabBaseData.Controls.Add( tabDifficulties );
            tabBaseData.Location = new Point( 12, 12 );
            tabBaseData.Name = "tabBaseData";
            tabBaseData.SelectedIndex = 0;
            tabBaseData.Size = new Size( 276, 430 );
            tabBaseData.TabIndex = 0;
            // 
            // EditBaseData
            // 
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size( 300, 454 );
            Controls.Add( tabBaseData );
            Name = "EditBaseData";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit base data";
            grpActivities.ResumeLayout( false );
            grpEquipment.ResumeLayout( false );
            grpScenarios.ResumeLayout( false );
            grpDifficulties.ResumeLayout( false );
            tabBaseData.ResumeLayout( false );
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
        private GroupBox grpScenarios;
        private ListBox lbxScenarios;
        private Button btnAddScenario;
        private Button btnRemoveScenario;
        private GroupBox grpDifficulties;
        private ListBox lbxDifficulties;
        private Button btnAddDifficulty;
        private Button btnRemoveDifficulty;
        private TabControl tabBaseData;
        private TabPage tabActivities;
        private TabPage tabEquipment;
        private TabPage tabScenarios;
        private TabPage tabDifficulties;
    }
}
