using System;
using System.Drawing;
using System.Windows.Forms;
using BobaShop.AdminApp.Forms.Menu;
using BobaShop.AdminApp.Forms.Orders;
using BobaShop.AdminApp.Forms.Reports;
using BobaShop.AdminApp.Forms.Tables;
using BobaShop.AdminApp.Services;
using BobaShop.ClientNetworkLogic.Theme;

namespace BobaShop.AdminApp.Forms.Main
{
    public partial class AdminMainForm : Form
    {
        private readonly AdminLoginResult? _session;
        private Form? _activeChildForm;
        private LinkLabel lnkMenu = null!;
        private LinkLabel lnkTables = null!;
        private LinkLabel lnkReports = null!;

        public AdminMainForm()
        {
            InitializeComponent();
            AddMenuNavLink();
            BindEvents();
        }

        public AdminMainForm(AdminLoginResult session) : this()
        {
            _session = session;
            var displayName = string.IsNullOrWhiteSpace(session.FullName) ? session.Email : session.FullName;
            if (!string.IsNullOrWhiteSpace(displayName))
            {
                lblAccount.Text = displayName;
            }
            LayoutAccountRight();

            // Mở mặc định màn hình Quản lý đơn hàng
            OpenOrdersView();
        }

        public bool LoggedOut { get; private set; }

        private void AddMenuNavLink()
        {
            lnkMenu = new LinkLabel
            {
                AutoSize = true,
                Font = lnkOrders.Font,
                LinkColor = lnkOrders.LinkColor,
                ActiveLinkColor = lnkOrders.ActiveLinkColor,
                VisitedLinkColor = lnkOrders.VisitedLinkColor,
                LinkBehavior = lnkOrders.LinkBehavior,
                Text = "Quản lý Menu & Topping",
                Location = new Point(lnkOrders.Right + 32, lnkOrders.Top),
                Cursor = Cursors.Hand
            };
            pnlHeader.Controls.Add(lnkMenu);

            lnkTables = new LinkLabel
            {
                AutoSize = true,
                Font = lnkOrders.Font,
                LinkColor = lnkOrders.LinkColor,
                ActiveLinkColor = lnkOrders.ActiveLinkColor,
                VisitedLinkColor = lnkOrders.VisitedLinkColor,
                LinkBehavior = lnkOrders.LinkBehavior,
                Text = "Quản lý Bàn",
                Location = new Point(lnkMenu.Right + 32, lnkOrders.Top),
                Cursor = Cursors.Hand
            };
            pnlHeader.Controls.Add(lnkTables);

            lnkReports = new LinkLabel
            {
                AutoSize = true,
                Font = lnkOrders.Font,
                LinkColor = lnkOrders.LinkColor,
                ActiveLinkColor = lnkOrders.ActiveLinkColor,
                VisitedLinkColor = lnkOrders.VisitedLinkColor,
                LinkBehavior = lnkOrders.LinkBehavior,
                Text = "Báo cáo doanh thu",
                Location = new Point(lnkTables.Right + 32, lnkOrders.Top),
                Cursor = Cursors.Hand
            };
            pnlHeader.Controls.Add(lnkReports);
        }

        private void BindEvents()
        {
            pnlHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(228, 231, 236));
                int y = pnlHeader.ClientSize.Height - 1;
                e.Graphics.DrawLine(pen, 0, y, pnlHeader.ClientSize.Width, y);
            };

            pnlHeader.Resize += (_, _) => LayoutAccountRight();

            lnkOrders.LinkClicked += (_, _) => OpenOrdersView();
            lnkMenu.LinkClicked += (_, _) => OpenMenuView();
            lnkTables.LinkClicked += (_, _) => OpenTablesView();
            lnkReports.LinkClicked += (_, _) => OpenReportsView();

            lnkLogout.LinkClicked += (_, _) =>
            {
                LoggedOut = true;
                Close();
            };

            LayoutAccountRight();
        }

        private string? ResolveToken() =>
            _session?.GetType().GetProperty("Token")?.GetValue(_session) as string
            ?? _session?.GetType().GetProperty("AccessToken")?.GetValue(_session) as string;

        private void OpenOrdersView()
        {
            if (_activeChildForm is AdminOrdersForm) return;
            SetActiveNav(lnkOrders);
            OpenChildForm(new AdminOrdersForm(ResolveToken()));
        }

        private void OpenMenuView()
        {
            if (_activeChildForm is AdminMenuForm) return;
            SetActiveNav(lnkMenu);
            OpenChildForm(new AdminMenuForm(ResolveToken()));
        }

        private void OpenTablesView()
        {
            if (_activeChildForm is AdminTablesForm) return;
            SetActiveNav(lnkTables);
            OpenChildForm(new AdminTablesForm(ResolveToken()));
        }

        private void OpenReportsView()
        {
            if (_activeChildForm is AdminReportsForm) return;
            SetActiveNav(lnkReports);
            OpenChildForm(new AdminReportsForm(ResolveToken()));
        }

        private void SetActiveNav(LinkLabel active)
        {
            foreach (var link in new[] { lnkOrders, lnkMenu, lnkTables, lnkReports })
            {
                bool isCurrent = ReferenceEquals(link, active);
                var color = isCurrent ? AppColors.Primary : AppColors.TextPrimary;
                link.LinkColor = color;
                link.VisitedLinkColor = color;
                link.ActiveLinkColor = AppColors.PrimaryDark;
            }
        }

        private void OpenChildForm(Form childForm)
        {
            _activeChildForm?.Close();
            _activeChildForm?.Dispose();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();
            _activeChildForm = childForm;
        }

        private void LayoutAccountRight()
        {
            int h = pnlHeader.ClientSize.Height;
            int rightMargin = 28;

            lnkLogout.Location = new Point(
                pnlHeader.ClientSize.Width - rightMargin - lnkLogout.PreferredWidth,
                (h - lnkLogout.PreferredHeight) / 2);

            lblAccount.Location = new Point(
                lnkLogout.Left - 20 - lblAccount.PreferredWidth,
                (h - lblAccount.PreferredHeight) / 2);
        }
    }
}