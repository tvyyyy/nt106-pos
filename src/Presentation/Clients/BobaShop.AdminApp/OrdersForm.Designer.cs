namespace BobaShop.AdminApp
{
    partial class OrdersForm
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.btnCloseWin = new System.Windows.Forms.Button();
            this.btnMaxWin = new System.Windows.Forms.Button();
            this.btnMinWin = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBanner = new System.Windows.Forms.Panel();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.colChon = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colMaDon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayDat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTongTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.pnlNotify = new System.Windows.Forms.Panel();
            this.lblNotify = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();

            this.pnlTitleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.pnlNotify.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlTitleBar (Thanh tiêu đề trên cùng)
            // 
            this.pnlTitleBar.BackColor = System.Drawing.Color.FromArgb(244, 235, 217);
            this.pnlTitleBar.Controls.Add(this.btnCloseWin);
            this.pnlTitleBar.Controls.Add(this.btnMaxWin);
            this.pnlTitleBar.Controls.Add(this.btnMinWin);
            this.pnlTitleBar.Controls.Add(this.lblTitle);
            this.pnlTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitleBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTitleBar.Name = "pnlTitleBar";
            this.pnlTitleBar.Size = new System.Drawing.Size(1050, 42);
            this.pnlTitleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTitleBar_MouseDown);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(47, 62, 30);
            this.lblTitle.Location = new System.Drawing.Point(18, 11);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(145, 19);
            this.lblTitle.Text = "🍃  Đơn hàng của tôi";
            this.lblTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTitleBar_MouseDown);

            // btnMinWin
            this.btnMinWin.FlatAppearance.BorderSize = 0;
            this.btnMinWin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinWin.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            this.btnMinWin.Location = new System.Drawing.Point(920, 4);
            this.btnMinWin.Name = "btnMinWin";
            this.btnMinWin.Size = new System.Drawing.Size(40, 34);
            this.btnMinWin.Text = "—";
            this.btnMinWin.Click += (s, e) => this.WindowState = System.Windows.Forms.FormWindowState.Minimized;

            // btnMaxWin
            this.btnMaxWin.FlatAppearance.BorderSize = 0;
            this.btnMaxWin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaxWin.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            this.btnMaxWin.Location = new System.Drawing.Point(962, 4);
            this.btnMaxWin.Name = "btnMaxWin";
            this.btnMaxWin.Size = new System.Drawing.Size(40, 34);
            this.btnMaxWin.Text = "❐";
            this.btnMaxWin.Click += (s, e) => this.WindowState = (this.WindowState == System.Windows.Forms.FormWindowState.Maximized)
                ? System.Windows.Forms.FormWindowState.Normal : System.Windows.Forms.FormWindowState.Maximized;

            // btnCloseWin
            this.btnCloseWin.FlatAppearance.BorderSize = 0;
            this.btnCloseWin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseWin.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            this.btnCloseWin.Location = new System.Drawing.Point(1004, 4);
            this.btnCloseWin.Name = "btnCloseWin";
            this.btnCloseWin.Size = new System.Drawing.Size(40, 34);
            this.btnCloseWin.Text = "✕";
            this.btnCloseWin.Click += (s, e) => this.Close();

            // 
            // pnlBanner (Banner đồi chè & khung giấy nghệ thuật)
            // 
            this.pnlBanner.BackColor = System.Drawing.Color.FromArgb(95, 122, 56);
            this.pnlBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBanner.Location = new System.Drawing.Point(0, 42);
            this.pnlBanner.Name = "pnlBanner";
            this.pnlBanner.Size = new System.Drawing.Size(1050, 185);
            this.pnlBanner.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBanner_Paint);

            // 
            // dgvOrders (Bảng danh sách đơn hàng)
            // 
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.AllowUserToResizeRows = false;
            this.dgvOrders.BackgroundColor = System.Drawing.Color.FromArgb(247, 241, 227);
            this.dgvOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOrders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvOrders.GridColor = System.Drawing.Color.FromArgb(226, 217, 200);
            this.dgvOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvOrders.EnableHeadersVisualStyles = false;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.ReadOnly = false;
            this.dgvOrders.Location = new System.Drawing.Point(25, 245);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.Size = new System.Drawing.Size(1000, 315);

            // Header Style
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(85, 107, 47);
            headerStyle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvOrders.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvOrders.ColumnHeadersHeight = 48;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row Style
            rowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            rowStyle.BackColor = System.Drawing.Color.FromArgb(243, 236, 224);
            rowStyle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, System.Drawing.FontStyle.Regular);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(31, 36, 27);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(232, 223, 204);
            rowStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvOrders.RowsDefaultCellStyle = rowStyle;

            altRowStyle.BackColor = System.Drawing.Color.FromArgb(250, 246, 238);
            this.dgvOrders.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvOrders.RowTemplate.Height = 52;

            // Columns
            this.colChon.HeaderText = "☑";
            this.colChon.Name = "colChon";
            this.colChon.Width = 60;

            this.colMaDon.HeaderText = "🛍 Mã Đơn";
            this.colMaDon.Name = "colMaDon";
            this.colMaDon.ReadOnly = true;
            this.colMaDon.Width = 150;

            this.colNgayDat.HeaderText = "📅 Ngày Đặt";
            this.colNgayDat.Name = "colNgayDat";
            this.colNgayDat.ReadOnly = true;
            this.colNgayDat.Width = 220;

            this.colTongTien.HeaderText = "🪙 Tổng Tiền";
            this.colTongTien.Name = "colTongTien";
            this.colTongTien.ReadOnly = true;
            this.colTongTien.Width = 170;

            this.colTrangThai.HeaderText = "🏷 Trạng Thái";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            this.colTrangThai.Width = 220;

            this.colThaoTac.HeaderText = "Thao Tác";
            this.colThaoTac.Name = "colThaoTac";
            this.colThaoTac.ReadOnly = true;
            this.colThaoTac.Width = 180;

            this.dgvOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colChon, this.colMaDon, this.colNgayDat, this.colTongTien, this.colTrangThai, this.colThaoTac
            });

            this.dgvOrders.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvOrders_CellPainting);
            this.dgvOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrders_CellContentClick);

            // 
            // pnlFooter (Khu vực thông báo & nút bấm dưới cùng)
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(238, 229, 211);
            this.pnlFooter.Controls.Add(this.pnlNotify);
            this.pnlFooter.Controls.Add(this.btnLamMoi);
            this.pnlFooter.Controls.Add(this.btnDong);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 575);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1050, 145);

            // pnlNotify (Thanh thông báo bo tròn)
            this.pnlNotify.BackColor = System.Drawing.Color.FromArgb(250, 245, 234);
            this.pnlNotify.Controls.Add(this.lblNotify);
            this.pnlNotify.Location = new System.Drawing.Point(160, 20);
            this.pnlNotify.Name = "pnlNotify";
            this.pnlNotify.Size = new System.Drawing.Size(640, 46);
            this.pnlNotify.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlNotify_Paint);

            // lblNotify
            this.lblNotify.AutoSize = true;
            this.lblNotify.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, System.Drawing.FontStyle.Regular);
            this.lblNotify.ForeColor = System.Drawing.Color.FromArgb(44, 56, 30);
            this.lblNotify.Location = new System.Drawing.Point(20, 13);
            this.lblNotify.Name = "lblNotify";
            this.lblNotify.Text = "🔔  Đơn hàng #1047 vừa chuyển sang Đang pha chế";

            // btnLamMoi
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(206, 222, 138);
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(42, 59, 20);
            this.btnLamMoi.Location = new System.Drawing.Point(835, 18);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(190, 48);
            this.btnLamMoi.Text = "↻  Làm mới";
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.Paint += (s, e) => DrawRoundedButton(btnLamMoi, e, System.Drawing.Color.FromArgb(206, 222, 138), System.Drawing.Color.FromArgb(155, 176, 84));
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            // btnDong
            this.btnDong.BackColor = System.Drawing.Color.FromArgb(155, 148, 134);
            this.btnDong.FlatAppearance.BorderSize = 0;
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            this.btnDong.ForeColor = System.Drawing.Color.White;
            this.btnDong.Location = new System.Drawing.Point(820, 80);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(205, 50);
            this.btnDong.Text = "✕  Đóng";
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.Paint += (s, e) => DrawRoundedButton(btnDong, e, System.Drawing.Color.FromArgb(155, 148, 134), System.Drawing.Color.White);
            this.btnDong.Click += (s, e) => this.Close();

            // 
            // OrdersForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(247, 241, 227);
            this.ClientSize = new System.Drawing.Size(1050, 720);
            this.Controls.Add(this.dgvOrders);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlBanner);
            this.Controls.Add(this.pnlTitleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "OrdersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.OrdersForm_Load);

            this.pnlTitleBar.ResumeLayout(false);
            this.pnlTitleBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlNotify.ResumeLayout(false);
            this.pnlNotify.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnMinWin;
        private System.Windows.Forms.Button btnMaxWin;
        private System.Windows.Forms.Button btnCloseWin;
        private System.Windows.Forms.Panel pnlBanner;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colChon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayDat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThaoTac;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Panel pnlNotify;
        private System.Windows.Forms.Label lblNotify;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDong;
    }
}