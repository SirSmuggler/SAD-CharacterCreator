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
            grpMembers.SuspendLayout();
            grpEquipment.SuspendLayout();
            grpAttributes.SuspendLayout();
            SuspendLayout();
            // 
            // grpMembers
            // 
            grpMembers.Controls.Add( lbxMembers );
            grpMembers.Location = new Point( 14, 56 );
            grpMembers.Margin = new Padding( 3, 4, 3, 4 );
            grpMembers.Name = "grpMembers";
            grpMembers.Padding = new Padding( 3, 4, 3, 4 );
            grpMembers.Size = new Size( 290, 427 );
            grpMembers.TabIndex = 0;
            grpMembers.TabStop = false;
            grpMembers.Text = "Team members";
            // 
            // lbxMembers
            // 
            lbxMembers.FormattingEnabled = true;
            lbxMembers.Location = new Point( 11, 29 );
            lbxMembers.Margin = new Padding( 3, 4, 3, 4 );
            lbxMembers.Name = "lbxMembers";
            lbxMembers.Size = new Size( 267, 384 );
            lbxMembers.TabIndex = 0;
            // 
            // grpEquipment
            // 
            grpEquipment.Controls.Add( lbxEquipment );
            grpEquipment.Location = new Point( 318, 56 );
            grpEquipment.Margin = new Padding( 3, 4, 3, 4 );
            grpEquipment.Name = "grpEquipment";
            grpEquipment.Padding = new Padding( 3, 4, 3, 4 );
            grpEquipment.Size = new Size( 290, 427 );
            grpEquipment.TabIndex = 1;
            grpEquipment.TabStop = false;
            grpEquipment.Text = "Team equipment";
            // 
            // lbxEquipment
            // 
            lbxEquipment.FormattingEnabled = true;
            lbxEquipment.Location = new Point( 11, 29 );
            lbxEquipment.Margin = new Padding( 3, 4, 3, 4 );
            lbxEquipment.Name = "lbxEquipment";
            lbxEquipment.Size = new Size( 267, 384 );
            lbxEquipment.TabIndex = 0;
            // 
            // lblTreasury
            // 
            lblTreasury.AutoSize = true;
            lblTreasury.Location = new Point( 14, 20 );
            lblTreasury.Name = "lblTreasury";
            lblTreasury.Size = new Size( 104, 20 );
            lblTreasury.TabIndex = 9;
            lblTreasury.Text = "Team treasury:";
            // 
            // lblTreasuryValue
            // 
            lblTreasuryValue.AutoSize = true;
            lblTreasuryValue.Location = new Point( 126, 20 );
            lblTreasuryValue.Name = "lblTreasuryValue";
            lblTreasuryValue.Size = new Size( 17, 20 );
            lblTreasuryValue.TabIndex = 10;
            lblTreasuryValue.Text = "0";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point( 229, 20 );
            lblYear.Name = "lblYear";
            lblYear.Size = new Size( 121, 20 );
            lblYear.TabIndex = 6;
            lblYear.Text = "Preparation year:";
            // 
            // lblYearValue
            // 
            lblYearValue.AutoSize = true;
            lblYearValue.Location = new Point( 354, 20 );
            lblYearValue.Name = "lblYearValue";
            lblYearValue.Size = new Size( 15, 20 );
            lblYearValue.TabIndex = 7;
            lblYearValue.Text = "-";
            // 
            // btnNewTeam
            // 
            btnNewTeam.Location = new Point( 14, 496 );
            btnNewTeam.Margin = new Padding( 3, 4, 3, 4 );
            btnNewTeam.Name = "btnNewTeam";
            btnNewTeam.Size = new Size( 128, 36 );
            btnNewTeam.TabIndex = 2;
            btnNewTeam.Text = "New team";
            btnNewTeam.Click += btnNewTeam_Click;
            // 
            // btnPlayYear
            // 
            btnPlayYear.Location = new Point( 153, 496 );
            btnPlayYear.Margin = new Padding( 3, 4, 3, 4 );
            btnPlayYear.Name = "btnPlayYear";
            btnPlayYear.Size = new Size( 128, 36 );
            btnPlayYear.TabIndex = 3;
            btnPlayYear.Text = "Play next year";
            btnPlayYear.Click += btnPlayYear_Click;
            // 
            // btnShop
            // 
            btnShop.Location = new Point( 293, 496 );
            btnShop.Margin = new Padding( 3, 4, 3, 4 );
            btnShop.Name = "btnShop";
            btnShop.Size = new Size( 128, 36 );
            btnShop.TabIndex = 4;
            btnShop.Text = "Equipment shop";
            btnShop.Click += btnShop_Click;
            // 
            // btnSaveTeam
            // 
            btnSaveTeam.Location = new Point( 834, 496 );
            btnSaveTeam.Margin = new Padding( 3, 4, 3, 4 );
            btnSaveTeam.Name = "btnSaveTeam";
            btnSaveTeam.Size = new Size( 128, 36 );
            btnSaveTeam.TabIndex = 6;
            btnSaveTeam.Text = "Save team...";
            btnSaveTeam.Click += btnSaveTeam_Click;
            // 
            // btnLoadTeam
            // 
            btnLoadTeam.Location = new Point( 974, 496 );
            btnLoadTeam.Margin = new Padding( 3, 4, 3, 4 );
            btnLoadTeam.Name = "btnLoadTeam";
            btnLoadTeam.Size = new Size( 128, 36 );
            btnLoadTeam.TabIndex = 7;
            btnLoadTeam.Text = "Load team...";
            btnLoadTeam.Click += btnLoadTeam_Click;
            // 
            // btnExportMod
            // 
            btnExportMod.Location = new Point( 581, 496 );
            btnExportMod.Margin = new Padding( 3, 4, 3, 4 );
            btnExportMod.Name = "btnExportMod";
            btnExportMod.Size = new Size( 128, 36 );
            btnExportMod.TabIndex = 8;
            btnExportMod.Text = "Export to mod...";
            btnExportMod.Click += btnExportMod_Click;
            // 
            // grpAttributes
            // 
            grpAttributes.Controls.Add( lvwAttributes );
            grpAttributes.Location = new Point( 622, 56 );
            grpAttributes.Margin = new Padding( 3, 4, 3, 4 );
            grpAttributes.Name = "grpAttributes";
            grpAttributes.Padding = new Padding( 3, 4, 3, 4 );
            grpAttributes.Size = new Size( 480, 427 );
            grpAttributes.TabIndex = 5;
            grpAttributes.TabStop = false;
            grpAttributes.Text = "Best team attributes (* = tie)";
            // 
            // lvwAttributes
            // 
            lvwAttributes.Columns.AddRange( new ColumnHeader[] { colAttribute, colBest, colMember } );
            lvwAttributes.FullRowSelect = true;
            lvwAttributes.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvwAttributes.Location = new Point( 11, 29 );
            lvwAttributes.Margin = new Padding( 3, 4, 3, 4 );
            lvwAttributes.Name = "lvwAttributes";
            lvwAttributes.ShowItemToolTips = true;
            lvwAttributes.Size = new Size( 457, 384 );
            lvwAttributes.TabIndex = 0;
            lvwAttributes.UseCompatibleStateImageBehavior = false;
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
            colMember.Width = 205;
            // 
            // TeamForm
            // 
            AutoScaleDimensions = new SizeF( 8F, 20F );
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size( 1115, 548 );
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
            Margin = new Padding( 3, 4, 3, 4 );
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
