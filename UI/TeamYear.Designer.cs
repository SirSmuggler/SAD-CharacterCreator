namespace SAD_Character_Creator
{
    partial class TeamYear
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
            lblCharacter = new Label();
            lblCharacterDescription = new Label();
            grpStatus = new GroupBox();
            lbxStatus = new ListBox();
            grpCompleted = new GroupBox();
            lbxCompleted = new ListBox();
            grpActivities = new GroupBox();
            lvwActivities = new ListView();
                        colType = new ColumnHeader();
                        colCash = new ColumnHeader();
                        colTraits = new ColumnHeader();
                        colName = new ColumnHeader();
            grpDetails = new GroupBox();
            tbxDetails = new TextBox();
            lblSemester1 = new Label();
            tbxSemester1 = new TextBox();
            btnClearSemester1 = new Button();
            lblSemester2 = new Label();
            tbxSemester2 = new TextBox();
            btnClearSemester2 = new Button();
            btnAddActivity = new Button();
            lblLegend = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            grpStatus.SuspendLayout();
            grpCompleted.SuspendLayout();
            grpActivities.SuspendLayout();
            grpDetails.SuspendLayout();
            SuspendLayout();
            // 
            // lblCharacter
            // 
            lblCharacter.AutoSize = true;
            lblCharacter.Font = new Font( Font.FontFamily, 12F, FontStyle.Bold );
            lblCharacter.Location = new Point( 12, 12 );
            lblCharacter.Name = "lblCharacter";
            lblCharacter.Text = "Character";
            // 
            // lblCharacterDescription
            // 
            lblCharacterDescription.AutoEllipsis = true;
            lblCharacterDescription.Location = new Point( 12, 38 );
            lblCharacterDescription.Name = "lblCharacterDescription";
            lblCharacterDescription.Size = new Size( 860, 36 );
            // 
            // grpStatus
            // 
            grpStatus.Controls.Add( lbxStatus );
            grpStatus.Location = new Point( 12, 80 );
            grpStatus.Name = "grpStatus";
            grpStatus.Size = new Size( 200, 200 );
            grpStatus.TabStop = false;
            grpStatus.Text = "Current status";
            // 
            // lbxStatus
            // 
            lbxStatus.Dock = DockStyle.Fill;
            lbxStatus.Name = "lbxStatus";
            lbxStatus.TabStop = false;
            // 
            // grpCompleted
            // 
            grpCompleted.Controls.Add( lbxCompleted );
            grpCompleted.Location = new Point( 12, 288 );
            grpCompleted.Name = "grpCompleted";
            grpCompleted.Size = new Size( 200, 192 );
            grpCompleted.TabStop = false;
            grpCompleted.Text = "Completed activities";
            // 
            // lbxCompleted
            // 
            lbxCompleted.Dock = DockStyle.Fill;
            lbxCompleted.Name = "lbxCompleted";
            lbxCompleted.TabStop = false;
            // 
            // grpActivities
            // 
            grpActivities.Controls.Add( lvwActivities );
            grpActivities.Location = new Point( 224, 80 );
            grpActivities.Name = "grpActivities";
            grpActivities.Size = new Size( 260, 400 );
            grpActivities.TabIndex = 0;
            grpActivities.TabStop = false;
            grpActivities.Text = "Available activities";
            // 
            // lvwActivities
            // 
            lvwActivities.Columns.AddRange( new ColumnHeader[] { colType, colCash, colTraits, colName } );
            lvwActivities.Dock = DockStyle.Fill;
            lvwActivities.FullRowSelect = true;
            lvwActivities.HideSelection = false;
            lvwActivities.MultiSelect = false;
            lvwActivities.Name = "lvwActivities";
            lvwActivities.TabIndex = 0;
            lvwActivities.View = View.Details;
            // 
            // colType
            // 
            colType.Text = "B/A";
            colType.Width = 40;
            // 
            // colCash
            // 
            colCash.Text = "$";
            colCash.Width = 30;
            // 
            // colTraits
            // 
            colTraits.Text = "T";
            colTraits.Width = 30;
            // 
            // colName
            // 
            colName.Text = "Activity";
            colName.Width = 130;
            // 
            // grpDetails
            // 
            grpDetails.Controls.Add( tbxDetails );
            grpDetails.Location = new Point( 496, 80 );
            grpDetails.Name = "grpDetails";
            grpDetails.Size = new Size( 376, 400 );
            grpDetails.TabStop = false;
            grpDetails.Text = "Activity details";
            // 
            // tbxDetails
            // 
            tbxDetails.Dock = DockStyle.Fill;
            tbxDetails.Multiline = true;
            tbxDetails.Name = "tbxDetails";
            tbxDetails.ReadOnly = true;
            tbxDetails.ScrollBars = ScrollBars.Vertical;
            tbxDetails.TabStop = false;
            // 
            // btnAddActivity
            // 
            btnAddActivity.Location = new Point( 224, 486 );
            btnAddActivity.Name = "btnAddActivity";
            btnAddActivity.Size = new Size( 260, 27 );
            btnAddActivity.TabIndex = 1;
            btnAddActivity.Text = "Add to next free semester";
            btnAddActivity.Click += btnAddActivity_Click;
            // 
            // lblLegend
            // 
            lblLegend.Location = new Point( 12, 522 );
            lblLegend.Name = "lblLegend";
            lblLegend.Size = new Size( 472, 60 );
            lblLegend.Text = "Legend:\r\nB = Basic (no prerequisites)    A = Advanced (has prerequisites)\r\n$ = Rewards cash    T = Rewards traits";
            // 
            // lblSemester1
            // 
            lblSemester1.AutoSize = true;
            lblSemester1.Font = new Font( Font, FontStyle.Bold );
            lblSemester1.Location = new Point( 496, 492 );
            lblSemester1.Name = "lblSemester1";
            lblSemester1.Text = "Semester 1";
            // 
            // tbxSemester1
            // 
            tbxSemester1.Location = new Point( 582, 489 );
            tbxSemester1.Name = "tbxSemester1";
            tbxSemester1.ReadOnly = true;
            tbxSemester1.Size = new Size( 210, 23 );
            tbxSemester1.TabStop = false;
            // 
            // btnClearSemester1
            // 
            btnClearSemester1.Location = new Point( 797, 488 );
            btnClearSemester1.Name = "btnClearSemester1";
            btnClearSemester1.Size = new Size( 75, 25 );
            btnClearSemester1.TabIndex = 2;
            btnClearSemester1.Text = "Clear";
            btnClearSemester1.Click += btnClearSemester1_Click;
            // 
            // lblSemester2
            // 
            lblSemester2.AutoSize = true;
            lblSemester2.Font = new Font( Font, FontStyle.Bold );
            lblSemester2.Location = new Point( 496, 521 );
            lblSemester2.Name = "lblSemester2";
            lblSemester2.Text = "Semester 2";
            // 
            // tbxSemester2
            // 
            tbxSemester2.Location = new Point( 582, 518 );
            tbxSemester2.Name = "tbxSemester2";
            tbxSemester2.ReadOnly = true;
            tbxSemester2.Size = new Size( 210, 23 );
            tbxSemester2.TabStop = false;
            // 
            // btnClearSemester2
            // 
            btnClearSemester2.Location = new Point( 797, 517 );
            btnClearSemester2.Name = "btnClearSemester2";
            btnClearSemester2.Size = new Size( 75, 25 );
            btnClearSemester2.TabIndex = 3;
            btnClearSemester2.Text = "Clear";
            btnClearSemester2.Click += btnClearSemester2_Click;
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 716, 556 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 4;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 797, 556 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 75, 27 );
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            // 
            // TeamYear
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size( 884, 595 );
            Controls.Add( lblCharacter );
            Controls.Add( lblCharacterDescription );
            Controls.Add( grpStatus );
            Controls.Add( grpCompleted );
            Controls.Add( grpActivities );
            Controls.Add( grpDetails );
            Controls.Add( btnAddActivity );
            Controls.Add( lblLegend );
            Controls.Add( lblSemester1 );
            Controls.Add( tbxSemester1 );
            Controls.Add( btnClearSemester1 );
            Controls.Add( lblSemester2 );
            Controls.Add( tbxSemester2 );
            Controls.Add( btnClearSemester2 );
            Controls.Add( btnOk );
            Controls.Add( btnCancel );
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TeamYear";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Play year";
            grpStatus.ResumeLayout( false );
            grpCompleted.ResumeLayout( false );
            grpActivities.ResumeLayout( false );
            grpDetails.ResumeLayout( false );
            grpDetails.PerformLayout();
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private Label lblCharacter;
        private Label lblCharacterDescription;
        private GroupBox grpStatus;
        private ListBox lbxStatus;
        private GroupBox grpCompleted;
        private ListBox lbxCompleted;
        private GroupBox grpActivities;
        private ListView lvwActivities;
        private ColumnHeader colType;
        private ColumnHeader colCash;
        private ColumnHeader colTraits;
        private ColumnHeader colName;
        private GroupBox grpDetails;
        private TextBox tbxDetails;
        private Label lblSemester1;
        private TextBox tbxSemester1;
        private Button btnClearSemester1;
        private Label lblSemester2;
        private TextBox tbxSemester2;
        private Button btnClearSemester2;
        private Button btnAddActivity;
        private Label lblLegend;
        private Button btnOk;
        private Button btnCancel;
    }
}
