using System;
using System.Drawing;
using System.Windows.Forms;

namespace BobaShop.CustomerApp.Forms
{
    partial class OrderHistoryForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private Button btnBack = null!;
        private Label lblTitle = null!;

        private Panel pnlBody = null!;
        private Panel pnlLeftCard = null!;
        private Panel pnlSearchWrap = null!;
        private TextBox txtSearchOrder = null!;
        private FlowLayoutPanel flpOrders = null!;

        private Panel pnlRightColumn = null!;
        private Panel pnlSummaryCard = null!;
        private Label lblOrderIdCaption = null!;
        private Label lblOrderIdValue = null!;
        private Label lblOrderDateCaption = null!;
        private Label lblOrderDateValue = null!;
        private Label lblTotalCaption = null!;
        private Label lblTotalValue = null!;
        private Label lblStatusCaption = null!;
        private Label lblStatusBadge = null!;

        private Panel pnlItemsCard = null!;
        private Label lblItemsHeader = null!;
        private FlowLayoutPanel flpOrderItems = null!;

        private Panel pnlBottomActions = null!;
        private Button btnRefresh = null!;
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
            lblTitle = new Label();
            btnBack = new Button();
            pnlBody = new Panel();
            pnlRightColumn = new Panel();
            pnlItemsCard = new Panel();
            flpOrderItems = new FlowLayoutPanel();
            lblItemsHeader = new Label();
            pnlSummaryCard = new Panel();
            lblStatusBadge = new Label();
            lblStatusCaption = new Label();
            lblTotalValue = new Label();
            lblTotalCaption = new Label();
            lblOrderDateValue = new Label();
            lblOrderDateCaption = new Label();
            lblOrderIdValue = new Label();
            lblOrderIdCaption = new Label();
            pnlBottomActions = new Panel();
            btnCancelOrder = new Button();
            btnRefresh = new Button();
            pnlLeftCard = new Panel();
            flpOrders = new FlowLayoutPanel();
            pnlSearchWrap = new Panel();
            txtSearchOrder = new TextBox();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlRightColumn.SuspendLayout();
            pnlItemsCard.SuspendLayout();
            pnlSummaryCard.SuspendLayout();
            pnlBottomActions.SuspendLayout();
            pnlLeftCard.SuspendLayout();
            pnlSearchWrap.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(4, 5, 4, 5);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1714, 73);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.FromArgb(224, 240, 212);
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(28, 28, 28);
            lblTitle.Location = new Point(69, 0);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 0, 69, 0);
            lblTitle.Size = new Size(1645, 73);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "🛍️ ĐƠN HÀNG CỦA TÔI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.White;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Dock = DockStyle.Left;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnBack.ForeColor = Color.FromArgb(40, 40, 40);
            btnBack.Location = new Point(0, 0);
            btnBack.Margin = new Padding(4, 5, 4, 5);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(69, 73);
            btnBack.TabIndex = 0;
            btnBack.Text = "‹";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(245, 246, 248);
            pnlBody.Controls.Add(pnlRightColumn);
            pnlBody.Controls.Add(pnlLeftCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 73);
            pnlBody.Margin = new Padding(4, 5, 4, 5);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(17, 20, 17, 20);
            pnlBody.Size = new Size(1714, 760);
            pnlBody.TabIndex = 1;
            // 
            // pnlRightColumn
            // 
            pnlRightColumn.BackColor = Color.FromArgb(245, 246, 248);
            pnlRightColumn.Controls.Add(pnlItemsCard);
            pnlRightColumn.Controls.Add(pnlSummaryCard);
            pnlRightColumn.Controls.Add(pnlBottomActions);
            pnlRightColumn.Dock = DockStyle.Fill;
            pnlRightColumn.Location = new Point(517, 20);
            pnlRightColumn.Margin = new Padding(4, 5, 4, 5);
            pnlRightColumn.Name = "pnlRightColumn";
            pnlRightColumn.Padding = new Padding(17, 0, 0, 0);
            pnlRightColumn.Size = new Size(1180, 720);
            pnlRightColumn.TabIndex = 1;
            // 
            // pnlItemsCard
            // 
            pnlItemsCard.BackColor = Color.FromArgb(236, 238, 241);
            pnlItemsCard.Controls.Add(flpOrderItems);
            pnlItemsCard.Controls.Add(lblItemsHeader);
            pnlItemsCard.Dock = DockStyle.Fill;
            pnlItemsCard.Location = new Point(17, 160);
            pnlItemsCard.Margin = new Padding(4, 5, 4, 5);
            pnlItemsCard.Name = "pnlItemsCard";
            pnlItemsCard.Padding = new Padding(1, 2, 1, 2);
            pnlItemsCard.Size = new Size(1163, 470);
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
            flpOrderItems.Size = new Size(1161, 403);
            flpOrderItems.TabIndex = 1;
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
            lblItemsHeader.Size = new Size(1161, 63);
            lblItemsHeader.TabIndex = 0;
            lblItemsHeader.Text = "Chi tiết đơn hàng";
            lblItemsHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSummaryCard
            // 
            pnlSummaryCard.BackColor = Color.White;
            pnlSummaryCard.Controls.Add(lblStatusBadge);
            pnlSummaryCard.Controls.Add(lblStatusCaption);
            pnlSummaryCard.Controls.Add(lblTotalValue);
            pnlSummaryCard.Controls.Add(lblTotalCaption);
            pnlSummaryCard.Controls.Add(lblOrderDateValue);
            pnlSummaryCard.Controls.Add(lblOrderDateCaption);
            pnlSummaryCard.Controls.Add(lblOrderIdValue);
            pnlSummaryCard.Controls.Add(lblOrderIdCaption);
            pnlSummaryCard.Dock = DockStyle.Top;
            pnlSummaryCard.Location = new Point(17, 0);
            pnlSummaryCard.Margin = new Padding(4, 5, 4, 5);
            pnlSummaryCard.Name = "pnlSummaryCard";
            pnlSummaryCard.Size = new Size(1163, 160);
            pnlSummaryCard.TabIndex = 0;
            // 
            // lblStatusBadge
            // 
            lblStatusBadge.BackColor = Color.FromArgb(224, 240, 212);
            lblStatusBadge.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.2F, FontStyle.Bold);
            lblStatusBadge.ForeColor = Color.FromArgb(46, 102, 34);
            lblStatusBadge.Location = new Point(689, 85);
            lblStatusBadge.Margin = new Padding(4, 0, 4, 0);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Size = new Size(211, 47);
            lblStatusBadge.TabIndex = 7;
            lblStatusBadge.Text = "Chờ xác nhận";
            lblStatusBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatusCaption
            // 
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F);
            lblStatusCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblStatusCaption.Location = new Point(557, 93);
            lblStatusCaption.Margin = new Padding(4, 0, 4, 0);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.Size = new Size(102, 28);
            lblStatusCaption.TabIndex = 6;
            lblStatusCaption.Text = "Trạng thái:";
            // 
            // lblTotalValue
            // 
            lblTotalValue.AutoSize = true;
            lblTotalValue.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Total;
            lblTotalValue.ForeColor = Color.FromArgb(30, 110, 42);
            lblTotalValue.Location = new Point(194, 87);
            lblTotalValue.Margin = new Padding(4, 0, 4, 0);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(108, 35);
            lblTotalValue.TabIndex = 5;
            lblTotalValue.Text = "95.000đ";
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Total;
            lblTotalCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblTotalCaption.Location = new Point(31, 93);
            lblTotalCaption.Margin = new Padding(4, 0, 4, 0);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(99, 28);
            lblTotalCaption.TabIndex = 4;
            lblTotalCaption.Text = "Tổng tiền:";
            // 
            // lblOrderDateValue
            // 
            lblOrderDateValue.AutoSize = true;
            lblOrderDateValue.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F);
            lblOrderDateValue.ForeColor = Color.FromArgb(28, 32, 36);
            lblOrderDateValue.Location = new Point(689, 25);
            lblOrderDateValue.Margin = new Padding(4, 0, 4, 0);
            lblOrderDateValue.Name = "lblOrderDateValue";
            lblOrderDateValue.Size = new Size(169, 28);
            lblOrderDateValue.TabIndex = 3;
            lblOrderDateValue.Text = "25/10/2025 14:32";
            // 
            // lblOrderDateCaption
            // 
            lblOrderDateCaption.AutoSize = true;
            lblOrderDateCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F);
            lblOrderDateCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblOrderDateCaption.Location = new Point(557, 27);
            lblOrderDateCaption.Margin = new Padding(4, 0, 4, 0);
            lblOrderDateCaption.Name = "lblOrderDateCaption";
            lblOrderDateCaption.Size = new Size(97, 28);
            lblOrderDateCaption.TabIndex = 2;
            lblOrderDateCaption.Text = "Ngày đặt:";
            // 
            // lblOrderIdValue
            // 
            lblOrderIdValue.AutoSize = true;
            lblOrderIdValue.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, FontStyle.Bold);
            lblOrderIdValue.ForeColor = Color.FromArgb(28, 32, 36);
            lblOrderIdValue.Location = new Point(194, 25);
            lblOrderIdValue.Margin = new Padding(4, 0, 4, 0);
            lblOrderIdValue.Name = "lblOrderIdValue";
            lblOrderIdValue.Size = new Size(73, 30);
            lblOrderIdValue.TabIndex = 1;
            lblOrderIdValue.Text = "#1047";
            // 
            // lblOrderIdCaption
            // 
            lblOrderIdCaption.AutoSize = true;
            lblOrderIdCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F);
            lblOrderIdCaption.ForeColor = Color.FromArgb(100, 105, 112);
            lblOrderIdCaption.Location = new Point(31, 27);
            lblOrderIdCaption.Margin = new Padding(4, 0, 4, 0);
            lblOrderIdCaption.Name = "lblOrderIdCaption";
            lblOrderIdCaption.Size = new Size(133, 28);
            lblOrderIdCaption.TabIndex = 0;
            lblOrderIdCaption.Text = "Mã đơn hàng:";
            // 
            // pnlBottomActions
            // 
            pnlBottomActions.BackColor = Color.FromArgb(245, 246, 248);
            pnlBottomActions.Controls.Add(btnCancelOrder);
            pnlBottomActions.Controls.Add(btnRefresh);
            pnlBottomActions.Dock = DockStyle.Bottom;
            pnlBottomActions.Location = new Point(17, 630);
            pnlBottomActions.Margin = new Padding(4, 5, 4, 5);
            pnlBottomActions.Name = "pnlBottomActions";
            pnlBottomActions.Size = new Size(1163, 90);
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
            btnCancelOrder.Location = new Point(954, 17);
            btnCancelOrder.Margin = new Padding(4, 5, 4, 5);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(209, 67);
            btnCancelOrder.TabIndex = 1;
            btnCancelOrder.Text = "✕   Hủy đơn";
            btnCancelOrder.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(215, 218, 224);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnRefresh.ForeColor = Color.FromArgb(40, 44, 50);
            btnRefresh.Location = new Point(0, 17);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(221, 67);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "↻   Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // pnlLeftCard
            // 
            pnlLeftCard.BackColor = Color.White;
            pnlLeftCard.Controls.Add(flpOrders);
            pnlLeftCard.Controls.Add(pnlSearchWrap);
            pnlLeftCard.Dock = DockStyle.Left;
            pnlLeftCard.Location = new Point(17, 20);
            pnlLeftCard.Margin = new Padding(4, 5, 4, 5);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Padding = new Padding(1, 2, 1, 2);
            pnlLeftCard.Size = new Size(500, 720);
            pnlLeftCard.TabIndex = 0;
            // 
            // flpOrders
            // 
            flpOrders.AutoScroll = true;
            flpOrders.BackColor = Color.White;
            flpOrders.Dock = DockStyle.Fill;
            flpOrders.FlowDirection = FlowDirection.TopDown;
            flpOrders.Location = new Point(1, 82);
            flpOrders.Margin = new Padding(0);
            flpOrders.Name = "flpOrders";
            flpOrders.Size = new Size(498, 636);
            flpOrders.TabIndex = 1;
            flpOrders.WrapContents = false;
            // 
            // pnlSearchWrap
            // 
            pnlSearchWrap.BackColor = Color.White;
            pnlSearchWrap.Controls.Add(txtSearchOrder);
            pnlSearchWrap.Dock = DockStyle.Top;
            pnlSearchWrap.Location = new Point(1, 2);
            pnlSearchWrap.Margin = new Padding(4, 5, 4, 5);
            pnlSearchWrap.Name = "pnlSearchWrap";
            pnlSearchWrap.Padding = new Padding(17, 13, 17, 13);
            pnlSearchWrap.Size = new Size(498, 80);
            pnlSearchWrap.TabIndex = 0;
            // 
            // txtSearchOrder
            // 
            txtSearchOrder.BackColor = Color.FromArgb(249, 250, 251);
            txtSearchOrder.BorderStyle = BorderStyle.FixedSingle;
            txtSearchOrder.Dock = DockStyle.Fill;
            txtSearchOrder.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F);
            txtSearchOrder.Location = new Point(17, 13);
            txtSearchOrder.Margin = new Padding(4, 5, 4, 5);
            txtSearchOrder.Name = "txtSearchOrder";
            txtSearchOrder.PlaceholderText = "🔍  Nhập mã đơn để tìm...";
            txtSearchOrder.Size = new Size(464, 34);
            txtSearchOrder.TabIndex = 0;
            // 
            // OrderHistoryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(1714, 833);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1362, 729);
            Name = "OrderHistoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đơn hàng của tôi";
            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlRightColumn.ResumeLayout(false);
            pnlItemsCard.ResumeLayout(false);
            pnlSummaryCard.ResumeLayout(false);
            pnlSummaryCard.PerformLayout();
            pnlBottomActions.ResumeLayout(false);
            pnlLeftCard.ResumeLayout(false);
            pnlSearchWrap.ResumeLayout(false);
            pnlSearchWrap.PerformLayout();
            ResumeLayout(false);
        }
    }
}