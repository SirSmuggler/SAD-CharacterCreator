namespace SAD_Character_Creator
{
    partial class TeamForm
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
            grpMembers = new GroupBox();
            lbxMembers = new ListBox();
            grpEquipment = new GroupBox();
            lbxEquipment = new ListBox();
            lblTreasury = new Label();
            lblTreasuryValue = new Label();
            lblYear = new Label();
            lblYearValue = new Label();
            btnNewTeam = new Button();
            btnPlayYear = new Button();
            btnShop = new Button();
            btnSaveTeam = new Button();
            btnLoadTeam = new Button();
            btnExportMod = new Button();
            grpAttributes = new GroupBox();
            lvwAttributes = new ListView();
            colAttribute = new ColumnHeader();
            colBest = new ColumnHeader();
            colMember = new ColumnHeader();
            grpAttributes.SuspendLayout();
            grpMembers.SuspendLayout();
            grpEquipment.SuspendLayout();
            SuspendLayout();
            // 
            // lblTreasury
            // 
            lblTreasury.AutoSize = true;
            lblTreasury.Location = new Point( 12, 15 );
            lblTreasury.Name = "lblTreasury";
            lblTreasury.Text = "Team treasury:";
            // 
            // lblTreasuryValue
            // 
            lblTreasuryValue.AutoSize = true;
            lblTreasuryValue.Location = new Point( 110, 15 );
            lblTreasuryValue.Name = "lblTreasuryValue";
            lblTreasuryValue.Text = "0";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point( 200, 15 );
            lblYear.Name = "lblYear";
            lblYear.Text = "Preparation year:";
            // 
            // lblYearValue
            // 
            lblYearValue.AutoSize = true;
            lblYearValue.Location = new Point( 310, 15 );
            lblYearValue.Name = "lblYearValue";
            lblYearValue.Text = "-";
            // 
            // btnNewTeam
            // 
            btnNewTeam.Location = new Point( 12, 372 );
            btnNewTeam.Name = "btnNewTeam";
            btnNewTeam.Size = new Size( 112, 27 );
            btnNewTeam.TabIndex = 2;
            btnNewTeam.Text = "New team";
            btnNewTeam.Click += btnNewTeam_Click;
            // 
            // btnPlayYear
            // 
            btnPlayYear.Location = new Point( 134, 372 );
            btnPlayYear.Name = "btnPlayYear";
            btnPlayYear.Size = new Size( 112, 27 );
            btnPlayYear.TabIndex = 3;
            btnPlayYear.Text = "Play next year";
            btnPlayYear.Click += btnPlayYear_Click;
            // 
            // btnShop
            // 
            btnShop.Location = new Point( 256, 372 );
            btnShop.Name = "btnShop";
            btnShop.Size = new Size( 112, 27 );
            btnShop.TabIndex = 4;
            btnShop.Text = "Equipment shop";
            btnShop.Click += btnShop_Click;
            // 
            // btnSaveTeam
            // 
            btnSaveTeam.Location = new Point( 630, 372 );
            btnSaveTeam.Name = "btnSaveTeam";
            btnSaveTeam.Size = new Size( 112, 27 );
            btnSaveTeam.TabIndex = 6;
            btnSaveTeam.Text = "Save team...";
            btnSaveTeam.Click += btnSaveTeam_Click;
            // 
            // btnLoadTeam
            // 
            btnLoadTeam.Location = new Point( 752, 372 );
            btnLoadTeam.Name = "btnLoadTeam";
            btnLoadTeam.Size = new Size( 112, 27 );
            btnLoadTeam.TabIndex = 7;
            btnLoadTeam.Text = "Load team...";
            btnLoadTeam.Click += btnLoadTeam_Click;
            // 
            // btnExportMod
            // 
            btnExportMod.Location = new Point( 508, 372 );
            btnExportMod.Name = "btnExportMod";
            btnExportMod.Size = new Size( 112, 27 );
            btnExportMod.TabIndex = 8;
            btnExportMod.Text = "Export to mod...";
            btnExportMod.Click += btnExportMod_Click;
            // 
            // grpMembers
            // 
            grpMembers.Controls.Add( lbxMembers );
            grpMembers.Location = new Point( 12, 42 );
            grpMembers.Name = "grpMembers";
            grpMembers.Size = new Size( 254, 320 );
            grpMembers.TabIndex = 0;
            grpMembers.TabStop = false;
            grpMembers.Text = "Team members";
            // 
            // lbxMembers
            // 
            lbxMembers.FormattingEnabled = true;
            lbxMembers.Location = new Point( 10, 22 );
            lbxMembers.Name = "lbxMembers";
            lbxMembers.Size = new Size( 234, 289 );
            lbxMembers.TabIndex = 0;
            // 
            // grpEquipment
            // 
            grpEquipment.Controls.Add( lbxEquipment );
            grpEquipment.Location = new Point( 278, 42 );
            grpEquipment.Name = "grpEquipment";
            grpEquipment.Size = new Size( 254, 320 );
            grpEquipment.TabIndex = 1;
            grpEquipment.TabStop = false;
            grpEquipment.Text = "Team equipment";
            // 
            // lbxEquipment
            // 
            lbxEquipment.FormattingEnabled = true;
            lbxEquipment.Location = new Point( 10, 22 );
            lbxEquipment.Name = "lbxEquipment";
            lbxEquipment.Size = new Size( 234, 289 );
            lbxEquipment.TabIndex = 0;
            // 
            // grpAttributes
            // 
            grpAttributes.Controls.Add( lvwAttributes );
            grpAttributes.Location = new Point( 544, 42 );
            grpAttributes.Name = "grpAttributes";
            grpAttributes.Size = new Size( 320, 320 );
            grpAttributes.TabIndex = 5;
            grpAttributes.TabStop = false;
            grpAttributes.Text = "Best team attributes";
            // 
            // lvwAttributes
            // 
            lvwAttributes.Columns.AddRange( new ColumnHeader[] { colAttribute, colBest, colMember } );
            lvwAttributes.FullRowSelect = true;
            lvwAttributes.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvwAttributes.Location = new Point( 10, 22 );
            lvwAttributes.Name = "lvwAttributes";
            lvwAttributes.ShowItemToolTips = true;
            lvwAttributes.Size = new Size( 300, 289 );
            lvwAttributes.TabIndex = 0;
            lvwAttributes.View = View.Details;
            // 
            // colAttribute
            // 
            colAttribute.Text = "Attribute";
            colAttribute.Width = 120;
            // 
            // colBest
            // 
            colBest.Text = "Best";
            colBest.TextAlign = HorizontalAlignment.Right;
            colBest.Width = 50;
            // 
            // colMember
            // 
            colMember.Text = "Member";
            colMember.Width = 105;
            // 
            // TeamForm
            // 
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size( 876, 411 );
            Controls.Add( grpAttributes );
            Controls.Add( lblYear );
            Controls.Add( lblYearValue );
            Controls.Add( btnNewTeam );
            Controls.Add( btnPlayYear );
            Controls.Add( btnShop );
            Controls.Add( btnSaveTeam );
            Controls.Add( btnLoadTeam );
            Controls.Add( btnExportMod );
            Controls.Add( lblTreasury );
            Controls.Add( lblTreasuryValue );
            Controls.Add( grpMembers );
            Controls.Add( grpEquipment );
            Name = "TeamForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Team";
            grpMembers.ResumeLayout( false );
            grpEquipment.ResumeLayout( false );
            grpAttributes.ResumeLayout( false );
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private GroupBox grpMembers;
        private ListBox lbxMembers;
        private GroupBox grpEquipment;
        private ListBox lbxEquipment;
        private Label lblTreasury;
        private Label lblTreasuryValue;
        private Label lblYear;
        private Label lblYearValue;
        private Button btnNewTeam;
        private Button btnPlayYear;
        private Button btnShop;
        private Button btnSaveTeam;
        private Button btnLoadTeam;
        private Button btnExportMod;
        private GroupBox grpAttributes;
        private ListView lvwAttributes;
        private ColumnHeader colAttribute;
        private ColumnHeader colBest;
        private ColumnHeader colMember;
    }
}
