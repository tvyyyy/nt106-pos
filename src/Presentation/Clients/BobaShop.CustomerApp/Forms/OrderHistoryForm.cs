using BobaShop.CustomerApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobaShop.Application.DTOs.Orders;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.ClientNetworkLogic.Services;
using BobaShop.Domain.Enums;

namespace BobaShop.CustomerApp.Forms
{
    public partial class OrderHistoryForm : Form
    {
        private readonly string _accessToken;
        private readonly OrderApiService _orderApi = new();
        private OrderSignalRClient? _signalRClient;
        private List<OrderSummaryDto> _allOrders = new();
        private OrderDto? _selectedOrder;

        public OrderHistoryForm(string? accessToken = null)
        {
            _accessToken = accessToken ?? string.Empty;
            InitializeComponent();
            Icon = BrandAssets.AppIcon;
            ForeColor = ShopPalette.TextPrimary;
            SetupCardStyling();
            SetupEvents();
        }

        private void SetupCardStyling()
        {
            pnlHeader.Paint += (_, e) => { using var pen = new Pen(ShopPalette.Divider); e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1); };
            ApplyCardBorder(pnlLeftCard, 12);
            ApplyCardBorder(pnlSummaryCard, 12);
            ApplyCardBorder(pnlItemsCard, 12);
            flpOrders.Padding = new Padding(0, 2, 0, 14);
            ApplyRoundRegion(lblStatusBadge, 14);
            ApplyRoundRegion(btnRefresh, 10);
            ApplyRoundRegion(btnCancelOrder, 10);
            lblItemsHeader.Paint += (_, e) => { using var pen = new Pen(ShopPalette.Divider); e.Graphics.DrawLine(pen, 0, lblItemsHeader.Height - 1, lblItemsHeader.Width, lblItemsHeader.Height - 1); };
            pnlSearchWrap.Paint += (_, e) => { using var pen = new Pen(ShopPalette.Divider); e.Graphics.DrawLine(pen, 0, pnlSearchWrap.Height - 1, pnlSearchWrap.Width, pnlSearchWrap.Height - 1); };
        }

        private void SetupEvents()
        {
            btnBack.Click += (_, _) => Close();
            btnRefresh.Click += async (_, _) => await LoadOrdersAsync();
            btnCancelOrder.Click += async (_, _) => await CancelSelectedOrderAsync();
            txtSearchOrder.TextChanged += (_, _) => RenderOrderList();
            flpOrders.Resize += (_, _) => { int w = Math.Max(220, flpOrders.ClientSize.Width - 20); foreach (Control c in flpOrders.Controls) c.Width = w; };
            flpOrderItems.Resize += (_, _) => { foreach (Control c in flpOrderItems.Controls) c.Width = flpOrderItems.ClientSize.Width; };
            Shown += async (_, _) =>
            {
                var spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = ShopPalette.Background };
                pnlRightColumn.Controls.Add(spacer);
                pnlRightColumn.Controls.SetChildIndex(spacer, 1);
                ApplyRoundRegion(lblStatusBadge, 14);
                ApplyRoundRegion(btnRefresh, 10);
                ApplyRoundRegion(btnCancelOrder, 10);
                await LoadOrdersAsync();
                await InitSignalRAsync();
            };
            FormClosing += async (_, _) => { if (_signalRClient is not null) { await _signalRClient.DisposeAsync(); _signalRClient = null; } _orderApi.Dispose(); };
        }

        private async Task InitSignalRAsync()
        {
            try
            {
                _signalRClient = new OrderSignalRClient(accessToken: ResolveToken());
                _signalRClient.OrderStatusChanged += change => { if (!IsDisposed) { if (InvokeRequired) Invoke(new Action(() => HandleStatusChanged(change))); else HandleStatusChanged(change); } };
                await _signalRClient.StartAsync();
            }
            catch { }
        }

        private void HandleStatusChanged(OrderStatusChangedDto change)
        {
            int idx = _allOrders.FindIndex(o => o.OrderID == change.OrderID);
            if (idx >= 0) { _allOrders[idx] = _allOrders[idx] with { Status = change.NewStatus }; RenderOrderList(); }
            if (_selectedOrder?.OrderID == change.OrderID) _ = SelectOrderAsync(change.OrderID);
            else if (idx < 0) _ = LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            btnRefresh.Enabled = false;
            try
            {
                var result = await _orderApi.GetMyOrdersAsync(accessToken: ResolveToken());
                if (result.Success && result.Data is not null)
                {
                    _allOrders = result.Data.ToList();
                    RenderOrderList();
                    if (_allOrders.Count > 0)
                    {
                        var targetId = _selectedOrder is not null && _allOrders.Any(o => o.OrderID == _selectedOrder.OrderID)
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
            lblOrderDateValue.Text = "--";
            lblTotalValue.Text = "0 ₫";
            lblStatusBadge.Text = "Chưa có đơn";
            lblStatusBadge.BackColor = ShopPalette.Divider;
            lblStatusBadge.ForeColor = Color.FromArgb(202, 191, 180);
            flpOrderItems.Controls.Clear();
            btnCancelOrder.Enabled = false;
            btnCancelOrder.BackColor = ShopPalette.Divider;
        }

        private void RenderOrderList()
        {
            flpOrders.SuspendLayout();
            flpOrders.Controls.Clear();
            string kw = txtSearchOrder.Text.Trim().TrimStart('#');
            var filtered = string.IsNullOrEmpty(kw)
                ? _allOrders
                : _allOrders.Where(o => o.OrderID.ToString().Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

            if (filtered.Count == 0)
            {
                flpOrders.Controls.Add(new Label
                {
                    AutoSize = false,
                    Size = new Size(Math.Max(220, flpOrders.ClientSize.Width - 20), 90),
                    Font = CustomerFonts.Create(9.8F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(202, 191, 180),
                    Text = "Tài khoản này chưa có đơn hàng nào.",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(10, 20, 10, 0)
                });
                flpOrders.ResumeLayout(true);
                return;
            }

            int width = flpOrders.ClientSize.Width;
            foreach (var order in filtered) flpOrders.Controls.Add(CreateOrderListRow(order, width));
            flpOrders.ResumeLayout(true);
        }

        private Panel CreateOrderListRow(OrderSummaryDto order, int width)
        {
            bool isSelected = _selectedOrder?.OrderID == order.OrderID;
            var row = new Panel { Size = new Size(Math.Max(220, width - 20), 76), BackColor = isSelected ? ShopPalette.PrimaryDark : ShopPalette.Surface, Margin = new Padding(10, 14, 10, 0), Cursor = Cursors.Hand };
            ApplyRoundRegion(row, 8);
            row.Paint += (_, e) => { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using var path = CreateRoundRect(new Rectangle(0, 0, row.Width - 1, row.Height - 1), 8); using var pen = new Pen(isSelected ? ShopPalette.Highlight : ShopPalette.Divider, 1.2f); e.Graphics.DrawPath(pen, path); };

            var localTime = order.CreatedAt.Kind == DateTimeKind.Utc ? order.CreatedAt.ToLocalTime() : order.CreatedAt;
            var lblId = new Label { AutoSize = true, Font = CustomerFonts.Create(10.5F, FontStyle.Bold), ForeColor = ShopPalette.TextPrimary, Text = $"#{order.OrderID}", Location = new Point(14, 14) };
            var lblDate = new Label { AutoSize = true, Font = CustomerFonts.Create(9F), ForeColor = Color.FromArgb(202, 191, 180), Text = $"{localTime:dd/MM/yyyy HH:mm}", Location = new Point(14, 44) };
            var (stText, stBg, stFg) = GetStatusStyle(order.Status);
            var lblBadge = new Label { AutoSize = false, Size = new Size(134, 24), BackColor = stBg, ForeColor = stFg, Font = CustomerFonts.Create(8.5F, FontStyle.Bold), Text = stText, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(row.Width - 146, 12), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            ApplyRoundRegion(lblBadge, 12);
            var lblPrice = new Label { AutoSize = false, Size = new Size(134, 22), Font = CustomerFonts.Create(10F, FontStyle.Bold), ForeColor = ShopPalette.TextPrimary, Text = Formatter.Currency(order.FinalAmount), TextAlign = ContentAlignment.MiddleRight, Location = new Point(row.Width - 146, 43), Anchor = AnchorStyles.Top | AnchorStyles.Right };

            void Pick(object? _, EventArgs __) => _ = SelectOrderAsync(order.OrderID);
            row.Click += Pick;
            foreach (Control c in new Control[] { lblId, lblDate, lblBadge, lblPrice }) { c.Click += Pick; row.Controls.Add(c); }
            return row;
        }

        private async Task SelectOrderAsync(int orderId)
        {
            var res = await _orderApi.GetMyOrderByIdAsync(orderId, ResolveToken());
            if (!res.Success || res.Data is null) return;

            var order = res.Data;
            _selectedOrder = order;
            RenderOrderList();

            var localTime = order.CreatedAt.Kind == DateTimeKind.Utc ? order.CreatedAt.ToLocalTime() : order.CreatedAt;
            var (stText, stBg, stFg) = GetStatusStyle(order.Status);
            lblOrderIdValue.Text = $"#{order.OrderID}";
            lblOrderDateValue.Text = $"{localTime:dd/MM/yyyy HH:mm}";
            lblTotalValue.Text = Formatter.Currency(order.FinalAmount);
            lblStatusBadge.Text = stText;
            lblStatusBadge.BackColor = stBg;
            lblStatusBadge.ForeColor = stFg;
            ApplyRoundRegion(lblStatusBadge, 14);

            flpOrderItems.SuspendLayout();
            flpOrderItems.Controls.Clear();
            int itemWidth = flpOrderItems.ClientSize.Width;
            foreach (var item in order.Items) flpOrderItems.Controls.Add(CreateDrinkDetailRow(item, itemWidth));
            flpOrderItems.ResumeLayout(true);

            bool canCancel = order.Status == OrderStatus.Pending;
            btnCancelOrder.Enabled = canCancel;
            btnCancelOrder.BackColor = canCancel ? ShopPalette.Primary : ShopPalette.Divider;
        }

        private Panel CreateDrinkDetailRow(OrderDetailDto item, int width)
        {
            var panel = new Panel { Size = new Size(width, 122), BackColor = ShopPalette.Surface, Margin = Padding.Empty };
            panel.Paint += (_, e) => { using var pen = new Pen(ShopPalette.Divider); e.Graphics.DrawLine(pen, 0, panel.Height - 1, panel.Width, panel.Height - 1); };
            var pic = new PictureBox { Size = new Size(84, 90), Location = new Point(22, 16), SizeMode = PictureBoxSizeMode.Zoom, BackColor = ShopPalette.Background };
            ApplyRoundRegion(pic, 10);
            var img = ProductImages.Find(item.ProductName);
            if (img is not null) pic.Image = img; else pic.Paint += (_, e) => DrawCupPlaceholder(e.Graphics, pic.ClientRectangle);

            string toppingsText = item.Toppings.Count > 0 ? string.Join(", ", item.Toppings.Select(t => t.ToppingName)) : "Không có";
            string noteText = string.IsNullOrWhiteSpace(item.Note) ? "Không có" : item.Note;
            var lblName = new Label { AutoSize = true, Font = CustomerFonts.Create(11F, FontStyle.Bold), ForeColor = ShopPalette.TextPrimary, Text = item.ProductName, Location = new Point(124, 15) };
            var lblOptions = new Label { AutoSize = true, Font = CustomerFonts.Create(9.5F), ForeColor = Color.FromArgb(202, 191, 180), Text = $"Size: {item.Size}  |  Đường: {FormatSugar(item.SugarLevel)}  |  Đá: {FormatIce(item.IceLevel)}\nTopping: {toppingsText}\nGhi chú: {noteText}", Location = new Point(124, 42) };
            decimal lineTotal = (item.UnitPrice + item.Toppings.Sum(t => t.Price)) * item.Quantity;
            var lblPrice = new Label { AutoSize = false, Size = new Size(110, 26), Font = CustomerFonts.Create(11F, FontStyle.Bold), ForeColor = ShopPalette.TextPrimary, Text = Formatter.Currency(lineTotal), TextAlign = ContentAlignment.MiddleRight, Location = new Point(width - 130, 15), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            var lblQty = new Label { AutoSize = false, Size = new Size(45, 26), Font = CustomerFonts.Create(10.5F), ForeColor = ShopPalette.TextPrimary, Text = $"x{item.Quantity}", TextAlign = ContentAlignment.MiddleRight, Location = new Point(width - 180, 15), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            panel.Controls.AddRange(new Control[] { pic, lblName, lblOptions, lblQty, lblPrice });
            return panel;
        }

        private async Task CancelSelectedOrderAsync()
        {
            if (_selectedOrder is null) return;
            if (MessageBox.Show($"Bạn chắc chắn muốn hủy đơn hàng #{_selectedOrder.OrderID} chứ?", "Xác nhận hủy đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            btnCancelOrder.Enabled = false;
            try
            {
                var result = await _orderApi.CancelMyOrderAsync(_selectedOrder.OrderID, "Khách hàng yêu cầu hủy đơn", ResolveToken());
                if (!result.Success) MessageBox.Show(result.Message, "Không thể hủy đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await LoadOrdersAsync();
            }
            finally { btnCancelOrder.Enabled = _selectedOrder?.Status == OrderStatus.Pending; }
        }

        private static string FormatSugar(SugarLevel level) => level switch { SugarLevel.Percent0 => "0%", SugarLevel.Percent30 => "30%", SugarLevel.Percent50 => "50%", SugarLevel.Percent70 => "70%", SugarLevel.Percent100 => "100%", _ => level.ToString() };
        private static string FormatIce(IceLevel level) => level switch { IceLevel.NoIce => "Không đá", IceLevel.Less => "Ít đá", IceLevel.Normal => "Bình thường", IceLevel.Extra => "Nhiều đá", _ => level.ToString() };
        private static (string Text, Color Bg, Color Fg) GetStatusStyle(OrderStatus status) => status switch
        {
            OrderStatus.Pending => ("Chờ xác nhận", ShopPalette.PrimaryDark, ShopPalette.TextPrimary),
            OrderStatus.Preparing => ("Đang pha chế", ShopPalette.PrimaryDark, ShopPalette.TextPrimary),
            OrderStatus.Completed => ("Đã giao", ShopPalette.PrimaryDark, ShopPalette.TextPrimary),
            OrderStatus.Cancelled => ("Đã hủy", ShopPalette.PrimaryDark, ShopPalette.TextPrimary),
            _ => (status.ToString(), ShopPalette.Divider, ShopPalette.TextPrimary)
        };

        private static void DrawCupPlaceholder(Graphics g, Rectangle rect)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var tea = new SolidBrush(Color.FromArgb(206, 168, 122));
            using var lid = new SolidBrush(Color.FromArgb(248, 245, 238));
            using var straw = new SolidBrush(Color.FromArgb(55, 55, 55));
            using var pearl = new SolidBrush(Color.FromArgb(40, 28, 22));

            g.FillRectangle(straw, rect.Width / 2 - 3, 6, 6, 22);
            g.FillPolygon(tea, new[]
            {
                new Point(22, 24),
                new Point(rect.Width - 22, 24),
                new Point(rect.Width - 27, rect.Height - 10),
                new Point(27, rect.Height - 10)
            });
            g.FillRectangle(lid, 19, 20, rect.Width - 38, 6);

            for (int x = 30; x <= rect.Width - 36; x += 8)
            {
                g.FillEllipse(pearl, x, rect.Height - 19, 6, 6);
                g.FillEllipse(pearl, x + 3, rect.Height - 26, 6, 6);
            }
        }

        private static void ApplyCardBorder(Panel panel, int radius)
        {
            panel.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                using var path = CreateRoundRect(rect, radius);
                using var pen = new Pen(ShopPalette.Divider, 1.2f);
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

        private string? ResolveToken() => !string.IsNullOrWhiteSpace(_accessToken) ? _accessToken : SessionManager.Current.AccessToken;
    }
}
