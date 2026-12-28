using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using Font = System.Drawing.Font;

namespace BobaShop.AdminApp.Forms.Menu
{
    partial class AdminMenuForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Button btnTabProducts = null!;
        private Button btnTabToppings = null!;
        private Button btnRefresh = null!;
        private Button btnAddNew = null!;

        private Panel pnlBody = null!;
        private Panel pnlLeftCard = null!;
        private Panel pnlLeftTop = null!;
        private TextBox txtSearch = null!;
        private ComboBox cboCategoryFilter = null!;
        private ComboBox cboStatusFilter = null!;
        private FlowLayoutPanel flpItems = null!;

        private Panel pnlRightColumn = null!;
        private Panel pnlRightCard = null!;
        private Label lblFormHeader = null!;
        private PictureBox picProductImage = null!;
        private Button btnChooseImage = null!;
        private Label lblImageHint = null!;

        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;
        private Label lblBasePrice = null!;
        private NumericUpDown numBasePrice = null!;
        private Label lblDescription = null!;
        private TextBox txtDescription = null!;
        private CheckBox chkIsAvailable = null!;

        private Panel pnlBottomActions = null!;
        private Button btnSave = null!;
        private Button btnToggleStatus = null!;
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
            btnTabToppings = new Button();
            btnTabProducts = new Button();
            lblTitle = new Label();
            pnlBody = new Panel();
            pnlRightColumn = new Panel();
            pnlRightCard = new Panel();
            chkIsAvailable = new CheckBox();
            txtDescription = new TextBox();
            lblDescription = new Label();
            numBasePrice = new NumericUpDown();
            lblBasePrice = new Label();
            cboCategory = new ComboBox();
            lblCategory = new Label();
            txtName = new TextBox();
            lblName = new Label();
            lblImageHint = new Label();
            btnChooseImage = new Button();
            picProductImage = new PictureBox();
            lblFormHeader = new Label();
            pnlBottomActions = new Panel();
            btnDelete = new Button();
            btnToggleStatus = new Button();
            btnSave = new Button();
            pnlLeftCard = new Panel();
            flpItems = new FlowLayoutPanel();
            pnlLeftTop = new Panel();
            cboStatusFilter = new ComboBox();
            cboCategoryFilter = new ComboBox();
            txtSearch = new TextBox();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlRightColumn.SuspendLayout();
            pnlRightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBasePrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            pnlBottomActions.SuspendLayout();
            pnlLeftCard.SuspendLayout();
            pnlLeftTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Surface;
            pnlHeader.Controls.Add(btnAddNew);
            pnlHeader.Controls.Add(btnRefresh);
            pnlHeader.Controls.Add(btnTabToppings);
            pnlHeader.Controls.Add(btnTabProducts);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(23, 13, 23, 13);
            pnlHeader.Size = new Size(1714, 83);
            pnlHeader.TabIndex = 0;
            // 
            // btnAddNew
            // 
            btnAddNew.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            btnAddNew.Cursor = Cursors.Hand;
            btnAddNew.Dock = DockStyle.Right;
            btnAddNew.FlatAppearance.BorderSize = 0;
            btnAddNew.FlatStyle = FlatStyle.Flat;
            btnAddNew.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnAddNew.ForeColor = Color.White;
            btnAddNew.Location = new Point(1355, 13);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(181, 57);
            btnAddNew.TabIndex = 4;
            btnAddNew.Text = "＋  Thêm mới";
            btnAddNew.UseVisualStyleBackColor = false;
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
            btnRefresh.Location = new Point(1536, 13);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(155, 57);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "↻  Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnTabToppings
            // 
            btnTabToppings.BackColor = Color.FromArgb(236, 239, 244);
            btnTabToppings.Cursor = Cursors.Hand;
            btnTabToppings.FlatAppearance.BorderSize = 0;
            btnTabToppings.FlatStyle = FlatStyle.Flat;
            btnTabToppings.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnTabToppings.ForeColor = Color.FromArgb(55, 62, 70);
            btnTabToppings.Location = new Point(665, 18);
            btnTabToppings.Name = "btnTabToppings";
            btnTabToppings.Size = new Size(145, 46);
            btnTabToppings.TabIndex = 2;
            btnTabToppings.Text = "Topping";
            btnTabToppings.UseVisualStyleBackColor = false;
            // 
            // btnTabProducts
            // 
            btnTabProducts.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            btnTabProducts.Cursor = Cursors.Hand;
            btnTabProducts.FlatAppearance.BorderSize = 0;
            btnTabProducts.FlatStyle = FlatStyle.Flat;
            btnTabProducts.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnTabProducts.ForeColor = Color.White;
            btnTabProducts.Location = new Point(500, 18);
            btnTabProducts.Name = "btnTabProducts";
            btnTabProducts.Size = new Size(155, 46);
            btnTabProducts.TabIndex = 1;
            btnTabProducts.Text = "Đồ uống (Menu)";
            btnTabProducts.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(28, 32, 36);
            lblTitle.Location = new Point(23, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(460, 57);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📋  QUẢN LÝ MENU & TOPPING";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(245, 246, 248);
            pnlBody.Controls.Add(pnlRightColumn);
            pnlBody.Controls.Add(pnlLeftCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 83);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(17, 20, 17, 20);
            pnlBody.Size = new Size(1714, 917);
            pnlBody.TabIndex = 1;
            // 
            // pnlRightColumn
            // 
            pnlRightColumn.BackColor = Color.FromArgb(245, 246, 248);
            pnlRightColumn.Controls.Add(pnlRightCard);
            pnlRightColumn.Controls.Add(pnlBottomActions);
            pnlRightColumn.Dock = DockStyle.Fill;
            pnlRightColumn.Location = new Point(557, 20);
            pnlRightColumn.Name = "pnlRightColumn";
            pnlRightColumn.Padding = new Padding(17, 0, 0, 0);
            pnlRightColumn.Size = new Size(1140, 877);
            pnlRightColumn.TabIndex = 1;
            // 
            // pnlRightCard
            // 
            pnlRightCard.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Surface;
            pnlRightCard.Controls.Add(chkIsAvailable);
            pnlRightCard.Controls.Add(txtDescription);
            pnlRightCard.Controls.Add(lblDescription);
            pnlRightCard.Controls.Add(numBasePrice);
            pnlRightCard.Controls.Add(lblBasePrice);
            pnlRightCard.Controls.Add(cboCategory);
            pnlRightCard.Controls.Add(lblCategory);
            pnlRightCard.Controls.Add(txtName);
            pnlRightCard.Controls.Add(lblName);
            pnlRightCard.Controls.Add(lblImageHint);
            pnlRightCard.Controls.Add(btnChooseImage);
            pnlRightCard.Controls.Add(picProductImage);
            pnlRightCard.Controls.Add(lblFormHeader);
            pnlRightCard.Dock = DockStyle.Fill;
            pnlRightCard.Location = new Point(17, 0);
            pnlRightCard.Name = "pnlRightCard";
            pnlRightCard.Size = new Size(1123, 784);
            pnlRightCard.TabIndex = 0;
            // 
            // chkIsAvailable
            // 
            chkIsAvailable.AutoSize = true;
            chkIsAvailable.Checked = true;
            chkIsAvailable.CheckState = CheckState.Checked;
            chkIsAvailable.Cursor = Cursors.Hand;
            chkIsAvailable.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold);
            chkIsAvailable.ForeColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            chkIsAvailable.Location = new Point(225, 452);
            chkIsAvailable.Name = "chkIsAvailable";
            chkIsAvailable.Size = new Size(304, 32);
            chkIsAvailable.TabIndex = 12;
            chkIsAvailable.Text = "Đang mở bán trên thực đơn";
            chkIsAvailable.UseVisualStyleBackColor = true;
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.FromArgb(249, 250, 251);
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Description;
            txtDescription.Location = new Point(225, 298);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(840, 130);
            txtDescription.TabIndex = 11;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Description;
            lblDescription.ForeColor = Color.FromArgb(55, 62, 70);
            lblDescription.Location = new Point(225, 268);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(165, 28);
            lblDescription.TabIndex = 10;
            lblDescription.Text = "Mô tả sản phẩm";
            // 
            // numBasePrice
            // 
            numBasePrice.BackColor = Color.FromArgb(249, 250, 251);
            numBasePrice.BorderStyle = BorderStyle.FixedSingle;
            numBasePrice.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Price;
            numBasePrice.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numBasePrice.Location = new Point(665, 208);
            numBasePrice.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numBasePrice.Name = "numBasePrice";
            numBasePrice.Size = new Size(400, 35);
            numBasePrice.TabIndex = 9;
            numBasePrice.ThousandsSeparator = true;
            // 
            // lblBasePrice
            // 
            lblBasePrice.AutoSize = true;
            lblBasePrice.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Price;
            lblBasePrice.ForeColor = Color.FromArgb(55, 62, 70);
            lblBasePrice.Location = new Point(665, 178);
            lblBasePrice.Name = "lblBasePrice";
            lblBasePrice.Size = new Size(163, 28);
            lblBasePrice.TabIndex = 8;
            lblBasePrice.Text = "Giá bán (VNĐ) *";
            // 
            // cboCategory
            // 
            cboCategory.BackColor = Color.FromArgb(249, 250, 251);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FlatStyle = FlatStyle.Flat;
            cboCategory.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.2F);
            cboCategory.Items.AddRange(new object[] { "Trà sữa", "Trà trái cây", "Đá xay", "Cà phê" });
            cboCategory.Location = new Point(225, 208);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(400, 36);
            cboCategory.TabIndex = 7;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(55, 62, 70);
            lblCategory.Location = new Point(225, 178);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(108, 28);
            lblCategory.TabIndex = 6;
            lblCategory.Text = "Danh mục";
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(249, 250, 251);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F);
            txtName.Location = new Point(225, 122);
            txtName.Name = "txtName";
            txtName.Size = new Size(840, 35);
            txtName.TabIndex = 5;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(55, 62, 70);
            lblName.Location = new Point(225, 92);
            lblName.Name = "lblName";
            lblName.Size = new Size(145, 28);
            lblName.TabIndex = 4;
            lblName.Text = "Tên đồ uống *";
            // 
            // lblImageHint
            // 
            lblImageHint.AutoSize = true;
            lblImageHint.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(8.5F);
            lblImageHint.ForeColor = Color.FromArgb(120, 125, 132);
            lblImageHint.Location = new Point(32, 298);
            lblImageHint.Name = "lblImageHint";
            lblImageHint.Size = new Size(164, 23);
            lblImageHint.TabIndex = 3;
            lblImageHint.Text = "PNG / JPG (tỷ lệ 1:1)";
            // 
            // btnChooseImage
            // 
            btnChooseImage.BackColor = Color.FromArgb(245, 246, 248);
            btnChooseImage.Cursor = Cursors.Hand;
            btnChooseImage.FlatAppearance.BorderColor = Color.FromArgb(210, 214, 220);
            btnChooseImage.FlatStyle = FlatStyle.Flat;
            btnChooseImage.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnChooseImage.ForeColor = Color.FromArgb(40, 44, 50);
            btnChooseImage.Location = new Point(32, 254);
            btnChooseImage.Name = "btnChooseImage";
            btnChooseImage.Size = new Size(150, 38);
            btnChooseImage.TabIndex = 2;
            btnChooseImage.Text = "🖼  Chọn ảnh...";
            btnChooseImage.UseVisualStyleBackColor = false;
            // 
            // picProductImage
            // 
            picProductImage.BackColor = Color.FromArgb(245, 240, 232);
            picProductImage.Location = new Point(32, 92);
            picProductImage.Name = "picProductImage";
            picProductImage.Size = new Size(150, 150);
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            picProductImage.TabIndex = 1;
            picProductImage.TabStop = false;
            // 
            // lblFormHeader
            // 
            lblFormHeader.BackColor = Color.LightGoldenrodYellow;
            lblFormHeader.Dock = DockStyle.Top;
            lblFormHeader.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11.5F, FontStyle.Bold);
            lblFormHeader.ForeColor = Color.FromArgb(28, 32, 36);
            lblFormHeader.Location = new Point(0, 0);
            lblFormHeader.Name = "lblFormHeader";
            lblFormHeader.Padding = new Padding(28, 0, 0, 0);
            lblFormHeader.Size = new Size(1123, 64);
            lblFormHeader.TabIndex = 0;
            lblFormHeader.Text = "Thông tin chi tiết đồ uống";
            lblFormHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBottomActions
            // 
            pnlBottomActions.BackColor = Color.FromArgb(245, 246, 248);
            pnlBottomActions.Controls.Add(btnDelete);
            pnlBottomActions.Controls.Add(btnToggleStatus);
            pnlBottomActions.Controls.Add(btnSave);
            pnlBottomActions.Dock = DockStyle.Bottom;
            pnlBottomActions.Location = new Point(17, 784);
            pnlBottomActions.Name = "pnlBottomActions";
            pnlBottomActions.Size = new Size(1123, 93);
            pnlBottomActions.TabIndex = 1;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.BackColor = Color.FromArgb(235, 87, 78);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(913, 17);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(210, 68);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "✕   Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnToggleStatus
            // 
            btnToggleStatus.BackColor = Color.FromArgb(237, 137, 54);
            btnToggleStatus.Cursor = Cursors.Hand;
            btnToggleStatus.FlatAppearance.BorderSize = 0;
            btnToggleStatus.FlatStyle = FlatStyle.Flat;
            btnToggleStatus.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnToggleStatus.ForeColor = Color.White;
            btnToggleStatus.Location = new Point(296, 17);
            btnToggleStatus.Name = "btnToggleStatus";
            btnToggleStatus.Size = new Size(240, 68);
            btnToggleStatus.TabIndex = 1;
            btnToggleStatus.Text = "⏸   Tạm hết hàng";
            btnToggleStatus.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(0, 17);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(280, 68);
            btnSave.TabIndex = 0;
            btnSave.Text = "✔   Lưu thay đổi";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // pnlLeftCard
            // 
            pnlLeftCard.BackColor = Color.White;
            pnlLeftCard.Controls.Add(flpItems);
            pnlLeftCard.Controls.Add(pnlLeftTop);
            pnlLeftCard.Dock = DockStyle.Left;
            pnlLeftCard.Location = new Point(17, 20);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Padding = new Padding(1, 2, 1, 2);
            pnlLeftCard.Size = new Size(540, 877);
            pnlLeftCard.TabIndex = 0;
            // 
            // flpItems
            // 
            flpItems.AutoScroll = true;
            flpItems.BackColor = Color.White;
            flpItems.Dock = DockStyle.Fill;
            flpItems.FlowDirection = FlowDirection.TopDown;
            flpItems.Location = new Point(1, 142);
            flpItems.Name = "flpItems";
            flpItems.Size = new Size(538, 733);
            flpItems.TabIndex = 1;
            flpItems.WrapContents = false;
            // 
            // pnlLeftTop
            // 
            pnlLeftTop.BackColor = Color.White;
            pnlLeftTop.Controls.Add(cboStatusFilter);
            pnlLeftTop.Controls.Add(cboCategoryFilter);
            pnlLeftTop.Controls.Add(txtSearch);
            pnlLeftTop.Dock = DockStyle.Top;
            pnlLeftTop.Location = new Point(1, 2);
            pnlLeftTop.Name = "pnlLeftTop";
            pnlLeftTop.Padding = new Padding(14, 13, 14, 13);
            pnlLeftTop.Size = new Size(538, 140);
            pnlLeftTop.TabIndex = 0;
            // 
            // cboStatusFilter
            // 
            cboStatusFilter.BackColor = Color.FromArgb(249, 250, 251);
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.FlatStyle = FlatStyle.Flat;
            cboStatusFilter.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F);
            cboStatusFilter.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang bán", "Hết hàng / Ngừng bán" });
            cboStatusFilter.Location = new Point(279, 86);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(245, 33);
            cboStatusFilter.TabIndex = 2;
            // 
            // cboCategoryFilter
            // 
            cboCategoryFilter.BackColor = Color.FromArgb(249, 250, 251);
            cboCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoryFilter.FlatStyle = FlatStyle.Flat;
            cboCategoryFilter.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F);
            cboCategoryFilter.Items.AddRange(new object[] { "Tất cả danh mục", "Trà sữa", "Trà trái cây", "Đá xay", "Cà phê" });
            cboCategoryFilter.Location = new Point(14, 86);
            cboCategoryFilter.Name = "cboCategoryFilter";
            cboCategoryFilter.Size = new Size(255, 33);
            cboCategoryFilter.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(249, 250, 251);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Dock = DockStyle.Top;
            txtSearch.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F);
            txtSearch.Location = new Point(14, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍  Tìm tên món hoặc topping...";
            txtSearch.Size = new Size(510, 34);
            txtSearch.TabIndex = 0;
            // 
            // AdminMenuForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(1714, 1000);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1419, 829);
            Name = "AdminMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Drink Management POS — Quản lý Menu & Topping";
            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlRightColumn.ResumeLayout(false);
            pnlRightCard.ResumeLayout(false);
            pnlRightCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBasePrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            pnlBottomActions.ResumeLayout(false);
            pnlLeftCard.ResumeLayout(false);
            pnlLeftTop.ResumeLayout(false);
            pnlLeftTop.PerformLayout();
            ResumeLayout(false);
        }
    }
}