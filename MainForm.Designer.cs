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
			SuspendLayout();
			// 
			// btnCharacterCreator
			// 
			btnCharacterCreator.Location = new Point( 30, 30 );
			btnCharacterCreator.Name = "btnCharacterCreator";
			btnCharacterCreator.Size = new Size( 180, 40 );
			btnCharacterCreator.TabIndex = 0;
			btnCharacterCreator.Text = "Character creator";
			btnCharacterCreator.Click += btnCharacterCreator_Click;
			// 
			// btnEditBaseData
			// 
			btnEditBaseData.Location = new Point( 30, 80 );
			btnEditBaseData.Name = "btnEditBaseData";
			btnEditBaseData.Size = new Size( 180, 40 );
			btnEditBaseData.TabIndex = 1;
			btnEditBaseData.Text = "Edit base data";
			btnEditBaseData.Click += btnEditBaseData_Click;
			// 
			// frmMain
			// 
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size( 240, 150 );
			Controls.Add( btnEditBaseData );
			Controls.Add( btnCharacterCreator );
			FormBorderStyle = FormBorderStyle.FixedSingle;
			MaximizeBox = false;
			Name = "frmMain";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "SAD Character Creator";
			ResumeLayout( false );
		}

		#endregion

		private Button btnCharacterCreator;
		private Button btnEditBaseData;
	}
}
