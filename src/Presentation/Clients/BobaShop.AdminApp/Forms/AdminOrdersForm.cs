using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobaShop.Application.DTOs.Orders;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.ClientNetworkLogic.Services;
using BobaShop.Domain.Enums;

namespace BobaShop.AdminApp.Forms.Orders
{
    public partial class AdminOrdersForm : Form
    {
        private readonly string _accessToken;
        private readonly OrderApiService _orderApi = new();
        private OrderSignalRClient? _signalRClient;
        private List<OrderSummaryDto> _allOrders = new();
        private OrderDto? _selectedOrder;

        public AdminOrdersForm(string? accessToken = null)
        {
            _accessToken = accessToken ?? string.Empty;
            InitializeComponent();
            cboStatusFilter.SelectedIndex = 0;
            SetupStyling();
            SetupEvents();
        }

        private void SetupStyling()
        {
            pnlHeader.Paint += (_, e) => { using var pen = new Pen(Color.FromArgb(228, 231, 236)); e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1); };
            pnlLeftTop.Paint += (_, e) => { using var pen = new Pen(Color.FromArgb(235, 237, 242)); e.Graphics.DrawLine(pen, 0, pnlLeftTop.Height - 1, pnlLeftTop.Width, pnlLeftTop.Height - 1); };
            lblItemsHeader.Paint += (_, e) => { using var pen = new Pen(Color.FromArgb(232, 235, 240)); e.Graphics.DrawLine(pen, 0, lblItemsHeader.Height - 1, lblItemsHeader.Width, lblItemsHeader.Height - 1); };
            ApplyCardBorder(pnlLeftCard, 12);
            ApplyCardBorder(pnlSummaryCard, 12);
            ApplyCardBorder(pnlItemsCard, 12);
            flpOrders.Padding = new Padding(0, 2, 0, 14);
            ApplyRoundRegion(lblStatusBadge, 14);
            ApplyRoundRegion(btnRefresh, 8);
            ApplyRoundRegion(btnAdvanceStatus, 10);
            ApplyRoundRegion(btnCancelOrder, 10);
        }

        private void SetupEvents()
        {
            btnRefresh.Click += async (_, _) => await LoadOrdersAsync();
            txtSearch.TextChanged += (_, _) => RenderOrderList();
            cboStatusFilter.SelectedIndexChanged += (_, _) => RenderOrderList();
            btnAdvanceStatus.Click += async (_, _) => await AdvanceOrderStatusAsync();
            btnCancelOrder.Click += async (_, _) => await CancelOrderWithReasonAsync();
            flpOrders.Resize += (_, _) => { int w = Math.Max(220, flpOrders.ClientSize.Width - 20); foreach (Control c in flpOrders.Controls) c.Width = w; };
            flpOrderItems.Resize += (_, _) => { foreach (Control c in flpOrderItems.Controls) c.Width = flpOrderItems.ClientSize.Width; };

            Load += async (_, _) =>
            {
                var spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.FromArgb(245, 246, 248) };
                pnlRightColumn.Controls.Add(spacer);
                pnlRightColumn.Controls.SetChildIndex(spacer, 1);
                ApplyRoundRegion(lblStatusBadge, 14);
                ApplyRoundRegion(btnRefresh, 8);
                ApplyRoundRegion(btnAdvanceStatus, 10);
                ApplyRoundRegion(btnCancelOrder, 10);
                await LoadOrdersAsync();
                await InitSignalRAsync();
            };

            FormClosing += async (_, _) =>
            {
                if (_signalRClient is not null) { await _signalRClient.DisposeAsync(); _signalRClient = null; }
                _orderApi.Dispose();
            };
        }

        private async Task InitSignalRAsync()
        {
            try
            {
                _signalRClient = new OrderSignalRClient(accessToken: ResolveToken());
                _signalRClient.OrderCreated += _ => RefreshFromSignalR();
                _signalRClient.OrderStatusChanged += _ => RefreshFromSignalR();
                await _signalRClient.StartAsync();
            }
            catch { }
        }

        private void RefreshFromSignalR()
        {
            if (IsDisposed) return;
            if (InvokeRequired) Invoke(new Action(() => _ = LoadOrdersAsync()));
            else _ = LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            btnRefresh.Enabled = false;
            try
            {
                var result = await _orderApi.GetManagerOrdersAsync(accessToken: ResolveToken());
                if (result.Success && result.Data is not null)
                {
                    _allOrders = result.Data.ToList();
                    RenderOrderList();
                    if (_allOrders.Count > 0)
                    {
                        var targetId = _selectedOrder is not null && _allOrders.Any(x => x.OrderID == _selectedOrder.OrderID)
                            ? _selectedOrder.OrderID : _allOrders[0].OrderID;
                        await SelectOrderAsync(targetId);
                    }
                    else ClearOrderDetail();
                }
                else ClearOrderDetail();
            }
            finally { btnRefresh.Enabled = true; }
        }

        private void ClearOrderDetail()
        {
            _selectedOrder = null;
            lblOrderIdValue.Text = "--";
            lblCustomerValue.Text = "--";
            lblDateValue.Text = "--";
            lblTotalValue.Text = "0 ₫";
            lblOrderMeta.Text = "Chưa có đơn hàng nào";
            lblStatusBadge.Text = "--";
            flpOrderItems.Controls.Clear();
            btnAdvanceStatus.Enabled = false;
            btnCancelOrder.Enabled = false;
        }

        private void RenderOrderList()
        {
            flpOrders.SuspendLayout();
            flpOrders.Controls.Clear();

            string kw = txtSearch.Text.Trim().TrimStart('#');
            OrderStatus? statusFilter = cboStatusFilter.SelectedIndex switch
            {
                1 => OrderStatus.Pending,
                2 => OrderStatus.Preparing,
                3 => OrderStatus.Completed,
                4 => OrderStatus.Cancelled,
                _ => null
            };

            var query = _allOrders.AsEnumerable();
            if (statusFilter.HasValue) query = query.Where(o => o.Status == statusFilter.Value);
            if (!string.IsNullOrEmpty(kw))
            {
                query = query.Where(o =>
                    o.OrderID.ToString().Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    o.UserID.ToString().Contains(kw, StringComparison.OrdinalIgnoreCase));
            }

            int width = flpOrders.ClientSize.Width;
            foreach (var order in query) flpOrders.Controls.Add(CreateOrderCard(order, width));
            flpOrders.ResumeLayout(true);
        }

        private Panel CreateOrderCard(OrderSummaryDto order, int width)
        {
            bool isSelected = _selectedOrder?.OrderID == order.OrderID;
            var card = new Panel { Size = new Size(Math.Max(220, width - 20), 82), BackColor = isSelected ? Color.FromArgb(232, 245, 224) : Color.White, Margin = new Padding(10, 14, 10, 0), Cursor = Cursors.Hand };
            ApplyRoundRegion(card, 8);
            card.Paint += (_, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using var path = CreateRoundRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 8); using var pen = new Pen(isSelected ? Color.FromArgb(168, 208, 148) : Color.FromArgb(230, 233, 238), 1.2f); e.Graphics.DrawPath(pen, path); };

            var localTime = order.CreatedAt.Kind == DateTimeKind.Utc ? order.CreatedAt.ToLocalTime() : order.CreatedAt;
            var lblId = new Label { AutoSize = true, Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, FontStyle.Bold), ForeColor = Color.FromArgb(28, 32, 36), Text = $"#{order.OrderID} • Khách #{order.UserID}", Location = new Point(14, 14) };
            var lblDate = new Label { AutoSize = true, Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9F), ForeColor = Color.FromArgb(95, 100, 108), Text = $"{localTime:dd/MM/yyyy HH:mm}", Location = new Point(14, 46) };
            var (stText, stBg, stFg) = GetStatusStyle(order.Status);
            var lblBadge = new Label { AutoSize = false, Size = new Size(134, 24), BackColor = stBg, ForeColor = stFg, Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(8.5F, FontStyle.Bold), Text = stText, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(card.Width - 146, 12), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            ApplyRoundRegion(lblBadge, 12);
            var lblPrice = new Label { AutoSize = false, Size = new Size(134, 22), Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold), ForeColor = Color.FromArgb(28, 32, 36), Text = Formatter.Currency(order.FinalAmount), TextAlign = ContentAlignment.MiddleRight, Location = new Point(card.Width - 146, 45), Anchor = AnchorStyles.Top | AnchorStyles.Right };

            void Pick(object? _, EventArgs __) => _ = SelectOrderAsync(order.OrderID);
            card.Click += Pick;
            foreach (Control c in new Control[] { lblId, lblDate, lblBadge, lblPrice }) { c.Click += Pick; card.Controls.Add(c); }
            return card;
        }

        private async Task SelectOrderAsync(int orderId)
        {
            var res = await _orderApi.GetManagerOrderByIdAsync(orderId, ResolveToken());
            if (!res.Success || res.Data is null) return;

            var order = res.Data;
            _selectedOrder = order;
            RenderOrderList();

            var localTime = order.CreatedAt.Kind == DateTimeKind.Utc ? order.CreatedAt.ToLocalTime() : order.CreatedAt;
            var (stText, stBg, stFg) = GetStatusStyle(order.Status);
            lblOrderIdValue.Text = $"#{order.OrderID}";
            lblCustomerValue.Text = $"Khách #{order.UserID}";
            lblDateValue.Text = $"{localTime:dd/MM/yyyy HH:mm}";
            lblTotalValue.Text = Formatter.Currency(order.FinalAmount);
            lblStatusBadge.Text = stText;
            lblStatusBadge.BackColor = stBg;
            lblStatusBadge.ForeColor = stFg;
            ApplyRoundRegion(lblStatusBadge, 14);

            string typeStr = order.OrderType == OrderType.DineIn ? $"Dùng tại quán ({(order.TableID.HasValue ? $"Bàn #{order.TableID}" : "Chưa xếp bàn")})" : "Mang đi";
            string payStr = order.PaymentStatus == PaymentStatus.Paid ? "Đã thanh toán" : "Chưa thanh toán";
            lblOrderMeta.Text = $"Hình thức: {typeStr}   •   Thanh toán: {order.PaymentMethod} ({payStr})";

            flpOrderItems.SuspendLayout();
            flpOrderItems.Controls.Clear();
            int itemW = flpOrderItems.ClientSize.Width;
            foreach (var item in order.Items) flpOrderItems.Controls.Add(CreateDrinkRow(item, itemW));
            flpOrderItems.ResumeLayout(true);

            switch (order.Status)
            {
                case OrderStatus.Pending:
                    btnAdvanceStatus.Enabled = true; btnAdvanceStatus.Text = "✔   Xác nhận & Pha chế"; btnAdvanceStatus.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
                    btnCancelOrder.Enabled = true; btnCancelOrder.BackColor = Color.FromArgb(235, 87, 78);
                    break;
                case OrderStatus.Preparing:
                    btnAdvanceStatus.Enabled = true; btnAdvanceStatus.Text = "✔   Hoàn thành đơn"; btnAdvanceStatus.BackColor = Color.FromArgb(25, 118, 210);
                    btnCancelOrder.Enabled = true; btnCancelOrder.BackColor = Color.FromArgb(235, 87, 78);
                    break;
                default:
                    btnAdvanceStatus.Enabled = false; btnAdvanceStatus.Text = order.Status == OrderStatus.Completed ? "✔   Đơn đã hoàn thành" : "✕   Đơn đã hủy"; btnAdvanceStatus.BackColor = Color.FromArgb(195, 198, 205);
                    btnCancelOrder.Enabled = false; btnCancelOrder.BackColor = Color.FromArgb(215, 218, 224);
                    break;
            }
        }

        private Panel CreateDrinkRow(OrderDetailDto item, int width)
        {
            var row = new Panel { Size = new Size(width, 96), BackColor = Color.White, Margin = Padding.Empty };
            row.Paint += (_, e) => { using var pen = new Pen(Color.FromArgb(235, 237, 240)); e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1); };
            string toppings = item.Toppings.Count > 0 ? string.Join(", ", item.Toppings.Select(t => t.ToppingName)) : "Không có";
            string note = string.IsNullOrWhiteSpace(item.Note) ? "Không có" : item.Note;
            var lblName = new Label { AutoSize = true, Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, FontStyle.Bold), ForeColor = Color.FromArgb(28, 32, 36), Text = item.ProductName, Location = new Point(20, 12) };
            var lblDetail = new Label { AutoSize = true, Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.2F), ForeColor = Color.FromArgb(95, 100, 108), Text = $"Size: {item.Size}  |  Đường: {FormatSugar(item.SugarLevel)}  |  Đá: {FormatIce(item.IceLevel)}  •  Topping: {toppings}\nGhi chú: {note}", Location = new Point(20, 38) };
            decimal lineTotal = (item.UnitPrice + item.Toppings.Sum(t => t.Price)) * item.Quantity;
            var lblPrice = new Label { AutoSize = false, Size = new Size(110, 24), Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F, FontStyle.Bold), ForeColor = Color.FromArgb(28, 32, 36), Text = Formatter.Currency(lineTotal), TextAlign = ContentAlignment.MiddleRight, Location = new Point(width - 130, 14), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            var lblQty = new Label { AutoSize = false, Size = new Size(45, 24), Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F), ForeColor = Color.FromArgb(60, 65, 72), Text = $"x{item.Quantity}", TextAlign = ContentAlignment.MiddleRight, Location = new Point(width - 180, 14), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            row.Controls.AddRange(new Control[] { lblName, lblDetail, lblQty, lblPrice });
            return row;
        }

        private async Task AdvanceOrderStatusAsync()
        {
            if (_selectedOrder is null) return;
            var nextStatus = _selectedOrder.Status == OrderStatus.Pending ? OrderStatus.Preparing : OrderStatus.Completed;
            btnAdvanceStatus.Enabled = false;
            try
            {
                var res = await _orderApi.UpdateManagerOrderStatusAsync(_selectedOrder.OrderID, nextStatus, accessToken: ResolveToken());
                if (!res.Success) MessageBox.Show(res.Message, "Lỗi cập nhật đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await LoadOrdersAsync();
            }
            finally { btnAdvanceStatus.Enabled = true; }
        }

        private async Task CancelOrderWithReasonAsync()
        {
            if (_selectedOrder is null) return;
            string? reason = PromptCancelReason(_selectedOrder.OrderID);
            if (reason is null) return;

            btnCancelOrder.Enabled = false;
            try
            {
                var res = await _orderApi.UpdateManagerOrderStatusAsync(_selectedOrder.OrderID, OrderStatus.Cancelled, reason, ResolveToken());
                if (!res.Success) MessageBox.Show(res.Message, "Lỗi hủy đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await LoadOrdersAsync();
            }
            finally { btnCancelOrder.Enabled = true; }
        }

        private static string FormatSugar(SugarLevel level) => level switch { SugarLevel.Percent0 => "0%", SugarLevel.Percent30 => "30%", SugarLevel.Percent50 => "50%", SugarLevel.Percent70 => "70%", SugarLevel.Percent100 => "100%", _ => level.ToString() };
        private static string FormatIce(IceLevel level) => level switch { IceLevel.NoIce => "Không đá", IceLevel.Less => "Ít đá", IceLevel.Normal => "Bình thường", IceLevel.Extra => "Nhiều đá", _ => level.ToString() };
        private static (string Text, Color Bg, Color Fg) GetStatusStyle(OrderStatus status) => status switch
        {
            OrderStatus.Pending => ("Chờ xác nhận", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14)),
            OrderStatus.Preparing => ("Đang pha chế", Color.FromArgb(224, 240, 212), Color.FromArgb(46, 102, 34)),
            OrderStatus.Completed => ("Đã giao", Color.FromArgb(220, 242, 212), Color.FromArgb(34, 104, 34)),
            OrderStatus.Cancelled => ("Đã hủy", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)),
            _ => (status.ToString(), Color.FromArgb(235, 235, 235), Color.FromArgb(60, 60, 60))
        };

        private static string? PromptCancelReason(int orderId)
        {
            using var dlg = new Form
            {
                Text = $"Hủy đơn hàng #{orderId}",
                ClientSize = new Size(400, 175),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var lbl = new Label
            {
                Text = "Nhập lý do hủy đơn (bắt buộc):",
                Location = new Point(18, 16),
                AutoSize = true,
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F)
            };

            var txt = new TextBox
            {
                Location = new Point(18, 44),
                Size = new Size(364, 56),
                Multiline = true,
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.8F),
                Text = "Hết nguyên liệu / Khách yêu cầu hủy"
            };

            var btnOk = new Button
            {
                Text = "Xác nhận hủy",
                DialogResult = DialogResult.OK,
                Location = new Point(252, 118),
                Size = new Size(130, 36),
                BackColor = Color.FromArgb(235, 87, 78),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F, FontStyle.Bold)
            };
            btnOk.FlatAppearance.BorderSize = 0;

            var btnClose = new Button
            {
                Text = "Đóng",
                DialogResult = DialogResult.Cancel,
                Location = new Point(152, 118),
                Size = new Size(90, 36),
                FlatStyle = FlatStyle.Flat
            };

            dlg.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnClose });
            dlg.AcceptButton = btnOk;
            dlg.CancelButton = btnClose;

            return dlg.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(txt.Text)
                ? txt.Text.Trim()
                : null;
        }

        private static (string Text, Color Bg, Color Fg) GetStatusStyle(string status) =>
            status.Trim().ToLowerInvariant() switch
            {
                "pending" => ("Chờ xác nhận", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14)),
                "preparing" => ("Đang pha chế", Color.FromArgb(224, 240, 212), Color.FromArgb(46, 102, 34)),
                "completed" => ("Đã giao", Color.FromArgb(220, 242, 212), Color.FromArgb(34, 104, 34)),
                "cancelled" => ("Đã hủy", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)),
                _ => (status, Color.FromArgb(235, 235, 235), Color.FromArgb(60, 60, 60))
            };

        private static void ApplyCardBorder(Panel panel, int radius)
        {
            panel.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                using var path = CreateRoundRect(rect, radius);
                using var pen = new Pen(Color.FromArgb(226, 229, 235), 1.2f);
                g.DrawPath(pen, path);
            };
        }

        private static void ApplyRoundRegion(Control control, int radius)
        {
            void Update()
            {
                if (control.Width <= 0 || control.Height <= 0) return;
                using var path = CreateRoundRect(new Rectangle(0, 0, control.Width, control.Height), radius);
                control.Region = new Region(path);
            }
            Update();
            control.Resize += (_, _) => Update();
        }

        private static GraphicsPath CreateRoundRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private string? ResolveToken()
        {
            if (!string.IsNullOrWhiteSpace(_accessToken)) return _accessToken;
            var current = SessionManager.Current;
            return current.GetType().GetProperty("Token")?.GetValue(current) as string
                ?? current.GetType().GetProperty("AccessToken")?.GetValue(current) as string;
        }

    }
}
