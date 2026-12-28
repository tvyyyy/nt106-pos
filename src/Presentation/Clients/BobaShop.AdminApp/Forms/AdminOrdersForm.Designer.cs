using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using Font = System.Drawing.Font;
using static System.Net.Mime.MediaTypeNames;


namespace BobaShop.AdminApp.Forms.Orders
{
    partial class AdminOrdersForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Button btnRefresh = null!;

        private Panel pnlBody = null!;
        private Panel pnlLeftCard = null!;
        private Panel pnlLeftTop = null!;
        private TextBox txtSearch = null!;
        private ComboBox cboStatusFilter = null!;
        private FlowLayoutPanel flpOrders = null!;

        private Panel pnlRightColumn = null!;
        private Panel pnlSummaryCard = null!;
        private Label lblOrderIdCaption = null!;
        private Label lblOrderIdValue = null!;
        private Label lblCustomerCaption = null!;
        private Label lblCustomerValue = null!;
        private Label lblDateCaption = null!;
        private Label lblDateValue = null!;
        private Label lblTotalCaption = null!;
        private Label lblTotalValue = null!;
        private Label lblStatusCaption = null!;
        private Label lblStatusBadge = null!;
        private Label lblOrderMeta = null!;

        private Panel pnlItemsCard = null!;
        private Label lblItemsHeader = null!;
        private FlowLayoutPanel flpOrderItems = null!;

        private Panel pnlBottomActions = null!;
        private Button btnAdvanceStatus = null!;
        private Button btnCancelOrder = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            btnRefresh = new Button();
            lblTitle = new Label();
            pnlBody = new Panel();
            pnlRightColumn = new Panel();
            pnlItemsCard = new Panel();
            flpOrderItems = new FlowLayoutPanel();
            lblItemsHeader = new Label();
            pnlSummaryCard = new Panel();
            lblOrderMeta = new Label();
            lblStatusBadge = new Label();
            lblStatusCaption = new Label();
            lblTotalValue = new Label();
            lblTotalCaption = new Label();
            lblDateValue = new Label();
            lblDateCaption = new Label();
            lblCustomerValue = new Label();
            lblCustomerCaption = new Label();
            lblOrderIdValue = new Label();
            lblOrderIdCaption = new Label();
            pnlBottomActions = new Panel();
            btnCancelOrder = new Button();
            btnAdvanceStatus = new Button();
            pnlLeftCard = new Panel();
            flpOrders = new FlowLayoutPanel();
            pnlLeftTop = new Panel();
            cboStatusFilter = new ComboBox();
            txtSearch = new TextBox();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlRightColumn.SuspendLayout();
            pnlItemsCard.SuspendLayout();
            pnlSummaryCard.SuspendLayout();
            pnlBottomActions.SuspendLayout();
            pnlLeftCard.SuspendLayout();
            pnlLeftTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnRefresh);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(4, 5, 4, 5);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(23, 13, 23, 13);
            pnlHeader.Size = new Size(1714, 83);
            pnlHeader.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(245, 246, 248);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Dock = DockStyle.Right;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(215, 218, 224);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnRefresh.ForeColor = Color.FromArgb(40, 44, 50);
            btnRefresh.Location = new Point(1520, 13);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(171, 57);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "↻  Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Surface;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(28, 32, 36);
            lblTitle.ImageAlign = ContentAlignment.TopCenter;
            lblTitle.Location = new Point(23, 13);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1668, 57);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📋  QUẢN LÝ ĐƠN HÀNG";
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(245, 246, 248);
            pnlBody.Controls.Add(pnlRightColumn);
            pnlBody.Controls.Add(pnlLeftCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 83);
            pnlBody.Margin = new Padding(4, 5, 4, 5);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(17, 20, 17, 20);
            pnlBody.Size = new Size(1714, 917);
            pnlBody.TabIndex = 1;
            // 
            // pnlRightColumn
            // 
            pnlRightColumn.BackColor = Color.FromArgb(245, 246, 248);
            pnlRightColumn.Controls.Add(pnlItemsCard);
            pnlRightColumn.Controls.Add(pnlSummaryCard);
            pnlRightColumn.Controls.Add(pnlBottomActions);
            pnlRightColumn.Dock = DockStyle.Fill;
            pnlRightColumn.Location = new Point(538, 20);
            pnlRightColumn.Margin = new Padding(4, 5, 4, 5);
            pnlRightColumn.Name = "pnlRightColumn";
            pnlRightColumn.Padding = new Padding(17, 0, 0, 0);
            pnlRightColumn.Size = new Size(1159, 877);
            pnlRightColumn.TabIndex = 1;
            // 
            // pnlItemsCard
            // 
            pnlItemsCard.BackColor = Color.FromArgb(236, 238, 241);
            pnlItemsCard.Controls.Add(flpOrderItems);
            pnlItemsCard.Controls.Add(lblItemsHeader);
            pnlItemsCard.Dock = DockStyle.Fill;
            pnlItemsCard.Location = new Point(17, 210);
            pnlItemsCard.Margin = new Padding(4, 5, 4, 5);
            pnlItemsCard.Name = "pnlItemsCard";
            pnlItemsCard.Padding = new Padding(1, 2, 1, 2);
            pnlItemsCard.Size = new Size(1142, 574);
            pnlItemsCard.TabIndex = 1;
            // 
            // flpOrderItems
            // 
            flpOrderItems.AutoScroll = true;
            flpOrderItems.BackColor = Color.FromArgb(236, 238, 241);
            flpOrderItems.Dock = DockStyle.Fill;
            flpOrderItems.FlowDirection = FlowDirection.TopDown;
            flpOrderItems.Location = new Point(1, 65);
            flpOrderItems.Margin = new Padding(0);
            flpOrderItems.Name = "flpOrderItems";
            flpOrderItems.Size = new Size(1140, 507);
            flpOrderItems.TabIndex = 0;
            flpOrderItems.WrapContents = false;
            // 
            // lblItemsHeader
            // 
            lblItemsHeader.BackColor = Color.White;
            lblItemsHeader.Dock = DockStyle.Top;
            lblItemsHeader.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, FontStyle.Bold);
            lblItemsHeader.ForeColor = Color.FromArgb(28, 32, 36);
            lblItemsHeader.Location = new Point(1, 2);
            lblItemsHeader.Margin = new Padding(4, 0, 4, 0);
            lblItemsHeader.Name = "lblItemsHeader";
            lblItemsHeader.Padding = new Padding(26, 0, 0, 0);
            lblItemsHeader.Size = new Size(1140, 63);
            lblItemsHeader.TabIndex = 1;
            lblItemsHeader.Text = "Danh sách món trong đơn";
            lblItemsHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSummaryCard
            // 
            pnlSummaryCard.BackColor = Color.White;
            pnlSummaryCard.Controls.Add(lblOrderMeta);
            pnlSummaryCard.Controls.Add(lblStatusBadge);
            pnlSummaryCard.Controls.Add(lblStatusCaption);
            pnlSummaryCard.Controls.Add(lblTotalValue);
            pnlSummaryCard.Controls.Add(lblTotalCaption);
            pnlSummaryCard.Controls.Add(lblDateValue);
            pnlSummaryCard.Controls.Add(lblDateCaption);
            pnlSummaryCard.Controls.Add(lblCustomerValue);
            pnlSummaryCard.Controls.Add(lblCustomerCaption);
            pnlSummaryCard.Controls.Add(lblOrderIdValue);
            pnlSummaryCard.Controls.Add(lblOrderIdCaption);
            pnlSummaryCard.Dock = DockStyle.Top;
            pnlSummaryCard.Location = new Point(17, 0);
            pnlSummaryCard.Margin = new Padding(4, 5, 4, 5);
            pnlSummaryCard.Name = "pnlSummaryCard";
            pnlSummaryCard.Size = new Size(1142, 210);
            pnlSummaryCard.TabIndex = 0;
            // 
            // lblOrderMeta
            // 
            lblOrderMeta.AutoSize = true;
            lblOrderMeta.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F);
            lblOrderMeta.ForeColor = Color.FromArgb(75, 82, 92);
            lblOrderMeta.Location = new Point(29, 153);
            lblOrderMeta.Margin = new Padding(4, 0, 4, 0);
            lblOrderMeta.Name = "lblOrderMeta";
            lblOrderMeta.Size = new Size(513, 25);
            lblOrderMeta.TabIndex = 0;
            lblOrderMeta.Text = "Hình thức: Dùng tại quán (Bàn 04)   •   Thanh toán: Tiền mặt";
            // 
            // lblStatusBadge
            // 
            lblStatusBadge.BackColor = Color.FromArgb(254, 243, 199);
            lblStatusBadge.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.2F, FontStyle.Bold);
            lblStatusBadge.ForeColor = Color.FromArgb(146, 64, 14);
            lblStatusBadge.Location = new Point(843, 78);
            lblStatusBadge.Margin = new Padding(4, 0, 4, 0);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Size = new Size(209, 47);
            lblStatusBadge.TabIndex = 1;
            lblStatusBadge.Text = "Chờ xác nhận";
            lblStatusBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatusCaption
            // 
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F);
            lblStatusCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblStatusCaption.Location = new Point(736, 87);
            lblStatusCaption.Margin = new Padding(4, 0, 4, 0);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.Size = new Size(100, 25);
            lblStatusCaption.TabIndex = 2;
            lblStatusCaption.Text = "Trạng thái:";
            // 
            // lblTotalValue
            // 
            lblTotalValue.AutoSize = true;
            lblTotalValue.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Total;
            lblTotalValue.ForeColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            lblTotalValue.Location = new Point(160, 80);
            lblTotalValue.Margin = new Padding(4, 0, 4, 0);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(108, 35);
            lblTotalValue.TabIndex = 3;
            lblTotalValue.Text = "95.000đ";
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Total;
            lblTotalCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblTotalCaption.Location = new Point(29, 87);
            lblTotalCaption.Margin = new Padding(4, 0, 4, 0);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(96, 25);
            lblTotalCaption.TabIndex = 4;
            lblTotalCaption.Text = "Tổng tiền:";
            // 
            // lblDateValue
            // 
            lblDateValue.AutoSize = true;
            lblDateValue.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F);
            lblDateValue.ForeColor = Color.FromArgb(28, 32, 36);
            lblDateValue.Location = new Point(843, 22);
            lblDateValue.Margin = new Padding(4, 0, 4, 0);
            lblDateValue.Name = "lblDateValue";
            lblDateValue.Size = new Size(169, 28);
            lblDateValue.TabIndex = 5;
            lblDateValue.Text = "12/12/2026 10:30";
            // 
            // lblDateCaption
            // 
            lblDateCaption.AutoSize = true;
            lblDateCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F);
            lblDateCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblDateCaption.Location = new Point(736, 23);
            lblDateCaption.Margin = new Padding(4, 0, 4, 0);
            lblDateCaption.Name = "lblDateCaption";
            lblDateCaption.Size = new Size(92, 25);
            lblDateCaption.TabIndex = 6;
            lblDateCaption.Text = "Ngày đặt:";
            // 
            // lblCustomerValue
            // 
            lblCustomerValue.AutoSize = true;
            lblCustomerValue.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold);
            lblCustomerValue.ForeColor = Color.FromArgb(28, 32, 36);
            lblCustomerValue.Location = new Point(474, 22);
            lblCustomerValue.Margin = new Padding(4, 0, 4, 0);
            lblCustomerValue.Name = "lblCustomerValue";
            lblCustomerValue.Size = new Size(185, 28);
            lblCustomerValue.TabIndex = 7;
            lblCustomerValue.Text = "Nguyễn Minh Anh";
            // 
            // lblCustomerCaption
            // 
            lblCustomerCaption.AutoSize = true;
            lblCustomerCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F);
            lblCustomerCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblCustomerCaption.Location = new Point(350, 23);
            lblCustomerCaption.Margin = new Padding(4, 0, 4, 0);
            lblCustomerCaption.Name = "lblCustomerCaption";
            lblCustomerCaption.Size = new Size(116, 25);
            lblCustomerCaption.TabIndex = 8;
            lblCustomerCaption.Text = "Khách hàng:";
            // 
            // lblOrderIdValue
            // 
            lblOrderIdValue.AutoSize = true;
            lblOrderIdValue.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, FontStyle.Bold);
            lblOrderIdValue.ForeColor = Color.FromArgb(28, 32, 36);
            lblOrderIdValue.Location = new Point(160, 22);
            lblOrderIdValue.Margin = new Padding(4, 0, 4, 0);
            lblOrderIdValue.Name = "lblOrderIdValue";
            lblOrderIdValue.Size = new Size(73, 30);
            lblOrderIdValue.TabIndex = 9;
            lblOrderIdValue.Text = "#1047";
            // 
            // lblOrderIdCaption
            // 
            lblOrderIdCaption.AutoSize = true;
            lblOrderIdCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F);
            lblOrderIdCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblOrderIdCaption.Location = new Point(29, 23);
            lblOrderIdCaption.Margin = new Padding(4, 0, 4, 0);
            lblOrderIdCaption.Name = "lblOrderIdCaption";
            lblOrderIdCaption.Size = new Size(81, 25);
            lblOrderIdCaption.TabIndex = 10;
            lblOrderIdCaption.Text = "Mã đơn:";
            // 
            // pnlBottomActions
            // 
            pnlBottomActions.BackColor = Color.FromArgb(245, 246, 248);
            pnlBottomActions.Controls.Add(btnCancelOrder);
            pnlBottomActions.Controls.Add(btnAdvanceStatus);
            pnlBottomActions.Dock = DockStyle.Bottom;
            pnlBottomActions.Location = new Point(17, 784);
            pnlBottomActions.Margin = new Padding(4, 5, 4, 5);
            pnlBottomActions.Name = "pnlBottomActions";
            pnlBottomActions.Size = new Size(1142, 93);
            pnlBottomActions.TabIndex = 2;
            // 
            // btnCancelOrder
            // 
            btnCancelOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelOrder.BackColor = Color.FromArgb(235, 87, 78);
            btnCancelOrder.Cursor = Cursors.Hand;
            btnCancelOrder.FlatAppearance.BorderSize = 0;
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnCancelOrder.ForeColor = Color.White;
            btnCancelOrder.Location = new Point(928, 17);
            btnCancelOrder.Margin = new Padding(4, 5, 4, 5);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(214, 70);
            btnCancelOrder.TabIndex = 1;
            btnCancelOrder.Text = "✕   Hủy đơn";
            btnCancelOrder.UseVisualStyleBackColor = false;
            // 
            // btnAdvanceStatus
            // 
            btnAdvanceStatus.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            btnAdvanceStatus.Cursor = Cursors.Hand;
            btnAdvanceStatus.FlatAppearance.BorderSize = 0;
            btnAdvanceStatus.FlatStyle = FlatStyle.Flat;
            btnAdvanceStatus.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnAdvanceStatus.ForeColor = Color.White;
            btnAdvanceStatus.Location = new Point(0, 17);
            btnAdvanceStatus.Margin = new Padding(4, 5, 4, 5);
            btnAdvanceStatus.Name = "btnAdvanceStatus";
            btnAdvanceStatus.Size = new Size(314, 70);
            btnAdvanceStatus.TabIndex = 0;
            btnAdvanceStatus.Text = "✔   Xác nhận & Pha chế";
            btnAdvanceStatus.UseVisualStyleBackColor = false;
            // 
            // pnlLeftCard
            // 
            pnlLeftCard.BackColor = Color.White;
            pnlLeftCard.Controls.Add(flpOrders);
            pnlLeftCard.Controls.Add(pnlLeftTop);
            pnlLeftCard.Dock = DockStyle.Left;
            pnlLeftCard.Location = new Point(17, 20);
            pnlLeftCard.Margin = new Padding(4, 5, 4, 5);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Padding = new Padding(1, 2, 1, 2);
            pnlLeftCard.Size = new Size(521, 877);
            pnlLeftCard.TabIndex = 0;
            // 
            // flpOrders
            // 
            flpOrders.AutoScroll = true;
            flpOrders.BackColor = Color.White;
            flpOrders.Dock = DockStyle.Fill;
            flpOrders.FlowDirection = FlowDirection.TopDown;
            flpOrders.Location = new Point(1, 139);
            flpOrders.Margin = new Padding(0);
            flpOrders.Name = "flpOrders";
            flpOrders.Size = new Size(519, 736);
            flpOrders.TabIndex = 1;
            flpOrders.WrapContents = false;
            // 
            // pnlLeftTop
            // 
            pnlLeftTop.BackColor = Color.White;
            pnlLeftTop.Controls.Add(cboStatusFilter);
            pnlLeftTop.Controls.Add(txtSearch);
            pnlLeftTop.Dock = DockStyle.Top;
            pnlLeftTop.Location = new Point(1, 2);
            pnlLeftTop.Margin = new Padding(4, 5, 4, 5);
            pnlLeftTop.Name = "pnlLeftTop";
            pnlLeftTop.Padding = new Padding(14, 13, 14, 13);
            pnlLeftTop.Size = new Size(519, 137);
            pnlLeftTop.TabIndex = 0;
            // 
            // cboStatusFilter
            // 
            cboStatusFilter.BackColor = Color.FromArgb(249, 250, 251);
            cboStatusFilter.Dock = DockStyle.Bottom;
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.FlatStyle = FlatStyle.Flat;
            cboStatusFilter.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F);
            cboStatusFilter.FormattingEnabled = true;
            cboStatusFilter.Items.AddRange(new object[] { "Tất cả trạng thái", "Chờ xác nhận", "Đang pha chế", "Đã giao", "Đã hủy" });
            cboStatusFilter.Location = new Point(14, 91);
            cboStatusFilter.Margin = new Padding(4, 5, 4, 5);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(491, 33);
            cboStatusFilter.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(249, 250, 251);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Dock = DockStyle.Top;
            txtSearch.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F);
            txtSearch.Location = new Point(14, 13);
            txtSearch.Margin = new Padding(4, 5, 4, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍  Tìm mã đơn hoặc tên khách...";
            txtSearch.Size = new Size(491, 34);
            txtSearch.TabIndex = 0;
            // 
            // AdminOrdersForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(1714, 1000);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1419, 829);
            Name = "AdminOrdersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Drink Management POS — Quản lý đơn hàng";
            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlRightColumn.ResumeLayout(false);
            pnlItemsCard.ResumeLayout(false);
            pnlSummaryCard.ResumeLayout(false);
            pnlSummaryCard.PerformLayout();
            pnlBottomActions.ResumeLayout(false);
            pnlLeftCard.ResumeLayout(false);
            pnlLeftTop.ResumeLayout(false);
            pnlLeftTop.PerformLayout();
            ResumeLayout(false);
        }
    }
}