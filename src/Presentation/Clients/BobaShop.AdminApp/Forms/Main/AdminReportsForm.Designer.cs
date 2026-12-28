using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using Font = System.Drawing.Font;

namespace BobaShop.AdminApp.Forms.Reports
{
    partial class AdminReportsForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private ComboBox cboQuickRange = null!;
        private DateTimePicker dtpFrom = null!;
        private Label lblTo = null!;
        private DateTimePicker dtpTo = null!;
        private Button btnApply = null!;
        private Button btnExportCsv = null!;

        private Panel pnlBody = null!;
        private TableLayoutPanel tlpKpis = null!;

        private Panel pnlKpiRevenue = null!;
        private Label lblRevCaption = null!;
        private Label lblRevValue = null!;
        private Label lblRevSub = null!;

        private Panel pnlKpiOrders = null!;
        private Label lblOrdCaption = null!;
        private Label lblOrdValue = null!;
        private Label lblOrdSub = null!;

        private Panel pnlKpiAov = null!;
        private Label lblAovCaption = null!;
        private Label lblAovValue = null!;
        private Label lblAovSub = null!;

        private Panel pnlKpiCancel = null!;
        private Label lblCanCaption = null!;
        private Label lblCanValue = null!;
        private Label lblCanSub = null!;

        private Panel pnlMiddleSplit = null!;
        private Panel pnlChartCard = null!;
        private Label lblChartHeader = null!;
        private PictureBox picRevenueChart = null!;

        private Panel pnlTopProductsCard = null!;
        private Label lblTopProductsHeader = null!;
        private DataGridView dgvTopProducts = null!;

        private Panel pnlDailyTableCard = null!;
        private Label lblDailyTableHeader = null!;
        private DataGridView dgvDailyBreakdown = null!;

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
            btnExportCsv = new Button();
            btnApply = new Button();
            dtpTo = new DateTimePicker();
            lblTo = new Label();
            dtpFrom = new DateTimePicker();
            cboQuickRange = new ComboBox();
            lblTitle = new Label();
            pnlBody = new Panel();
            pnlDailyTableCard = new Panel();
            dgvDailyBreakdown = new DataGridView();
            lblDailyTableHeader = new Label();
            pnlMiddleSplit = new Panel();
            pnlChartCard = new Panel();
            picRevenueChart = new PictureBox();
            lblChartHeader = new Label();
            pnlTopProductsCard = new Panel();
            dgvTopProducts = new DataGridView();
            lblTopProductsHeader = new Label();
            tlpKpis = new TableLayoutPanel();
            pnlKpiRevenue = new Panel();
            lblRevSub = new Label();
            lblRevValue = new Label();
            lblRevCaption = new Label();
            pnlKpiOrders = new Panel();
            lblOrdSub = new Label();
            lblOrdValue = new Label();
            lblOrdCaption = new Label();
            pnlKpiAov = new Panel();
            lblAovSub = new Label();
            lblAovValue = new Label();
            lblAovCaption = new Label();
            pnlKpiCancel = new Panel();
            lblCanSub = new Label();
            lblCanValue = new Label();
            lblCanCaption = new Label();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlDailyTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDailyBreakdown).BeginInit();
            pnlMiddleSplit.SuspendLayout();
            pnlChartCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picRevenueChart).BeginInit();
            pnlTopProductsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).BeginInit();
            tlpKpis.SuspendLayout();
            pnlKpiRevenue.SuspendLayout();
            pnlKpiOrders.SuspendLayout();
            pnlKpiAov.SuspendLayout();
            pnlKpiCancel.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnExportCsv);
            pnlHeader.Controls.Add(btnApply);
            pnlHeader.Controls.Add(dtpTo);
            pnlHeader.Controls.Add(lblTo);
            pnlHeader.Controls.Add(dtpFrom);
            pnlHeader.Controls.Add(cboQuickRange);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(23, 13, 23, 13);
            pnlHeader.Size = new Size(1714, 83);
            pnlHeader.TabIndex = 0;
            // 
            // btnExportCsv
            // 
            btnExportCsv.BackColor = Color.FromArgb(245, 246, 248);
            btnExportCsv.Cursor = Cursors.Hand;
            btnExportCsv.Dock = DockStyle.Right;
            btnExportCsv.FlatAppearance.BorderColor = Color.FromArgb(215, 218, 224);
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnExportCsv.ForeColor = Color.FromArgb(40, 44, 50);
            btnExportCsv.Location = new Point(1506, 13);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(185, 57);
            btnExportCsv.TabIndex = 6;
            btnExportCsv.Text = "⬇  Xuất CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            // 
            // btnApply
            // 
            btnApply.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            btnApply.Cursor = Cursors.Hand;
            btnApply.FlatAppearance.BorderSize = 0;
            btnApply.FlatStyle = FlatStyle.Flat;
            btnApply.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnApply.ForeColor = Color.White;
            btnApply.Location = new Point(1206, 17);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(145, 49);
            btnApply.TabIndex = 5;
            btnApply.Text = "Lọc dữ liệu";
            btnApply.UseVisualStyleBackColor = false;
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "dd/MM/yyyy";
            dtpTo.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F);
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(1024, 24);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(165, 34);
            dtpTo.TabIndex = 4;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F, FontStyle.Bold);
            lblTo.ForeColor = Color.FromArgb(100, 108, 118);
            lblTo.Location = new Point(995, 29);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(29, 28);
            lblTo.TabIndex = 3;
            lblTo.Text = "→";
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "dd/MM/yyyy";
            dtpFrom.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F);
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(822, 24);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(165, 34);
            dtpFrom.TabIndex = 2;
            // 
            // cboQuickRange
            // 
            cboQuickRange.BackColor = Color.FromArgb(249, 250, 251);
            cboQuickRange.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQuickRange.FlatStyle = FlatStyle.Flat;
            cboQuickRange.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F, FontStyle.Bold);
            cboQuickRange.Items.AddRange(new object[] { "7 ngày qua", "Hôm nay", "30 ngày qua", "Tháng này", "Tùy chỉnh" });
            cboQuickRange.Location = new Point(620, 24);
            cboQuickRange.Name = "cboQuickRange";
            cboQuickRange.Size = new Size(185, 36);
            cboQuickRange.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Surface;
            lblTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(28, 32, 36);
            lblTitle.Location = new Point(23, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(506, 57);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📊  BÁO CÁO DOANH THU";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(245, 246, 248);
            pnlBody.Controls.Add(pnlDailyTableCard);
            pnlBody.Controls.Add(pnlMiddleSplit);
            pnlBody.Controls.Add(tlpKpis);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 83);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(17, 18, 17, 18);
            pnlBody.Size = new Size(1714, 917);
            pnlBody.TabIndex = 1;
            // 
            // pnlDailyTableCard
            // 
            pnlDailyTableCard.BackColor = Color.White;
            pnlDailyTableCard.Controls.Add(dgvDailyBreakdown);
            pnlDailyTableCard.Controls.Add(lblDailyTableHeader);
            pnlDailyTableCard.Dock = DockStyle.Fill;
            pnlDailyTableCard.Location = new Point(17, 584);
            pnlDailyTableCard.Name = "pnlDailyTableCard";
            pnlDailyTableCard.Padding = new Padding(2);
            pnlDailyTableCard.Size = new Size(1680, 315);
            pnlDailyTableCard.TabIndex = 2;
            // 
            // dgvDailyBreakdown
            // 
            dgvDailyBreakdown.AllowUserToAddRows = false;
            dgvDailyBreakdown.AllowUserToDeleteRows = false;
            dgvDailyBreakdown.AllowUserToResizeRows = false;
            dgvDailyBreakdown.BackgroundColor = Color.White;
            dgvDailyBreakdown.BorderStyle = BorderStyle.None;
            dgvDailyBreakdown.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDailyBreakdown.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvDailyBreakdown.ColumnHeadersHeight = 44;
            dgvDailyBreakdown.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDailyBreakdown.Dock = DockStyle.Fill;
            dgvDailyBreakdown.EnableHeadersVisualStyles = false;
            dgvDailyBreakdown.GridColor = Color.FromArgb(240, 242, 245);
            dgvDailyBreakdown.Location = new Point(2, 54);
            dgvDailyBreakdown.MultiSelect = false;
            dgvDailyBreakdown.Name = "dgvDailyBreakdown";
            dgvDailyBreakdown.ReadOnly = true;
            dgvDailyBreakdown.RowHeadersVisible = false;
            dgvDailyBreakdown.RowHeadersWidth = 62;
            dgvDailyBreakdown.RowTemplate.Height = 44;
            dgvDailyBreakdown.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDailyBreakdown.Size = new Size(1676, 259);
            dgvDailyBreakdown.TabIndex = 1;
            // 
            // lblDailyTableHeader
            // 
            lblDailyTableHeader.BackColor = Color.White;
            lblDailyTableHeader.Dock = DockStyle.Top;
            lblDailyTableHeader.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold);
            lblDailyTableHeader.ForeColor = Color.FromArgb(28, 32, 36);
            lblDailyTableHeader.Location = new Point(2, 2);
            lblDailyTableHeader.Name = "lblDailyTableHeader";
            lblDailyTableHeader.Padding = new Padding(20, 0, 0, 0);
            lblDailyTableHeader.Size = new Size(1676, 52);
            lblDailyTableHeader.TabIndex = 2;
            lblDailyTableHeader.Text = "Chi tiết doanh thu theo từng ngày";
            lblDailyTableHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlMiddleSplit
            // 
            pnlMiddleSplit.BackColor = Color.FromArgb(245, 246, 248);
            pnlMiddleSplit.Controls.Add(pnlChartCard);
            pnlMiddleSplit.Controls.Add(pnlTopProductsCard);
            pnlMiddleSplit.Dock = DockStyle.Top;
            pnlMiddleSplit.Location = new Point(17, 164);
            pnlMiddleSplit.Name = "pnlMiddleSplit";
            pnlMiddleSplit.Padding = new Padding(0, 16, 0, 16);
            pnlMiddleSplit.Size = new Size(1680, 420);
            pnlMiddleSplit.TabIndex = 1;
            // 
            // pnlChartCard
            // 
            pnlChartCard.BackColor = Color.White;
            pnlChartCard.Controls.Add(picRevenueChart);
            pnlChartCard.Controls.Add(lblChartHeader);
            pnlChartCard.Dock = DockStyle.Fill;
            pnlChartCard.Location = new Point(0, 16);
            pnlChartCard.Name = "pnlChartCard";
            pnlChartCard.Padding = new Padding(2);
            pnlChartCard.Size = new Size(1074, 388);
            pnlChartCard.TabIndex = 0;
            // 
            // picRevenueChart
            // 
            picRevenueChart.BackColor = Color.White;
            picRevenueChart.Dock = DockStyle.Fill;
            picRevenueChart.Location = new Point(2, 56);
            picRevenueChart.Name = "picRevenueChart";
            picRevenueChart.Size = new Size(1070, 330);
            picRevenueChart.TabIndex = 1;
            picRevenueChart.TabStop = false;
            // 
            // lblChartHeader
            // 
            lblChartHeader.BackColor = Color.White;
            lblChartHeader.Dock = DockStyle.Top;
            lblChartHeader.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold);
            lblChartHeader.ForeColor = Color.FromArgb(28, 32, 36);
            lblChartHeader.Location = new Point(2, 2);
            lblChartHeader.Name = "lblChartHeader";
            lblChartHeader.Padding = new Padding(20, 0, 0, 0);
            lblChartHeader.Size = new Size(1070, 54);
            lblChartHeader.TabIndex = 2;
            lblChartHeader.Text = "Biểu đồ doanh thu theo ngày";
            lblChartHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTopProductsCard
            // 
            pnlTopProductsCard.BackColor = Color.White;
            pnlTopProductsCard.Controls.Add(dgvTopProducts);
            pnlTopProductsCard.Controls.Add(lblTopProductsHeader);
            pnlTopProductsCard.Dock = DockStyle.Right;
            pnlTopProductsCard.Location = new Point(1074, 16);
            pnlTopProductsCard.Name = "pnlTopProductsCard";
            pnlTopProductsCard.Padding = new Padding(2);
            pnlTopProductsCard.Size = new Size(606, 388);
            pnlTopProductsCard.TabIndex = 1;
            // 
            // dgvTopProducts
            // 
            dgvTopProducts.AllowUserToAddRows = false;
            dgvTopProducts.AllowUserToDeleteRows = false;
            dgvTopProducts.AllowUserToResizeRows = false;
            dgvTopProducts.BackgroundColor = Color.White;
            dgvTopProducts.BorderStyle = BorderStyle.None;
            dgvTopProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTopProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvTopProducts.ColumnHeadersHeight = 44;
            dgvTopProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTopProducts.Dock = DockStyle.Fill;
            dgvTopProducts.EnableHeadersVisualStyles = false;
            dgvTopProducts.GridColor = Color.FromArgb(240, 242, 245);
            dgvTopProducts.Location = new Point(2, 56);
            dgvTopProducts.MultiSelect = false;
            dgvTopProducts.Name = "dgvTopProducts";
            dgvTopProducts.ReadOnly = true;
            dgvTopProducts.RowHeadersVisible = false;
            dgvTopProducts.RowHeadersWidth = 62;
            dgvTopProducts.RowTemplate.Height = 46;
            dgvTopProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopProducts.Size = new Size(602, 330);
            dgvTopProducts.TabIndex = 1;
            // 
            // lblTopProductsHeader
            // 
            lblTopProductsHeader.BackColor = Color.White;
            lblTopProductsHeader.Dock = DockStyle.Top;
            lblTopProductsHeader.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold);
            lblTopProductsHeader.ForeColor = Color.FromArgb(28, 32, 36);
            lblTopProductsHeader.Location = new Point(2, 2);
            lblTopProductsHeader.Name = "lblTopProductsHeader";
            lblTopProductsHeader.Padding = new Padding(20, 0, 0, 0);
            lblTopProductsHeader.Size = new Size(602, 54);
            lblTopProductsHeader.TabIndex = 2;
            lblTopProductsHeader.Text = "Top thức uống bán chạy";
            lblTopProductsHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpKpis
            // 
            tlpKpis.BackColor = Color.FromArgb(245, 246, 248);
            tlpKpis.ColumnCount = 4;
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.Controls.Add(pnlKpiRevenue, 0, 0);
            tlpKpis.Controls.Add(pnlKpiOrders, 1, 0);
            tlpKpis.Controls.Add(pnlKpiAov, 2, 0);
            tlpKpis.Controls.Add(pnlKpiCancel, 3, 0);
            tlpKpis.Dock = DockStyle.Top;
            tlpKpis.Location = new Point(17, 18);
            tlpKpis.Name = "tlpKpis";
            tlpKpis.RowCount = 1;
            tlpKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpis.Size = new Size(1680, 146);
            tlpKpis.TabIndex = 0;
            // 
            // pnlKpiRevenue
            // 
            pnlKpiRevenue.BackColor = Color.White;
            pnlKpiRevenue.Controls.Add(lblRevSub);
            pnlKpiRevenue.Controls.Add(lblRevValue);
            pnlKpiRevenue.Controls.Add(lblRevCaption);
            pnlKpiRevenue.Dock = DockStyle.Fill;
            pnlKpiRevenue.Location = new Point(0, 0);
            pnlKpiRevenue.Margin = new Padding(0, 0, 12, 0);
            pnlKpiRevenue.Name = "pnlKpiRevenue";
            pnlKpiRevenue.Padding = new Padding(22, 16, 22, 16);
            pnlKpiRevenue.Size = new Size(408, 146);
            pnlKpiRevenue.TabIndex = 0;
            // 
            // lblRevSub
            // 
            lblRevSub.AutoSize = true;
            lblRevSub.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9F);
            lblRevSub.ForeColor = Color.FromArgb(95, 102, 110);
            lblRevSub.Location = new Point(22, 104);
            lblRevSub.Name = "lblRevSub";
            lblRevSub.Size = new Size(235, 25);
            lblRevSub.TabIndex = 0;
            lblRevSub.Text = "Chỉ tính các đơn đã hoàn tất";
            // 
            // lblRevValue
            // 
            lblRevValue.AutoSize = true;
            lblRevValue.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(20F, FontStyle.Bold);
            lblRevValue.ForeColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            lblRevValue.Location = new Point(20, 48);
            lblRevValue.Name = "lblRevValue";
            lblRevValue.Size = new Size(82, 54);
            lblRevValue.TabIndex = 1;
            lblRevValue.Text = "0 đ";
            // 
            // lblRevCaption
            // 
            lblRevCaption.AutoSize = true;
            lblRevCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.6F, FontStyle.Bold);
            lblRevCaption.ForeColor = Color.FromArgb(100, 108, 118);
            lblRevCaption.Location = new Point(22, 16);
            lblRevCaption.Name = "lblRevCaption";
            lblRevCaption.Size = new Size(369, 28);
            lblRevCaption.TabIndex = 2;
            lblRevCaption.Text = "DOANH THU THUẦN (HOÀN THÀNH)";
            // 
            // pnlKpiOrders
            // 
            pnlKpiOrders.BackColor = Color.White;
            pnlKpiOrders.Controls.Add(lblOrdSub);
            pnlKpiOrders.Controls.Add(lblOrdValue);
            pnlKpiOrders.Controls.Add(lblOrdCaption);
            pnlKpiOrders.Dock = DockStyle.Fill;
            pnlKpiOrders.Location = new Point(426, 0);
            pnlKpiOrders.Margin = new Padding(6, 0, 12, 0);
            pnlKpiOrders.Name = "pnlKpiOrders";
            pnlKpiOrders.Padding = new Padding(22, 16, 22, 16);
            pnlKpiOrders.Size = new Size(402, 146);
            pnlKpiOrders.TabIndex = 1;
            // 
            // lblOrdSub
            // 
            lblOrdSub.AutoSize = true;
            lblOrdSub.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9F);
            lblOrdSub.ForeColor = Color.FromArgb(95, 102, 110);
            lblOrdSub.Location = new Point(22, 104);
            lblOrdSub.Name = "lblOrdSub";
            lblOrdSub.Size = new Size(253, 25);
            lblOrdSub.TabIndex = 0;
            lblOrdSub.Text = "Tại quán & Mang đi / Giao hàng";
            // 
            // lblOrdValue
            // 
            lblOrdValue.AutoSize = true;
            lblOrdValue.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(20F, FontStyle.Bold);
            lblOrdValue.ForeColor = Color.FromArgb(28, 32, 36);
            lblOrdValue.Location = new Point(20, 48);
            lblOrdValue.Name = "lblOrdValue";
            lblOrdValue.Size = new Size(131, 54);
            lblOrdValue.TabIndex = 1;
            lblOrdValue.Text = "0 đơn";
            // 
            // lblOrdCaption
            // 
            lblOrdCaption.AutoSize = true;
            lblOrdCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.6F, FontStyle.Bold);
            lblOrdCaption.ForeColor = Color.FromArgb(100, 108, 118);
            lblOrdCaption.Location = new Point(22, 16);
            lblOrdCaption.Name = "lblOrdCaption";
            lblOrdCaption.Size = new Size(268, 28);
            lblOrdCaption.TabIndex = 2;
            lblOrdCaption.Text = "ĐƠN HÀNG HOÀN THÀNH";
            // 
            // pnlKpiAov
            // 
            pnlKpiAov.BackColor = Color.White;
            pnlKpiAov.Controls.Add(lblAovSub);
            pnlKpiAov.Controls.Add(lblAovValue);
            pnlKpiAov.Controls.Add(lblAovCaption);
            pnlKpiAov.Dock = DockStyle.Fill;
            pnlKpiAov.Location = new Point(846, 0);
            pnlKpiAov.Margin = new Padding(6, 0, 12, 0);
            pnlKpiAov.Name = "pnlKpiAov";
            pnlKpiAov.Padding = new Padding(22, 16, 22, 16);
            pnlKpiAov.Size = new Size(402, 146);
            pnlKpiAov.TabIndex = 2;
            // 
            // lblAovSub
            // 
            lblAovSub.AutoSize = true;
            lblAovSub.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9F);
            lblAovSub.ForeColor = Color.FromArgb(95, 102, 110);
            lblAovSub.Location = new Point(22, 104);
            lblAovSub.Name = "lblAovSub";
            lblAovSub.Size = new Size(246, 25);
            lblAovSub.TabIndex = 0;
            lblAovSub.Text = "Trung bình hóa đơn khách chi";
            // 
            // lblAovValue
            // 
            lblAovValue.AutoSize = true;
            lblAovValue.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(20F, FontStyle.Bold);
            lblAovValue.ForeColor = Color.FromArgb(25, 118, 210);
            lblAovValue.Location = new Point(20, 48);
            lblAovValue.Name = "lblAovValue";
            lblAovValue.Size = new Size(82, 54);
            lblAovValue.TabIndex = 1;
            lblAovValue.Text = "0 đ";
            // 
            // lblAovCaption
            // 
            lblAovCaption.AutoSize = true;
            lblAovCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.6F, FontStyle.Bold);
            lblAovCaption.ForeColor = Color.FromArgb(100, 108, 118);
            lblAovCaption.Location = new Point(22, 16);
            lblAovCaption.Name = "lblAovCaption";
            lblAovCaption.Size = new Size(282, 28);
            lblAovCaption.TabIndex = 2;
            lblAovCaption.Text = "GIÁ TRỊ TRUNG BÌNH / ĐƠN";
            // 
            // pnlKpiCancel
            // 
            pnlKpiCancel.BackColor = Color.White;
            pnlKpiCancel.Controls.Add(lblCanSub);
            pnlKpiCancel.Controls.Add(lblCanValue);
            pnlKpiCancel.Controls.Add(lblCanCaption);
            pnlKpiCancel.Dock = DockStyle.Fill;
            pnlKpiCancel.Location = new Point(1266, 0);
            pnlKpiCancel.Margin = new Padding(6, 0, 0, 0);
            pnlKpiCancel.Name = "pnlKpiCancel";
            pnlKpiCancel.Padding = new Padding(22, 16, 22, 16);
            pnlKpiCancel.Size = new Size(414, 146);
            pnlKpiCancel.TabIndex = 3;
            // 
            // lblCanSub
            // 
            lblCanSub.AutoSize = true;
            lblCanSub.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9F);
            lblCanSub.ForeColor = Color.FromArgb(95, 102, 110);
            lblCanSub.Location = new Point(22, 104);
            lblCanSub.Name = "lblCanSub";
            lblCanSub.Size = new Size(238, 25);
            lblCanSub.TabIndex = 0;
            lblCanSub.Text = "Theo dõi tỷ lệ hoàn/hủy đơn";
            // 
            // lblCanValue
            // 
            lblCanValue.AutoSize = true;
            lblCanValue.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(20F, FontStyle.Bold);
            lblCanValue.ForeColor = Color.FromArgb(235, 87, 78);
            lblCanValue.Location = new Point(20, 48);
            lblCanValue.Name = "lblCanValue";
            lblCanValue.Size = new Size(230, 54);
            lblCanValue.TabIndex = 1;
            lblCanValue.Text = "0 đơn (0%)";
            // 
            // lblCanCaption
            // 
            lblCanCaption.AutoSize = true;
            lblCanCaption.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.6F, FontStyle.Bold);
            lblCanCaption.ForeColor = Color.FromArgb(100, 108, 118);
            lblCanCaption.Location = new Point(22, 16);
            lblCanCaption.Name = "lblCanCaption";
            lblCanCaption.Size = new Size(225, 28);
            lblCanCaption.TabIndex = 2;
            lblCanCaption.Text = "ĐƠN HỦY / TỶ LỆ HỦY";
            // 
            // AdminReportsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(1714, 1000);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1419, 829);
            Name = "AdminReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Drink Management POS — Báo cáo Doanh thu";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlDailyTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDailyBreakdown).EndInit();
            pnlMiddleSplit.ResumeLayout(false);
            pnlChartCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picRevenueChart).EndInit();
            pnlTopProductsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).EndInit();
            tlpKpis.ResumeLayout(false);
            pnlKpiRevenue.ResumeLayout(false);
            pnlKpiRevenue.PerformLayout();
            pnlKpiOrders.ResumeLayout(false);
            pnlKpiOrders.PerformLayout();
            pnlKpiAov.ResumeLayout(false);
            pnlKpiAov.PerformLayout();
            pnlKpiCancel.ResumeLayout(false);
            pnlKpiCancel.PerformLayout();
            ResumeLayout(false);
        }
    }
}