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
            btnCharacterCreator = new Button();
            btnEditBaseData = new Button();
            grpInfo = new GroupBox();
            lblInfo = new Label();
            grpInfo.SuspendLayout();
            SuspendLayout();
            // 
            // btnCharacterCreator
            // 
            btnCharacterCreator.Location = new Point( 389, 40 );
            btnCharacterCreator.Margin = new Padding( 3, 4, 3, 4 );
            btnCharacterCreator.Name = "btnCharacterCreator";
            btnCharacterCreator.Size = new Size( 206, 53 );
            btnCharacterCreator.TabIndex = 0;
            btnCharacterCreator.Text = "Character creator";
            btnCharacterCreator.Click += btnCharacterCreator_Click;
            // 
            // btnEditBaseData
            // 
            btnEditBaseData.Location = new Point( 389, 107 );
            btnEditBaseData.Margin = new Padding( 3, 4, 3, 4 );
            btnEditBaseData.Name = "btnEditBaseData";
            btnEditBaseData.Size = new Size( 206, 53 );
            btnEditBaseData.TabIndex = 1;
            btnEditBaseData.Text = "Edit base data";
            btnEditBaseData.Click += btnEditBaseData_Click;
            // 
            // grpInfo
            // 
            grpInfo.Controls.Add( lblInfo );
            grpInfo.Location = new Point( 23, 27 );
            grpInfo.Margin = new Padding( 3, 4, 3, 4 );
            grpInfo.Name = "grpInfo";
            grpInfo.Padding = new Padding( 11, 13, 11, 13 );
            grpInfo.Size = new Size( 343, 147 );
            grpInfo.TabIndex = 0;
            grpInfo.TabStop = false;
            grpInfo.Text = "About";
            // 
            // lblInfo
            // 
            lblInfo.Location = new Point( 11, 35 );
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size( 320, 112 );
            lblInfo.TabIndex = 0;
            lblInfo.Text = "This is the Stranded: Alien Dawn Character Creator app. It is intended to provide a fun and interactive way to design characters or teams of characters for the PC game \"Stranded: Alien Dawn\".";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF( 8F, 20F );
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size( 629, 200 );
            Controls.Add( grpInfo );
            Controls.Add( btnEditBaseData );
            Controls.Add( btnCharacterCreator );
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding( 3, 4, 3, 4 );
            MaximizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAD Character Creator";
            grpInfo.ResumeLayout( false );
            ResumeLayout( false );
        }

        #endregion

        private Button btnCharacterCreator;
		private Button btnEditBaseData;
		private GroupBox grpInfo;
		private Label lblInfo;
	}
}
