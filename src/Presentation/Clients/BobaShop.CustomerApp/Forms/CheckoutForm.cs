using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobaShop.Application.DTOs.Orders;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.ClientNetworkLogic.Services;
using BobaShop.CustomerApp.Controls;
using static BobaShop.CustomerApp.Controls.PosUi;
using BobaShop.Domain.Enums;

namespace BobaShop.CustomerApp.Forms;

public partial class CheckoutForm : Form
{
    private readonly OrderApiService _orderApi;
    private readonly IReadOnlyList<CartItem> _items;
    private readonly string? _voucherCode;
    private readonly decimal _discountAmount;
    private readonly string _initialNote;

    private readonly RadioButton _rbTakeaway;
    private readonly RadioButton _rbDineIn;
    private readonly ComboBox _cboTable;
    private readonly Label _lblTableCaption;
    private bool _submitting;
    private readonly TextBox _txtNote;
    private readonly Button _btnConfirm;
    private readonly Button _btnCancel;

    public OrderDto? CreatedOrder { get; private set; }

    public CheckoutForm(
        IReadOnlyList<CartItem> items,
        string? voucherCode,
        decimal discountAmount,
        string initialNote, string apiBaseUrl = "http://localhost:5227/")
    {
        _orderApi = new OrderApiService(apiBaseUrl);
        _items = items;
        _voucherCode = voucherCode;
        _discountAmount = discountAmount;
        _initialNote = initialNote;

        Text = "Xác nhận đơn hàng • Drink Management POS";
        Icon = BrandAssets.AppIcon;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        AutoScaleMode = AutoScaleMode.None;
        MaximizeBox = MinimizeBox = false;
        BackColor = ShopPalette.Background;
        ForeColor = ShopPalette.TextPrimary;
        Font = CustomerFonts.Body;
        ClientSize = new Size(UiScale.Px(664), UiScale.Px(504));
        OrderDialogLayout.Configure(this);
        FormClosed += (_, _) => _orderApi.Dispose();
        FormClosing += (_, e) => { if (_submitting && DialogResult != DialogResult.OK) e.Cancel = true; };
        Load += async (_, _) => await LoadTablesAsync();

        this.Place(Caption("Xác nhận đơn hàng", CustomerFonts.Title, ShopPalette.TextPrimary), 24, 16, 616, 48);
        this.Place(Caption("Hình thức nhận món", Medium, ShopPalette.TextPrimary), 24, 80, 280, 32);
        _rbTakeaway = new RadioButton { Text = "Mang về", Checked = true, Appearance = Appearance.Button };
        _rbDineIn = new RadioButton { Text = "Tại quán", Enabled = false, Appearance = Appearance.Button };
        foreach (var radio in new[] { _rbTakeaway, _rbDineIn })
        {
            radio.FlatStyle = FlatStyle.Flat;
            radio.TextAlign = ContentAlignment.MiddleCenter;
            radio.Font = CustomerFonts.Button;
            radio.BackColor = ShopPalette.Surface;
            radio.FlatAppearance.BorderColor = ShopPalette.Divider;
            radio.FlatAppearance.CheckedBackColor = ShopPalette.Primary;
            radio.FlatAppearance.MouseOverBackColor = ShopPalette.PrimaryDark;
        }
        this.Place(_rbTakeaway, 24, 120, 136, 40);
        this.Place(_rbDineIn, 168, 120, 136, 40);
        _lblTableCaption = Caption("Đang kiểm tra bàn…");
        this.Place(_lblTableCaption, 24, 168, 280, 28);
        _cboTable = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat,
            BackColor = ShopPalette.Surface, ForeColor = ShopPalette.TextPrimary, Visible = false
        };
        this.Place(_cboTable, 24, 200, 280, 32);
        _rbDineIn.CheckedChanged += (_, _) =>
        {
            _cboTable.Visible = _rbDineIn.Checked;
            _lblTableCaption.Text = _rbDineIn.Checked ? "Chọn bàn phục vụ" : "Nhận món tại quầy";
        };

        this.Place(Caption("Thanh toán", Medium, ShopPalette.TextPrimary), 24, 240, 280, 28);
        var cash = Caption("Tiền mặt ✓", Medium, ShopPalette.TextPrimary);
        cash.BackColor = ShopPalette.Primary;
        cash.TextAlign = ContentAlignment.MiddleCenter;
        var qr = ActionButton("QR VNPay · Demo");
        this.Place(cash, 24, 268, 112, 40);
        this.Place(qr, 144, 268, 160, 40);
        qr.Click += async (_, _) =>
        {
            if (_submitting || !PaymentDialog.Simulate(this, Math.Max(0m, _items.Sum(i => i.TotalPrice) - _discountAmount))) return;
            await SubmitOrderAsync(true);
        };

        this.Place(Caption("Ghi chú thêm cho món", Medium, ShopPalette.TextPrimary), 24, 312, 280, 28);
        _txtNote = new TextBox
        {
            Font = CustomerFonts.Body, Multiline = true, Text = _initialNote,
            BackColor = ShopPalette.Surface, ForeColor = ShopPalette.TextPrimary,
            BorderStyle = BorderStyle.FixedSingle, ScrollBars = ScrollBars.Vertical
        };
        this.Place(_txtNote, 24, 344, 280, 64);

        var summary = new Panel { BackColor = ShopPalette.Surface };
        this.Place(summary, 328, 80, 312, 328);
        summary.Place(Caption($"Đơn của bạn  ·  {_items.Sum(i => i.Quantity)} món", CustomerFonts.Heading,
            ShopPalette.TextPrimary), 16, 8, 280, 40);
        var lines = new Panel { AutoScroll = true };
        summary.Place(lines, 16, 56, 288, 136);
        int y = 0;
        foreach (var item in _items)
        {
            lines.Place(Caption($"{item.Quantity} × {item.ProductName}", CustomerFonts.ProductName,
                ShopPalette.TextPrimary), 0, y, 168, 44);
            var amount = Caption(Formatter.Currency(item.TotalPrice), CustomerFonts.Price, ShopPalette.Highlight);
            amount.TextAlign = ContentAlignment.MiddleRight;
            lines.Place(amount, 168, y, 96, 44);
            lines.Place(Caption($"{item.Size}  ·  Đá {item.IceLevel}  ·  Đường {item.SugarLevel}"), 0, y + 44, 264, 20);
            y += 68;
        }
        void SummaryRow(string label, decimal value, int top, bool total = false)
        {
            var font = total ? CustomerFonts.Total : CustomerFonts.Body;
            summary.Place(Caption(label, font, ShopPalette.TextPrimary), 16, top, 144, 36);
            var money = Caption(Formatter.Currency(value), font, total ? ShopPalette.Highlight : ShopPalette.TextPrimary);
            money.TextAlign = ContentAlignment.MiddleRight;
            summary.Place(money, 160, top, 136, 36);
        }
        decimal subtotal = _items.Sum(i => i.TotalPrice);
        SummaryRow("Tạm tính", subtotal, 200);
        SummaryRow("Giảm giá", -_discountAmount, 236);
        SummaryRow("Tổng tiền", Math.Max(0M, subtotal - _discountAmount), 280, true);

        _btnCancel = ActionButton("Quay lại");
        _btnCancel.DialogResult = DialogResult.Cancel;
        CancelButton = _btnCancel;
        _btnConfirm = ActionButton("Xác nhận đặt đơn", true);
        _btnConfirm.Click += async (_, _) => await SubmitOrderAsync();
        this.Place(_btnCancel, 24, 432, 136, 48);
        this.Place(_btnConfirm, 328, 432, 312, 48);
    }

    private async Task LoadTablesAsync()
    {
        var result = await _orderApi.GetTablesAsync();
        if (IsDisposed) return;
        if (result.Success && result.Data is { Count: > 0 })
        {
            foreach (var t in result.Data)
                _cboTable.Items.Add(new TableOption(t.TableID, $"Bàn {t.TableNumber} ({t.Capacity} chỗ)"));
            _cboTable.SelectedIndex = 0;
            _rbDineIn.Enabled = true;
            _lblTableCaption.Text = "Nhận món tại quầy";
        }
        else
        {
            _rbDineIn.Visible = false;
            _rbTakeaway.Width = _rbDineIn.Right - _rbTakeaway.Left;
            _lblTableCaption.Text = result.Success ? "Chưa có bàn phục vụ tại quán." : "Chưa tải được danh sách bàn.";
        }
    }

    private async Task SubmitOrderAsync(bool demo = false)
    {
        if (!SessionManager.Current.IsAuthenticated)
        {
            MessageBox.Show("Bạn cần đăng nhập trước khi đặt đơn hàng.", "Yêu cầu đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_submitting) return;
        if (_rbDineIn.Checked && _cboTable.SelectedItem is not TableOption)
        {
            MessageBox.Show(this, "Vui lòng chọn bàn phục vụ.");
            return;
        }
        _submitting = true;
        _btnConfirm.Enabled = false;
        _btnCancel.Enabled = false;
        _btnConfirm.Text = "Đang xử lý...";

        try
        {
            bool isDineIn = _rbDineIn.Checked;
            int? tableId = isDineIn && _cboTable.SelectedItem is TableOption opt ? opt.Id : null;

            string orderNote = _txtNote.Text.Trim();

            var request = new CreateOrderRequest
            {
                OrderType = isDineIn ? OrderType.DineIn : OrderType.Takeaway,
                PaymentMethod = demo ? PaymentMethod.VNPayDemo : PaymentMethod.Cash,
                VoucherCode = _voucherCode,
                ExpectedTotal = Math.Max(0M, _items.Sum(i => i.TotalPrice) - _discountAmount),
                TableID = tableId,
                Items = _items.Select((i, idx) =>
                {
                    var itemNote = i.Note.Trim();
                    if (idx == 0 && !string.IsNullOrWhiteSpace(orderNote))
                    {
                        itemNote = string.IsNullOrWhiteSpace(itemNote) ? orderNote : $"{itemNote} | {orderNote}";
                    }
                    return new CreateOrderItemRequest
                    {
                        ProductID = i.ProductID,
                        Quantity = i.Quantity,
                        Size = i.ToDrinkSize(),
                        SugarLevel = i.ToSugarLevel(),
                        IceLevel = i.ToIceLevel(),
                        Note = string.IsNullOrWhiteSpace(itemNote) ? null : itemNote,
                        ToppingIDs = i.Toppings?
                            .Where(t => t.ToppingID > 0)
                            .Select(t => t.ToppingID)
                            .Distinct()
                            .ToArray() ?? []
                    };
                }).ToArray()
            };

            var result = await _orderApi.CreateOrderAsync(request);
            if (!result.Success || result.Data is null)
            {
                MessageBox.Show(result.Message, "Lỗi đặt đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CreatedOrder = result.Data;
            PaymentDialog.Receipt(this, result.Data);
            DialogResult = DialogResult.OK;
            Close();
        }
        finally
        {
            _submitting = false;
            _btnConfirm.Text = "Xác nhận đặt đơn";
            _btnConfirm.Enabled = true;
            _btnCancel.Enabled = true;
        }
    }

    private sealed record TableOption(int Id, string Name)
    {
        public override string ToString() => Name;
    }
}

