using System;
using System.Drawing;
using System.Windows.Forms;
using Font = System.Drawing.Font;

namespace BobaShop.AdminApp.Forms.Tables
{
    partial class AdminTablesForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSummaryStats = null!;
        private Button btnRefresh = null!;
        private Button btnAddNew = null!;

        private Panel pnlBody = null!;
        private Panel pnlLeftCard = null!;
        private Panel pnlLeftTop = null!;
        private TextBox txtSearch = null!;
        private ComboBox cboAreaFilter = null!;
        private ComboBox cboStatusFilter = null!;
        private FlowLayoutPanel flpTables = null!;

        private Panel pnlRightColumn = null!;
        private Panel pnlRightCard = null!;
        private Label lblFormHeader = null!;
        private Label lblTableName = null!;
        private TextBox txtTableName = null!;
        private Label lblArea = null!;
        private ComboBox cboArea = null!;
        private Label lblCapacity = null!;
        private NumericUpDown numCapacity = null!;
        private Label lblStatus = null!;
        private ComboBox cboStatus = null!;
        private Label lblNote = null!;
        private TextBox txtNote = null!;
        private Panel pnlCurrentOrderBox = null!;
        private Label lblCurrentOrderTitle = null!;
        private Label lblCurrentOrderInfo = null!;

        private Panel pnlBottomActions = null!;
        private Button btnSave = null!;
        private Button btnQuickToggle = null!;
        private Button btnDelete = null!;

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
            btnAddNew = new Button();
            btnRefresh = new Button();
            lblSummaryStats = new Label();
            lblTitle = new Label();
            pnlBody = new Panel();
            pnlRightColumn = new Panel();
            pnlRightCard = new Panel();
            pnlCurrentOrderBox = new Panel();
            lblCurrentOrderInfo = new Label();
            lblCurrentOrderTitle = new Label();
            txtNote = new TextBox();
            lblNote = new Label();
            cboStatus = new ComboBox();
            lblStatus = new Label();
            numCapacity = new NumericUpDown();
            lblCapacity = new Label();
            cboArea = new ComboBox();
            lblArea = new Label();
            txtTableName = new TextBox();
            lblTableName = new Label();
            lblFormHeader = new Label();
            pnlBottomActions = new Panel();
            btnDelete = new Button();
            btnQuickToggle = new Button();
            btnSave = new Button();
            pnlLeftCard = new Panel();
            flpTables = new FlowLayoutPanel();
            pnlLeftTop = new Panel();
            cboStatusFilter = new ComboBox();
            cboAreaFilter = new ComboBox();
            txtSearch = new TextBox();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlRightColumn.SuspendLayout();
            pnlRightCard.SuspendLayout();
            pnlCurrentOrderBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
            pnlBottomActions.SuspendLayout();
            pnlLeftCard.SuspendLayout();
            pnlLeftTop.SuspendLayout();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnAddNew);
            pnlHeader.Controls.Add(btnRefresh);
            pnlHeader.Controls.Add(lblSummaryStats);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(23, 13, 23, 13);
            pnlHeader.Size = new Size(1714, 83);
            pnlHeader.TabIndex = 0;

            // lblTitle
            lblTitle.AutoSize = false;
            lblTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(28, 32, 36);
            lblTitle.Location = new Point(23, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(440, 57);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🪑  QUẢN LÝ BÀN & KHU VỰC";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            // lblSummaryStats
            lblSummaryStats.AutoSize = false;
            lblSummaryStats.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold);
            lblSummaryStats.ForeColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            lblSummaryStats.Location = new Point(475, 13);
            lblSummaryStats.Name = "lblSummaryStats";
            lblSummaryStats.Size = new Size(650, 57);
            lblSummaryStats.TabIndex = 1;
            lblSummaryStats.Text = "Tổng: 0 bàn  •  Trống: 0  •  Đang phục vụ: 0";
            lblSummaryStats.TextAlign = ContentAlignment.MiddleLeft;

            // btnRefresh
            btnRefresh.BackColor = Color.FromArgb(245, 246, 248);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Dock = DockStyle.Right;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(215, 218, 224);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnRefresh.ForeColor = Color.FromArgb(40, 44, 50);
            btnRefresh.Location = new Point(1355, 13);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(155, 57);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "↻  Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;

            // btnAddNew
            btnAddNew.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            btnAddNew.Cursor = Cursors.Hand;
            btnAddNew.Dock = DockStyle.Right;
            btnAddNew.FlatAppearance.BorderSize = 0;
            btnAddNew.FlatStyle = FlatStyle.Flat;
            btnAddNew.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnAddNew.ForeColor = Color.White;
            btnAddNew.Location = new Point(1510, 13);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(181, 57);
            btnAddNew.TabIndex = 3;
            btnAddNew.Text = "＋  Thêm bàn";
            btnAddNew.UseVisualStyleBackColor = false;

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(245, 246, 248);
            pnlBody.Controls.Add(pnlRightColumn);
            pnlBody.Controls.Add(pnlLeftCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 83);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(17, 20, 17, 20);
            pnlBody.Size = new Size(1714, 917);
            pnlBody.TabIndex = 1;

            // pnlLeftCard (Sơ đồ lưới các thẻ bàn)
            pnlLeftCard.BackColor = Color.White;
            pnlLeftCard.Controls.Add(flpTables);
            pnlLeftCard.Controls.Add(pnlLeftTop);
            pnlLeftCard.Dock = DockStyle.Left;
            pnlLeftCard.Location = new Point(17, 20);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Padding = new Padding(1, 2, 1, 2);
            pnlLeftCard.Size = new Size(760, 877);
            pnlLeftCard.TabIndex = 0;

            // pnlLeftTop
            pnlLeftTop.BackColor = Color.White;
            pnlLeftTop.Controls.Add(cboStatusFilter);
            pnlLeftTop.Controls.Add(cboAreaFilter);
            pnlLeftTop.Controls.Add(txtSearch);
            pnlLeftTop.Dock = DockStyle.Top;
            pnlLeftTop.Location = new Point(1, 2);
            pnlLeftTop.Name = "pnlLeftTop";
            pnlLeftTop.Padding = new Padding(16, 13, 16, 13);
            pnlLeftTop.Size = new Size(758, 140);
            pnlLeftTop.TabIndex = 0;

            // txtSearch
            txtSearch.BackColor = Color.FromArgb(249, 250, 251);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Dock = DockStyle.Top;
            txtSearch.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F);
            txtSearch.Location = new Point(16, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍  Tìm theo tên bàn hoặc số bàn...";
            txtSearch.Size = new Size(726, 34);
            txtSearch.TabIndex = 0;

            // cboAreaFilter
            cboAreaFilter.BackColor = Color.FromArgb(249, 250, 251);
            cboAreaFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAreaFilter.FlatStyle = FlatStyle.Flat;
            cboAreaFilter.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F);
            cboAreaFilter.Items.AddRange(new object[] { "Tất cả khu vực", "Tầng 1 - Sảnh chính", "Tầng 2 - Máy lạnh", "Ban công / Sân vườn" });
            cboAreaFilter.Location = new Point(16, 86);
            cboAreaFilter.Name = "cboAreaFilter";
            cboAreaFilter.Size = new Size(355, 33);
            cboAreaFilter.TabIndex = 1;

            // cboStatusFilter
            cboStatusFilter.BackColor = Color.FromArgb(249, 250, 251);
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.FlatStyle = FlatStyle.Flat;
            cboStatusFilter.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F);
            cboStatusFilter.Items.AddRange(new object[] { "Tất cả trạng thái", "Trống", "Đang phục vụ", "Đã đặt trước" });
            cboStatusFilter.Location = new Point(387, 86);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(355, 33);
            cboStatusFilter.TabIndex = 2;

            // flpTables
            flpTables.AutoScroll = true;
            flpTables.BackColor = Color.White;
            flpTables.Dock = DockStyle.Fill;
            flpTables.FlowDirection = FlowDirection.LeftToRight;
            flpTables.Location = new Point(1, 142);
            flpTables.Name = "flpTables";
            flpTables.Padding = new Padding(12, 12, 12, 16);
            flpTables.Size = new Size(758, 733);
            flpTables.TabIndex = 1;
            flpTables.WrapContents = true;

            // pnlRightColumn
            pnlRightColumn.BackColor = Color.FromArgb(245, 246, 248);
            pnlRightColumn.Controls.Add(pnlRightCard);
            pnlRightColumn.Controls.Add(pnlBottomActions);
            pnlRightColumn.Dock = DockStyle.Fill;
            pnlRightColumn.Location = new Point(777, 20);
            pnlRightColumn.Name = "pnlRightColumn";
            pnlRightColumn.Padding = new Padding(17, 0, 0, 0);
            pnlRightColumn.Size = new Size(920, 877);
            pnlRightColumn.TabIndex = 1;

            // pnlRightCard
            pnlRightCard.BackColor = Color.White;
            pnlRightCard.Controls.Add(pnlCurrentOrderBox);
            pnlRightCard.Controls.Add(txtNote);
            pnlRightCard.Controls.Add(lblNote);
            pnlRightCard.Controls.Add(cboStatus);
            pnlRightCard.Controls.Add(lblStatus);
            pnlRightCard.Controls.Add(numCapacity);
            pnlRightCard.Controls.Add(lblCapacity);
            pnlRightCard.Controls.Add(cboArea);
            pnlRightCard.Controls.Add(lblArea);
            pnlRightCard.Controls.Add(txtTableName);
            pnlRightCard.Controls.Add(lblTableName);
            pnlRightCard.Controls.Add(lblFormHeader);
            pnlRightCard.Dock = DockStyle.Fill;
            pnlRightCard.Location = new Point(17, 0);
            pnlRightCard.Name = "pnlRightCard";
            pnlRightCard.Size = new Size(903, 784);
            pnlRightCard.TabIndex = 0;

            // lblFormHeader
            lblFormHeader.BackColor = Color.White;
            lblFormHeader.Dock = DockStyle.Top;
            lblFormHeader.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11.5F, FontStyle.Bold);
            lblFormHeader.ForeColor = Color.FromArgb(28, 32, 36);
            lblFormHeader.Location = new Point(0, 0);
            lblFormHeader.Name = "lblFormHeader";
            lblFormHeader.Padding = new Padding(28, 0, 0, 0);
            lblFormHeader.Size = new Size(903, 64);
            lblFormHeader.TabIndex = 0;
            lblFormHeader.Text = "Thông tin chi tiết bàn";
            lblFormHeader.TextAlign = ContentAlignment.MiddleLeft;

            // lblTableName
            lblTableName.AutoSize = true;
            lblTableName.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F, FontStyle.Bold);
            lblTableName.ForeColor = Color.FromArgb(55, 62, 70);
            lblTableName.Location = new Point(28, 88);
            lblTableName.Name = "lblTableName";
            lblTableName.Size = new Size(109, 25);
            lblTableName.TabIndex = 1;
            lblTableName.Text = "Tên / Số bàn *";

            // txtTableName
            txtTableName.BackColor = Color.FromArgb(249, 250, 251);
            txtTableName.BorderStyle = BorderStyle.FixedSingle;
            txtTableName.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F);
            txtTableName.Location = new Point(28, 118);
            txtTableName.Name = "txtTableName";
            txtTableName.Size = new Size(400, 35);
            txtTableName.TabIndex = 2;

            // lblArea
            lblArea.AutoSize = true;
            lblArea.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F, FontStyle.Bold);
            lblArea.ForeColor = Color.FromArgb(55, 62, 70);
            lblArea.Location = new Point(460, 88);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(76, 25);
            lblArea.TabIndex = 3;
            lblArea.Text = "Khu vực";

            // cboArea
            cboArea.BackColor = Color.FromArgb(249, 250, 251);
            cboArea.DropDownStyle = ComboBoxStyle.DropDownList;
            cboArea.FlatStyle = FlatStyle.Flat;
            cboArea.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.2F);
            cboArea.Items.AddRange(new object[] { "Tầng 1 - Sảnh chính", "Tầng 2 - Máy lạnh", "Ban công / Sân vườn" });
            cboArea.Location = new Point(460, 118);
            cboArea.Name = "cboArea";
            cboArea.Size = new Size(405, 36);
            cboArea.TabIndex = 4;

            // lblCapacity
            lblCapacity.AutoSize = true;
            lblCapacity.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F, FontStyle.Bold);
            lblCapacity.ForeColor = Color.FromArgb(55, 62, 70);
            lblCapacity.Location = new Point(28, 176);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(134, 25);
            lblCapacity.TabIndex = 5;
            lblCapacity.Text = "Sức chứa (ghế) *";

            // numCapacity
            numCapacity.BackColor = Color.FromArgb(249, 250, 251);
            numCapacity.BorderStyle = BorderStyle.FixedSingle;
            numCapacity.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, FontStyle.Bold);
            numCapacity.Location = new Point(28, 206);
            numCapacity.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCapacity.Name = "numCapacity";
            numCapacity.Size = new Size(400, 35);
            numCapacity.TabIndex = 6;
            numCapacity.Value = new decimal(new int[] { 4, 0, 0, 0 });

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(55, 62, 70);
            lblStatus.Location = new Point(460, 176);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(125, 25);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Trạng thái bàn";

            // cboStatus
            cboStatus.BackColor = Color.FromArgb(249, 250, 251);
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FlatStyle = FlatStyle.Flat;
            cboStatus.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.2F);
            cboStatus.Items.AddRange(new object[] { "Trống", "Đang phục vụ", "Đã đặt trước" });
            cboStatus.Location = new Point(460, 206);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(405, 36);
            cboStatus.TabIndex = 8;

            // lblNote
            lblNote.AutoSize = true;
            lblNote.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F, FontStyle.Bold);
            lblNote.ForeColor = Color.FromArgb(55, 62, 70);
            lblNote.Location = new Point(28, 266);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(135, 25);
            lblNote.TabIndex = 9;
            lblNote.Text = "Ghi chú vị trí bàn";

            // txtNote
            txtNote.BackColor = Color.FromArgb(249, 250, 251);
            txtNote.BorderStyle = BorderStyle.FixedSingle;
            txtNote.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F);
            txtNote.Location = new Point(28, 296);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(837, 100);
            txtNote.TabIndex = 10;

            // pnlCurrentOrderBox
            pnlCurrentOrderBox.BackColor = Color.FromArgb(248, 250, 252);
            pnlCurrentOrderBox.Controls.Add(lblCurrentOrderInfo);
            pnlCurrentOrderBox.Controls.Add(lblCurrentOrderTitle);
            pnlCurrentOrderBox.Location = new Point(28, 424);
            pnlCurrentOrderBox.Name = "pnlCurrentOrderBox";
            pnlCurrentOrderBox.Padding = new Padding(18, 14, 18, 14);
            pnlCurrentOrderBox.Size = new Size(837, 118);
            pnlCurrentOrderBox.TabIndex = 11;

            // lblCurrentOrderTitle
            lblCurrentOrderTitle.AutoSize = true;
            lblCurrentOrderTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F, FontStyle.Bold);
            lblCurrentOrderTitle.ForeColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            lblCurrentOrderTitle.Location = new Point(18, 14);
            lblCurrentOrderTitle.Name = "lblCurrentOrderTitle";
            lblCurrentOrderTitle.Size = new Size(216, 25);
            lblCurrentOrderTitle.TabIndex = 0;
            lblCurrentOrderTitle.Text = "Thông tin phục vụ hiện tại";

            // lblCurrentOrderInfo
            lblCurrentOrderInfo.AutoSize = true;
            lblCurrentOrderInfo.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F);
            lblCurrentOrderInfo.ForeColor = Color.FromArgb(75, 82, 90);
            lblCurrentOrderInfo.Location = new Point(18, 48);
            lblCurrentOrderInfo.Name = "lblCurrentOrderInfo";
            lblCurrentOrderInfo.Size = new Size(340, 25);
            lblCurrentOrderInfo.TabIndex = 1;
            lblCurrentOrderInfo.Text = "Bàn hiện đang trống, sẵn sàng đón khách.";

            // pnlBottomActions
            pnlBottomActions.BackColor = Color.FromArgb(245, 246, 248);
            pnlBottomActions.Controls.Add(btnDelete);
            pnlBottomActions.Controls.Add(btnQuickToggle);
            pnlBottomActions.Controls.Add(btnSave);
            pnlBottomActions.Dock = DockStyle.Bottom;
            pnlBottomActions.Location = new Point(17, 784);
            pnlBottomActions.Name = "pnlBottomActions";
            pnlBottomActions.Size = new Size(903, 93);
            pnlBottomActions.TabIndex = 1;

            // btnSave
            btnSave.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(0, 17);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(260, 68);
            btnSave.TabIndex = 0;
            btnSave.Text = "✔   Lưu thay đổi";
            btnSave.UseVisualStyleBackColor = false;

            // btnQuickToggle
            btnQuickToggle.BackColor = Color.FromArgb(25, 118, 210);
            btnQuickToggle.Cursor = Cursors.Hand;
            btnQuickToggle.FlatAppearance.BorderSize = 0;
            btnQuickToggle.FlatStyle = FlatStyle.Flat;
            btnQuickToggle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnQuickToggle.ForeColor = Color.White;
            btnQuickToggle.Location = new Point(276, 17);
            btnQuickToggle.Name = "btnQuickToggle";
            btnQuickToggle.Size = new Size(270, 68);
            btnQuickToggle.TabIndex = 1;
            btnQuickToggle.Text = "🔄   Dọn bàn / Trả trống";
            btnQuickToggle.UseVisualStyleBackColor = false;

            // btnDelete
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.BackColor = Color.FromArgb(235, 87, 78);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(713, 17);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(190, 68);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "✕   Xóa bàn";
            btnDelete.UseVisualStyleBackColor = false;

            // AdminTablesForm
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(1714, 1000);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1419, 829);
            Name = "AdminTablesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Drink Management POS — Quản lý Bàn & Khu vực";

            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlRightColumn.ResumeLayout(false);
            pnlRightCard.ResumeLayout(false);
            pnlRightCard.PerformLayout();
            pnlCurrentOrderBox.ResumeLayout(false);
            pnlCurrentOrderBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
            pnlBottomActions.ResumeLayout(false);
            pnlLeftCard.ResumeLayout(false);
            pnlLeftTop.ResumeLayout(false);
            pnlLeftTop.PerformLayout();
            ResumeLayout(false);
        }
    }
}