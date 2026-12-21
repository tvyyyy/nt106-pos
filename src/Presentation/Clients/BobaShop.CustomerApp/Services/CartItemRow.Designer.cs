using BobaShop.CustomerApp.Controls;

namespace BobaShop.CustomerApp.Services
{
    partial class CartItemRow
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            chkSelect = new CheckBox();
            picProduct = new PictureBox();
            lblProductName = new Label();
            lblOptions = new Label();
            btnMinus = new RoundedButton();
            lblQuantity = new Label();
            btnPlus = new RoundedButton();
            lblUnitPrice = new Label();
            lblTotalPrice = new Label();
            btnDelete = new RoundedButton();
            pnlBottomLine = new Panel();
            ((System.ComponentModel.ISupportInitialize)picProduct).BeginInit();
            SuspendLayout();
            // 
            // chkSelect
            // 
            chkSelect.AutoSize = true;
            chkSelect.Checked = true;
            chkSelect.CheckState = CheckState.Checked;
            chkSelect.Location = new Point(22, 46);
            chkSelect.Name = "chkSelect";
            chkSelect.Size = new Size(18, 17);
            chkSelect.TabIndex = 0;
            chkSelect.UseVisualStyleBackColor = true;
            // 
            // picProduct
            // 
            picProduct.BackColor = Color.FromArgb(245, 248, 242);
            picProduct.Location = new Point(62, 13);
            picProduct.Name = "picProduct";
            picProduct.Size = new Size(84, 84);
            picProduct.SizeMode = PictureBoxSizeMode.Zoom;
            picProduct.TabIndex = 1;
            picProduct.TabStop = false;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.ProductName;
            lblProductName.ForeColor = Color.FromArgb(46, 79, 43);
            lblProductName.Location = new Point(168, 12);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(165, 25);
            lblProductName.TabIndex = 2;
            lblProductName.Text = "Trà Sữa Trân Châu";
            // 
            // lblOptions
            // 
            lblOptions.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Description;
            lblOptions.ForeColor = Color.FromArgb(95, 108, 92);
            lblOptions.Location = new Point(168, 40);
            lblOptions.Name = "lblOptions";
            lblOptions.Size = new Size(295, 62);
            lblOptions.TabIndex = 3;
            lblOptions.Text = "Size: M | Đường: 70% | Đá: 50%\r\nTopping: Trân châu đen\r\nGhi chú: Không";
            // 
            // btnMinus
            // 
            btnMinus.BackColor = Color.FromArgb(92, 138, 71);
            btnMinus.BorderRadius = 16;
            btnMinus.Cursor = Cursors.Hand;
            btnMinus.FlatAppearance.BorderSize = 0;
            btnMinus.FlatStyle = FlatStyle.Flat;
            btnMinus.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnMinus.ForeColor = Color.White;
            btnMinus.Location = new Point(478, 38);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(34, 34);
            btnMinus.TabIndex = 4;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = false;
            // 
            // lblQuantity
            // 
            lblQuantity.BackColor = Color.FromArgb(245, 248, 242);
            lblQuantity.BorderStyle = BorderStyle.FixedSingle;
            lblQuantity.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantity.ForeColor = Color.FromArgb(46, 79, 43);
            lblQuantity.Location = new Point(518, 38);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(42, 34);
            lblQuantity.TabIndex = 5;
            lblQuantity.Text = "1";
            lblQuantity.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPlus
            // 
            btnPlus.BackColor = Color.FromArgb(92, 138, 71);
            btnPlus.BorderRadius = 16;
            btnPlus.Cursor = Cursors.Hand;
            btnPlus.FlatAppearance.BorderSize = 0;
            btnPlus.FlatStyle = FlatStyle.Flat;
            btnPlus.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnPlus.ForeColor = Color.White;
            btnPlus.Location = new Point(566, 38);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(34, 34);
            btnPlus.TabIndex = 6;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = false;
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Price;
            lblUnitPrice.ForeColor = Color.FromArgb(65, 83, 62);
            lblUnitPrice.Location = new Point(625, 38);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(125, 34);
            lblUnitPrice.TabIndex = 7;
            lblUnitPrice.Text = "45.000đ";
            lblUnitPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Total;
            lblTotalPrice.ForeColor = Color.FromArgb(46, 107, 46);
            lblTotalPrice.Location = new Point(765, 38);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(140, 34);
            lblTotalPrice.TabIndex = 8;
            lblTotalPrice.Text = "45.000đ";
            lblTotalPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(236, 244, 230);
            btnDelete.BorderRadius = 18;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnDelete.ForeColor = Color.FromArgb(180, 60, 50);
            btnDelete.Location = new Point(942, 36);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(38, 38);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "✕";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // pnlBottomLine
            // 
            pnlBottomLine.BackColor = Color.FromArgb(224, 235, 218);
            pnlBottomLine.Dock = DockStyle.Bottom;
            pnlBottomLine.Location = new Point(0, 109);
            pnlBottomLine.Name = "pnlBottomLine";
            pnlBottomLine.Size = new Size(1025, 1);
            pnlBottomLine.TabIndex = 10;
            // 
            // CartItemRow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlBottomLine);
            Controls.Add(btnDelete);
            Controls.Add(lblTotalPrice);
            Controls.Add(lblUnitPrice);
            Controls.Add(btnPlus);
            Controls.Add(lblQuantity);
            Controls.Add(btnMinus);
            Controls.Add(lblOptions);
            Controls.Add(lblProductName);
            Controls.Add(picProduct);
            Controls.Add(chkSelect);
            Margin = new Padding(0);
            Name = "CartItemRow";
            Size = new Size(1025, 110);
            ((System.ComponentModel.ISupportInitialize)picProduct).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkSelect;
        private PictureBox picProduct;
        private Label lblProductName;
        private Label lblOptions;
        private RoundedButton btnMinus;
        private Label lblQuantity;
        private RoundedButton btnPlus;
        private Label lblUnitPrice;
        private Label lblTotalPrice;
        private RoundedButton btnDelete;
        private Panel pnlBottomLine;
    }
}