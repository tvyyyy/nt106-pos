using BobaShop.CustomerApp.Controls;

namespace BobaShop.CustomerApp.Forms
{
    partial class CartForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlBanner = new Panel();
            lblSubTitle = new Label();
            lblTitle = new Label();
            pnlTableHeader = new Panel();
            lblColAction = new Label();
            lblColTotal = new Label();
            lblColPrice = new Label();
            lblColQty = new Label();
            lblColOption = new Label();
            lblColProduct = new Label();
            chkSelectAll = new CheckBox();
            flpCartItems = new FlowLayoutPanel();
            pnlNoteCard = new Panel();
            txtOrderNote = new TextBox();
            lblNoteHeader = new Label();
            pnlSummaryCard = new Panel();
            lblVoucherStatus = new Label();
            btnApplyVoucher = new RoundedButton();
            txtVoucherCode = new TextBox();
            lblVoucherTitle = new Label();
            lblFinalTotal = new Label();
            lblFinalTitle = new Label();
            pnlSummaryLine = new Panel();
            lblDiscount = new Label();
            lblDiscountTitle = new Label();
            lblSubtotal = new Label();
            lblSubtotalTitle = new Label();
            btnClearCart = new RoundedButton();
            btnUpdateCart = new RoundedButton();
            btnCheckout = new RoundedButton();
            pnlBanner.SuspendLayout();
            pnlTableHeader.SuspendLayout();
            pnlNoteCard.SuspendLayout();
            pnlSummaryCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBanner
            // 
            pnlBanner.BackColor = Color.FromArgb(221, 238, 209);
            pnlBanner.Controls.Add(lblSubTitle);
            pnlBanner.Controls.Add(lblTitle);
            pnlBanner.Dock = DockStyle.Top;
            pnlBanner.Location = new Point(0, 0);
            pnlBanner.Margin = new Padding(4, 4, 4, 4);
            pnlBanner.Name = "pnlBanner";
            pnlBanner.Size = new Size(1388, 140);
            pnlBanner.TabIndex = 0;
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubTitle.ForeColor = Color.FromArgb(65, 105, 58);
            lblSubTitle.Location = new Point(79, 76);
            lblSubTitle.Margin = new Padding(4, 0, 4, 0);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(351, 30);
            lblSubTitle.TabIndex = 2;
            lblSubTitle.Text = "Kiểm tra lại đơn hàng của bạn nhé!";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(38, 78, 35);
            lblTitle.Location = new Point(79, 13);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(212, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Giỏ hàng";
            // 
            // pnlTableHeader
            // 
            pnlTableHeader.BackColor = Color.FromArgb(74, 124, 68);
            pnlTableHeader.Controls.Add(lblColAction);
            pnlTableHeader.Controls.Add(lblColTotal);
            pnlTableHeader.Controls.Add(lblColPrice);
            pnlTableHeader.Controls.Add(lblColQty);
            pnlTableHeader.Controls.Add(lblColOption);
            pnlTableHeader.Controls.Add(lblColProduct);
            pnlTableHeader.Controls.Add(chkSelectAll);
            pnlTableHeader.Location = new Point(40, 158);
            pnlTableHeader.Margin = new Padding(4, 4, 4, 4);
            pnlTableHeader.Name = "pnlTableHeader";
            pnlTableHeader.Size = new Size(1306, 52);
            pnlTableHeader.TabIndex = 1;
            // 
            // lblColAction
            // 
            lblColAction.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblColAction.ForeColor = Color.White;
            lblColAction.Location = new Point(1144, 0);
            lblColAction.Margin = new Padding(4, 0, 4, 0);
            lblColAction.Name = "lblColAction";
            lblColAction.Size = new Size(119, 52);
            lblColAction.TabIndex = 6;
            lblColAction.Text = "Thao tác";
            lblColAction.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblColTotal
            // 
            lblColTotal.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Total;
            lblColTotal.ForeColor = Color.White;
            lblColTotal.Location = new Point(956, 0);
            lblColTotal.Margin = new Padding(4, 0, 4, 0);
            lblColTotal.Name = "lblColTotal";
            lblColTotal.Size = new Size(175, 52);
            lblColTotal.TabIndex = 5;
            lblColTotal.Text = "Thành tiền";
            lblColTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblColPrice
            // 
            lblColPrice.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Price;
            lblColPrice.ForeColor = Color.White;
            lblColPrice.Location = new Point(781, 0);
            lblColPrice.Margin = new Padding(4, 0, 4, 0);
            lblColPrice.Name = "lblColPrice";
            lblColPrice.Size = new Size(156, 52);
            lblColPrice.TabIndex = 4;
            lblColPrice.Text = "Đơn giá";
            lblColPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblColQty
            // 
            lblColQty.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblColQty.ForeColor = Color.White;
            lblColQty.Location = new Point(598, 0);
            lblColQty.Margin = new Padding(4, 0, 4, 0);
            lblColQty.Name = "lblColQty";
            lblColQty.Size = new Size(152, 52);
            lblColQty.TabIndex = 3;
            lblColQty.Text = "Số lượng";
            lblColQty.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblColOption
            // 
            lblColOption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblColOption.ForeColor = Color.White;
            lblColOption.Location = new Point(210, 0);
            lblColOption.Margin = new Padding(4, 0, 4, 0);
            lblColOption.Name = "lblColOption";
            lblColOption.Size = new Size(350, 52);
            lblColOption.TabIndex = 2;
            lblColOption.Text = "Thông tin tùy chọn";
            lblColOption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblColProduct
            // 
            lblColProduct.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblColProduct.ForeColor = Color.White;
            lblColProduct.Location = new Point(69, 0);
            lblColProduct.Margin = new Padding(4, 0, 4, 0);
            lblColProduct.Name = "lblColProduct";
            lblColProduct.Size = new Size(125, 52);
            lblColProduct.TabIndex = 1;
            lblColProduct.Text = "Sản phẩm";
            lblColProduct.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // chkSelectAll
            // 
            chkSelectAll.AutoSize = true;
            chkSelectAll.Checked = true;
            chkSelectAll.CheckState = CheckState.Checked;
            chkSelectAll.Location = new Point(28, 16);
            chkSelectAll.Margin = new Padding(4, 4, 4, 4);
            chkSelectAll.Name = "chkSelectAll";
            chkSelectAll.Size = new Size(22, 21);
            chkSelectAll.TabIndex = 0;
            chkSelectAll.UseVisualStyleBackColor = true;
            // 
            // flpCartItems
            // 
            flpCartItems.AutoScroll = true;
            flpCartItems.BackColor = Color.White;
            flpCartItems.FlowDirection = FlowDirection.TopDown;
            flpCartItems.Location = new Point(40, 210);
            flpCartItems.Margin = new Padding(4, 4, 4, 4);
            flpCartItems.Name = "flpCartItems";
            flpCartItems.Size = new Size(1306, 306);
            flpCartItems.TabIndex = 2;
            flpCartItems.WrapContents = false;
            // 
            // pnlNoteCard
            // 
            pnlNoteCard.BackColor = Color.FromArgb(228, 241, 217);
            pnlNoteCard.Controls.Add(txtOrderNote);
            pnlNoteCard.Controls.Add(lblNoteHeader);
            pnlNoteCard.Location = new Point(40, 538);
            pnlNoteCard.Margin = new Padding(4, 4, 4, 4);
            pnlNoteCard.Name = "pnlNoteCard";
            pnlNoteCard.Size = new Size(619, 219);
            pnlNoteCard.TabIndex = 3;
            // 
            // txtOrderNote
            // 
            txtOrderNote.BorderStyle = BorderStyle.FixedSingle;
            txtOrderNote.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOrderNote.Location = new Point(20, 58);
            txtOrderNote.Margin = new Padding(4, 4, 4, 4);
            txtOrderNote.Multiline = true;
            txtOrderNote.Name = "txtOrderNote";
            txtOrderNote.PlaceholderText = "Nhập ghi chú cho đơn hàng (ví dụ: giao tại bàn 05, lấy ống hút giấy...)";
            txtOrderNote.Size = new Size(577, 140);
            txtOrderNote.TabIndex = 1;
            // 
            // lblNoteHeader
            // 
            lblNoteHeader.AutoSize = true;
            lblNoteHeader.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNoteHeader.ForeColor = Color.FromArgb(38, 78, 35);
            lblNoteHeader.Location = new Point(20, 15);
            lblNoteHeader.Margin = new Padding(4, 0, 4, 0);
            lblNoteHeader.Name = "lblNoteHeader";
            lblNoteHeader.Size = new Size(231, 30);
            lblNoteHeader.TabIndex = 0;
            lblNoteHeader.Text = "✎  Ghi chú đơn hàng";
            // 
            // pnlSummaryCard
            // 
            pnlSummaryCard.BackColor = Color.FromArgb(228, 241, 217);
            pnlSummaryCard.Controls.Add(lblVoucherStatus);
            pnlSummaryCard.Controls.Add(btnApplyVoucher);
            pnlSummaryCard.Controls.Add(txtVoucherCode);
            pnlSummaryCard.Controls.Add(lblVoucherTitle);
            pnlSummaryCard.Controls.Add(lblFinalTotal);
            pnlSummaryCard.Controls.Add(lblFinalTitle);
            pnlSummaryCard.Controls.Add(pnlSummaryLine);
            pnlSummaryCard.Controls.Add(lblDiscount);
            pnlSummaryCard.Controls.Add(lblDiscountTitle);
            pnlSummaryCard.Controls.Add(lblSubtotal);
            pnlSummaryCard.Controls.Add(lblSubtotalTitle);
            pnlSummaryCard.Location = new Point(684, 538);
            pnlSummaryCard.Margin = new Padding(4, 4, 4, 4);
            pnlSummaryCard.Name = "pnlSummaryCard";
            pnlSummaryCard.Size = new Size(662, 219);
            pnlSummaryCard.TabIndex = 4;
            // 
            // lblVoucherStatus
            // 
            lblVoucherStatus.AutoSize = true;
            lblVoucherStatus.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(8.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblVoucherStatus.ForeColor = Color.FromArgb(65, 115, 58);
            lblVoucherStatus.Location = new Point(178, 58);
            lblVoucherStatus.Margin = new Padding(4, 0, 4, 0);
            lblVoucherStatus.Name = "lblVoucherStatus";
            lblVoucherStatus.Size = new Size(0, 23);
            lblVoucherStatus.TabIndex = 10;
            // 
            // btnApplyVoucher
            // 
            btnApplyVoucher.BackColor = Color.FromArgb(74, 124, 68);
            btnApplyVoucher.BorderRadius = 10;
            btnApplyVoucher.Cursor = Cursors.Hand;
            btnApplyVoucher.FlatAppearance.BorderSize = 0;
            btnApplyVoucher.FlatStyle = FlatStyle.Flat;
            btnApplyVoucher.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnApplyVoucher.ForeColor = Color.White;
            btnApplyVoucher.Location = new Point(515, 14);
            btnApplyVoucher.Margin = new Padding(4, 4, 4, 4);
            btnApplyVoucher.Name = "btnApplyVoucher";
            btnApplyVoucher.Size = new Size(122, 40);
            btnApplyVoucher.TabIndex = 9;
            btnApplyVoucher.Text = "Áp dụng";
            btnApplyVoucher.UseVisualStyleBackColor = false;
            // 
            // txtVoucherCode
            // 
            txtVoucherCode.BorderStyle = BorderStyle.FixedSingle;
            txtVoucherCode.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtVoucherCode.Location = new Point(178, 15);
            txtVoucherCode.Margin = new Padding(4, 4, 4, 4);
            txtVoucherCode.Name = "txtVoucherCode";
            txtVoucherCode.PlaceholderText = "Nhập mã giảm giá...";
            txtVoucherCode.Size = new Size(327, 34);
            txtVoucherCode.TabIndex = 8;
            // 
            // lblVoucherTitle
            // 
            lblVoucherTitle.AutoSize = true;
            lblVoucherTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVoucherTitle.ForeColor = Color.FromArgb(38, 78, 35);
            lblVoucherTitle.Location = new Point(22, 19);
            lblVoucherTitle.Margin = new Padding(4, 0, 4, 0);
            lblVoucherTitle.Name = "lblVoucherTitle";
            lblVoucherTitle.Size = new Size(148, 28);
            lblVoucherTitle.TabIndex = 7;
            lblVoucherTitle.Text = "🎟 Mã ưu đãi:";
            // 
            // lblFinalTotal
            // 
            lblFinalTotal.BackColor = Color.FromArgb(62, 112, 56);
            lblFinalTotal.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Total;
            lblFinalTotal.ForeColor = Color.White;
            lblFinalTotal.Location = new Point(394, 158);
            lblFinalTotal.Margin = new Padding(4, 0, 4, 0);
            lblFinalTotal.Name = "lblFinalTotal";
            lblFinalTotal.Size = new Size(244, 48);
            lblFinalTotal.TabIndex = 6;
            lblFinalTotal.Text = "0đ";
            lblFinalTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFinalTitle
            // 
            lblFinalTitle.AutoSize = true;
            lblFinalTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFinalTitle.ForeColor = Color.FromArgb(38, 78, 35);
            lblFinalTitle.Location = new Point(22, 165);
            lblFinalTitle.Margin = new Padding(4, 0, 4, 0);
            lblFinalTitle.Name = "lblFinalTitle";
            lblFinalTitle.Size = new Size(291, 30);
            lblFinalTitle.TabIndex = 5;
            lblFinalTitle.Text = "💳  Thành tiền thanh toán:";
            // 
            // pnlSummaryLine
            // 
            pnlSummaryLine.BackColor = Color.FromArgb(190, 214, 178);
            pnlSummaryLine.Location = new Point(22, 148);
            pnlSummaryLine.Margin = new Padding(4, 4, 4, 4);
            pnlSummaryLine.Name = "pnlSummaryLine";
            pnlSummaryLine.Size = new Size(615, 1);
            pnlSummaryLine.TabIndex = 4;
            // 
            // lblDiscount
            // 
            lblDiscount.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiscount.ForeColor = Color.FromArgb(180, 60, 50);
            lblDiscount.Location = new Point(400, 112);
            lblDiscount.Margin = new Padding(4, 0, 4, 0);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(238, 30);
            lblDiscount.TabIndex = 3;
            lblDiscount.Text = "0đ";
            lblDiscount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDiscountTitle
            // 
            lblDiscountTitle.AutoSize = true;
            lblDiscountTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiscountTitle.ForeColor = Color.FromArgb(55, 88, 50);
            lblDiscountTitle.Location = new Point(22, 112);
            lblDiscountTitle.Margin = new Padding(4, 0, 4, 0);
            lblDiscountTitle.Name = "lblDiscountTitle";
            lblDiscountTitle.Size = new Size(145, 30);
            lblDiscountTitle.TabIndex = 2;
            lblDiscountTitle.Text = "🎁  Giảm giá:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Total;
            lblSubtotal.ForeColor = Color.FromArgb(38, 78, 35);
            lblSubtotal.Location = new Point(388, 78);
            lblSubtotal.Margin = new Padding(4, 0, 4, 0);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(250, 32);
            lblSubtotal.TabIndex = 1;
            lblSubtotal.Text = "0đ";
            lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSubtotalTitle
            // 
            lblSubtotalTitle.AutoSize = true;
            lblSubtotalTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Total;
            lblSubtotalTitle.ForeColor = Color.FromArgb(55, 88, 50);
            lblSubtotalTitle.Location = new Point(22, 80);
            lblSubtotalTitle.Margin = new Padding(4, 0, 4, 0);
            lblSubtotalTitle.Name = "lblSubtotalTitle";
            lblSubtotalTitle.Size = new Size(212, 30);
            lblSubtotalTitle.TabIndex = 0;
            lblSubtotalTitle.Text = "🏷  Tổng tiền hàng:";
            // 
            // btnClearCart
            // 
            btnClearCart.BackColor = Color.FromArgb(228, 241, 217);
            btnClearCart.BorderRadius = 22;
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.FlatAppearance.BorderColor = Color.FromArgb(145, 180, 130);
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnClearCart.ForeColor = Color.FromArgb(38, 78, 35);
            btnClearCart.Location = new Point(138, 778);
            btnClearCart.Margin = new Padding(4, 4, 4, 4);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(294, 62);
            btnClearCart.TabIndex = 5;
            btnClearCart.Text = "🗑  Xóa giỏ hàng";
            btnClearCart.UseVisualStyleBackColor = false;
            // 
            // btnUpdateCart
            // 
            btnUpdateCart.BackColor = Color.FromArgb(228, 241, 217);
            btnUpdateCart.BorderRadius = 22;
            btnUpdateCart.Cursor = Cursors.Hand;
            btnUpdateCart.FlatAppearance.BorderColor = Color.FromArgb(145, 180, 130);
            btnUpdateCart.FlatStyle = FlatStyle.Flat;
            btnUpdateCart.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnUpdateCart.ForeColor = Color.FromArgb(38, 78, 35);
            btnUpdateCart.Location = new Point(531, 778);
            btnUpdateCart.Margin = new Padding(4, 4, 4, 4);
            btnUpdateCart.Name = "btnUpdateCart";
            btnUpdateCart.Size = new Size(319, 62);
            btnUpdateCart.TabIndex = 6;
            btnUpdateCart.Text = "↻  Tiếp tục chọn món";
            btnUpdateCart.UseVisualStyleBackColor = false;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.FromArgb(58, 108, 52);
            btnCheckout.BorderRadius = 22;
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(956, 778);
            btnCheckout.Margin = new Padding(4, 4, 4, 4);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(344, 62);
            btnCheckout.TabIndex = 7;
            btnCheckout.Text = "💳  Thanh toán  ➔";
            btnCheckout.UseVisualStyleBackColor = false;
            // 
            // CartForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(239, 247, 232);
            ClientSize = new Size(1388, 862);
            Controls.Add(btnCheckout);
            Controls.Add(btnUpdateCart);
            Controls.Add(btnClearCart);
            Controls.Add(pnlSummaryCard);
            Controls.Add(pnlNoteCard);
            Controls.Add(flpCartItems);
            Controls.Add(pnlTableHeader);
            Controls.Add(pnlBanner);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            Name = "CartForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Giỏ hàng - Drink Management POS";
            pnlBanner.ResumeLayout(false);
            pnlBanner.PerformLayout();
            pnlTableHeader.ResumeLayout(false);
            pnlTableHeader.PerformLayout();
            pnlNoteCard.ResumeLayout(false);
            pnlNoteCard.PerformLayout();
            pnlSummaryCard.ResumeLayout(false);
            pnlSummaryCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBanner;
        private Label lblTitle;
        private Label lblSubTitle;
        private Panel pnlTableHeader;
        private CheckBox chkSelectAll;
        private Label lblColProduct;
        private Label lblColOption;
        private Label lblColQty;
        private Label lblColPrice;
        private Label lblColTotal;
        private Label lblColAction;
        private FlowLayoutPanel flpCartItems;
        private Panel pnlNoteCard;
        private Label lblNoteHeader;
        private TextBox txtOrderNote;
        private Panel pnlSummaryCard;
        private Label lblSubtotalTitle;
        private Label lblSubtotal;
        private Label lblDiscountTitle;
        private Label lblDiscount;
        private Panel pnlSummaryLine;
        private Label lblFinalTitle;
        private Label lblFinalTotal;
        private Label lblVoucherTitle;
        private TextBox txtVoucherCode;
        private RoundedButton btnApplyVoucher;
        private Label lblVoucherStatus;
        private RoundedButton btnClearCart;
        private RoundedButton btnUpdateCart;
        private RoundedButton btnCheckout;
    }
}