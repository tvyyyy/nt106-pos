using System;
using System.Drawing;
using System.Windows.Forms;
using Font = System.Drawing.Font;

namespace BobaShop.AdminApp.Forms.Main
{
    partial class AdminMainForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private LinkLabel lnkOrders = null!;
        private Label lblAccount = null!;
        private LinkLabel lnkLogout = null!;
        private Panel pnlContent = null!;
        private Label lblWelcome = null!;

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
            lnkLogout = new LinkLabel();
            lblAccount = new Label();
            lnkOrders = new LinkLabel();
            pnlContent = new Panel();
            lblWelcome = new Label();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Surface;
            pnlHeader.Controls.Add(lnkLogout);
            pnlHeader.Controls.Add(lblAccount);
            pnlHeader.Controls.Add(lnkOrders);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(4, 5, 4, 5);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1714, 113);
            pnlHeader.TabIndex = 0;
            // 
            // lnkLogout
            // 
            lnkLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lnkLogout.AutoSize = true;
            lnkLogout.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold);
            lnkLogout.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkLogout.LinkColor = BobaShop.ClientNetworkLogic.Theme.AppColors.TextSecondary;
            lnkLogout.Location = new Point(1579, 42);
            lnkLogout.Margin = new Padding(4, 0, 4, 0);
            lnkLogout.Name = "lnkLogout";
            lnkLogout.Size = new Size(110, 28);
            lnkLogout.TabIndex = 3;
            lnkLogout.TabStop = true;
            lnkLogout.Text = "Đăng xuất";
            // 
            // lblAccount
            // 
            lblAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAccount.AutoSize = true;
            lblAccount.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold);
            lblAccount.ForeColor = Color.FromArgb(30, 34, 38);
            lblAccount.Location = new Point(1407, 42);
            lblAccount.Margin = new Padding(4, 0, 4, 0);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(136, 28);
            lblAccount.TabIndex = 2;
            lblAccount.Text = "Quản trị viên";
            lblAccount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lnkOrders
            // 
            lnkOrders.AutoSize = true;
            lnkOrders.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, FontStyle.Bold);
            lnkOrders.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkOrders.LinkColor = BobaShop.ClientNetworkLogic.Theme.AppColors.TextPrimary;
            lnkOrders.Location = new Point(91, 42);
            lnkOrders.Margin = new Padding(4, 0, 4, 0);
            lnkOrders.Name = "lnkOrders";
            lnkOrders.Size = new Size(190, 30);
            lnkOrders.TabIndex = 1;
            lnkOrders.TabStop = true;
            lnkOrders.Text = "Quản lý đơn hàng";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(245, 246, 248);
            pnlContent.Controls.Add(lblWelcome);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 113);
            pnlContent.Margin = new Padding(4, 5, 4, 5);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1714, 887);
            pnlContent.TabIndex = 1;
            // 
            // lblWelcome
            // 
            lblWelcome.Dock = DockStyle.Fill;
            lblWelcome.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F);
            lblWelcome.ForeColor = Color.FromArgb(100, 105, 112);
            lblWelcome.Location = new Point(0, 0);
            lblWelcome.Margin = new Padding(4, 0, 4, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(1714, 887);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Bạn đã đăng nhập với quyền quản lý.\nBấm \"Quản lý đơn hàng\" trên thanh điều hướng để xem và xử lý đơn.";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AdminMainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(1714, 1000);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1362, 796);
            Name = "AdminMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Drink Management POS — Quản trị";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}