namespace SAD_Character_Creator
{
    partial class CharacterCreator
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
            btnEditCharacter = new Button();
            btnTeam = new Button();
            SuspendLayout();
            // 
            // btnEditCharacter
            // 
            btnEditCharacter.Location = new Point( 30, 30 );
            btnEditCharacter.Name = "btnEditCharacter";
            btnEditCharacter.Size = new Size( 180, 40 );
            btnEditCharacter.TabIndex = 0;
            btnEditCharacter.Text = "Create character";
            btnEditCharacter.Click += btnEditCharacter_Click;
            // 
            // btnTeam
            // 
            btnTeam.Location = new Point( 30, 80 );
            btnTeam.Name = "btnTeam";
            btnTeam.Size = new Size( 180, 40 );
            btnTeam.TabIndex = 1;
            btnTeam.Text = "Team";
            btnTeam.Click += btnTeam_Click;
            // 
            // CharacterCreator
            // 
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size( 240, 150 );
            Controls.Add( btnTeam );
            Controls.Add( btnEditCharacter );
            Name = "CharacterCreator";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Character creator";
            ResumeLayout( false );
        }

        #endregion

        private Button btnEditCharacter;
        private Button btnTeam;
    }
}
