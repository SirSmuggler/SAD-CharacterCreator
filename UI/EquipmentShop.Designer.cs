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
            lblHint = new Label();
            grpShop = new GroupBox();
            lvwShop = new ListView();
            colCategory = new ColumnHeader();
            colName = new ColumnHeader();
            colCost = new ColumnHeader();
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
            // lblHint
            // 
            lblHint.AutoEllipsis = true;
            lblHint.Font = new Font( Font, FontStyle.Italic );
            lblHint.Location = new Point( 220, 8 );
            lblHint.Name = "lblHint";
            lblHint.Size = new Size( 812, 32 );
            // 
            // grpShop
            // 
            grpShop.Controls.Add( lvwShop );
            grpShop.Location = new Point( 12, 42 );
            grpShop.Name = "grpShop";
            grpShop.Size = new Size( 420, 400 );
            grpShop.TabIndex = 0;
            grpShop.TabStop = false;
            grpShop.Text = "Equipment for sale";
            // 
            // lvwShop
            // 
            lvwShop.Columns.AddRange( new ColumnHeader[] { colCategory, colName, colCost } );
            lvwShop.Dock = DockStyle.Fill;
            lvwShop.FullRowSelect = true;
            lvwShop.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvwShop.HideSelection = false;
            lvwShop.MultiSelect = false;
            lvwShop.Name = "lvwShop";
            lvwShop.TabIndex = 0;
            lvwShop.View = View.Details;
            // 
            // colCategory
            // 
            colCategory.Text = "Category";
            colCategory.Width = 90;
            // 
            // colName
            // 
            colName.Text = "Name";
            colName.Width = 210;
            // 
            // colCost
            // 
            colCost.Text = "Cost";
            colCost.TextAlign = HorizontalAlignment.Right;
            colCost.Width = 85;
            // 
            // btnBuy
            // 
            btnBuy.Location = new Point( 12, 450 );
            btnBuy.Name = "btnBuy";
            btnBuy.Size = new Size( 420, 27 );
            btnBuy.TabIndex = 1;
            btnBuy.Text = "Bulk buy (quantity)";
            btnBuy.Click += btnBuy_Click;
            // 
            // grpDetails
            // 
            grpDetails.Controls.Add( tbxDetails );
            grpDetails.Location = new Point( 444, 42 );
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
            grpOwned.Location = new Point( 772, 42 );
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
            btnReturn.Location = new Point( 772, 450 );
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size( 260, 27 );
            btnReturn.TabIndex = 4;
            btnReturn.Text = "Bulk return (quantity, full refund)";
            btnReturn.Click += btnReturn_Click;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point( 444, 456 );
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Text = "Quantity to buy or return:";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point( 600, 452 );
            nudQuantity.Minimum = new decimal( new int[] { 1, 0, 0, 0 } );
            nudQuantity.Maximum = new decimal( new int[] { 10000, 0, 0, 0 } );
            nudQuantity.Value = new decimal( new int[] { 1, 0, 0, 0 } );
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size( 80, 23 );
            nudQuantity.TabIndex = 2;
            // 
            // btnOk
            // 
            btnOk.Location = new Point( 876, 492 );
            btnOk.Name = "btnOk";
            btnOk.Size = new Size( 75, 27 );
            btnOk.TabIndex = 5;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point( 957, 492 );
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
            ClientSize = new Size( 1044, 531 );
            Controls.Add( lblTreasury );
            Controls.Add( lblTreasuryValue );
            Controls.Add( lblHint );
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
        private Label lblHint;
        private Label lblTreasuryValue;
        private GroupBox grpShop;
        private ListView lvwShop;
        private ColumnHeader colCategory;
        private ColumnHeader colName;
        private ColumnHeader colCost;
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
