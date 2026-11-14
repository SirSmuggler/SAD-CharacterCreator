namespace SAD_Character_Creator
{
    partial class EquipmentShop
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
            lblTreasury = new Label();
            lblTreasuryValue = new Label();
            grpShop = new GroupBox();
            lbxShop = new ListBox();
            btnBuy = new Button();
            grpDetails = new GroupBox();
            tbxDetails = new TextBox();
            grpOwned = new GroupBox();
            lbxOwned = new ListBox();
            btnReturn = new Button();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            btnOk = new Button();
            btnCancel = new Button();
            grpShop.SuspendLayout();
            grpDetails.SuspendLayout();
            grpOwned.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // lblTreasury
            // 
            lblTreasury.AutoSize = true;
            lblTreasury.Font = new Font( Font, FontStyle.Bold );
            lblTreasury.Location = new Point( 12, 15 );
            lblTreasury.Name = "lblTreasury";
            lblTreasury.Text = "Team treasury:";
            // 
            // lblTreasuryValue
            // 
            lblTreasuryValue.AutoSize = true;
            lblTreasuryValue.Font = new Font( Font, FontStyle.Bold );
            lblTreasuryValue.Location = new Point( 115, 15 );
            lblTreasuryValue.Name = "lblTreasuryValue";
            lblTreasuryValue.Text = "0";
            // 
            // grpShop
            // 
            grpShop.Controls.Add( lbxShop );
            grpShop.Location = new Point( 12, 42 );
            grpShop.Name = "grpShop";
            grpShop.Size = new Size( 260, 400 );
            grpShop.TabIndex = 0;
            grpShop.TabStop = false;
            grpShop.Text = "Equipment for sale";
            // 
            // lbxShop
            // 
            lbxShop.Dock = DockStyle.Fill;
            lbxShop.FormattingEnabled = true;
            lbxShop.Name = "lbxShop";
            lbxShop.TabIndex = 0;
            // 
            // btnBuy
            // 
            btnBuy.Location = new Point( 12, 450 );
            btnBuy.Name = "btnBuy";
            btnBuy.Size = new Size( 260, 27 );
            btnBuy.TabIndex = 1;
            btnBuy.Text = "Buy";
            btnBuy.Click += btnBuy_Click;
            // 
            // grpDetails
            // 
            grpDetails.Controls.Add( tbxDetails );
            grpDetails.Location = new Point( 284, 42 );
            grpDetails.Name = "grpDetails";
            grpDetails.Size = new Size( 316, 400 );
            grpDetails.TabStop = false;
            grpDetails.Text = "Equipment details";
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
            // grpOwned
            // 
            grpOwned.Controls.Add( lbxOwned );
            grpOwned.Location = new Point( 612, 42 );
            grpOwned.Name = "grpOwned";
            grpOwned.Size = new Size( 260, 400 );
            grpOwned.TabIndex = 3;
            grpOwned.TabStop = false;
            grpOwned.Text = "Team equipment";
            // 
            // lbxOwned
            // 
            lbxOwned.Dock = DockStyle.Fill;
            lbxOwned.FormattingEnabled = true;
            lbxOwned.Name = "lbxOwned";
            lbxOwned.TabIndex = 0;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point( 612, 450 );
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size( 260, 27 );
            btnReturn.TabIndex = 4;
            btnReturn.Text = "Return (full refund)";
            btnReturn.Click += btnReturn_Click;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point( 284, 456 );
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Text = "Quantity to buy or return:";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point( 440, 452 );
            nudQuantity.Minimum = new decimal( new int[] { 1, 0, 0, 0 } );
            nudQuantity.Maximum = new decimal( new int[] { 10000, 0, 0, 0 } );
            nudQuantity.Value = new decimal( new int[] { 1, 0, 0, 0 } );
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size( 80, 23 );
            nudQuantity.TabIndex = 2;
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 716, 492 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 5;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 797, 492 );
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size( 75, 27 );
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            // 
            // EquipmentShop
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF( 7F, 15F );
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size( 884, 531 );
            Controls.Add( lblTreasury );
            Controls.Add( lblTreasuryValue );
            Controls.Add( grpShop );
            Controls.Add( btnBuy );
            Controls.Add( grpDetails );
            Controls.Add( grpOwned );
            Controls.Add( btnReturn );
            Controls.Add( lblQuantity );
            Controls.Add( nudQuantity );
            Controls.Add( btnOk );
            Controls.Add( btnCancel );
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EquipmentShop";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Equipment shop";
            grpShop.ResumeLayout( false );
            grpDetails.ResumeLayout( false );
            grpDetails.PerformLayout();
            grpOwned.ResumeLayout( false );
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout( false );
            PerformLayout();
        }

        #endregion

        private Label lblTreasury;
        private Label lblTreasuryValue;
        private GroupBox grpShop;
        private ListBox lbxShop;
        private Button btnBuy;
        private GroupBox grpDetails;
        private TextBox tbxDetails;
        private GroupBox grpOwned;
        private ListBox lbxOwned;
        private Button btnReturn;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private Button btnOk;
        private Button btnCancel;
    }
}
