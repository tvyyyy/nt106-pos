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
using BobaShop.ClientNetworkLogic.Theme;
using BobaShop.Domain.Enums;

namespace BobaShop.CustomerApp.Forms;

public partial class CheckoutForm : Form
{
    private readonly OrderApiService _orderApi = new();
    private readonly IReadOnlyList<CartItem> _items;
    private readonly string? _voucherCode;
    private readonly decimal _discountAmount;
    private readonly string _initialNote;

    private readonly RadioButton _rbTakeaway;
    private readonly RadioButton _rbDineIn;
    private readonly ComboBox _cboTable;
    private readonly Label _lblTableCaption;
    private readonly ComboBox _cboPayment;
    private readonly TextBox _txtNote;
    private readonly Button _btnConfirm;
    private readonly Button _btnCancel;

    public OrderDto? CreatedOrder { get; private set; }

    public CheckoutForm(
        IReadOnlyList<CartItem> items,
        string? voucherCode,
        decimal discountAmount,
        string initialNote)
    {
        _items = items;
        _voucherCode = voucherCode;
        _discountAmount = discountAmount;
        _initialNote = initialNote;

        Text = "Xác nhận thanh toán - Drink Management POS";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = AppColors.Background;
        ClientSize = new Size(480, 616);
        OrderDialogLayout.Configure(this);

        FormClosed += (_, _) => _orderApi.Dispose();
        Load += async (_, _) => await LoadTablesAsync();

        var lblTitle = new Label
        {
            Text = "XÁC NHẬN ĐƠN HÀNG",
            Font = CustomerFonts.Heading,
            ForeColor = AppColors.Primary,
            Location = new Point(24, 20),
            AutoSize = true
        };

        var lblOrderType = new Label
        {
            Text = "Hình thức nhận món:",
            Font = CustomerFonts.BodyBold,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(24, 64),
            AutoSize = true
        };

        _rbTakeaway = new RadioButton
        {
            Text = "Mang về (Takeaway)",
            Font = CustomerFonts.Body,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(28, 92),
            AutoSize = true
        };

        _rbDineIn = new RadioButton
        {
            Text = "Dùng tại quán (Dine-in)",
            Font = CustomerFonts.Body,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(28, 128),
            AutoSize = true
        };

        _lblTableCaption = new Label
        {
            Text = "Chọn bàn phục vụ:",
            Font = CustomerFonts.BodyBold,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(24, 164),
            AutoSize = true,
            Enabled = false
        };

        _cboTable = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = CustomerFonts.Body,
            Location = new Point(24, 190),
            Size = new Size(432, 32),
            Enabled = false
        };
        for (int i = 1; i <= 15; i++)
        {
            _cboTable.Items.Add(new TableOption(i, $"Bàn số {i:D2}"));
        }
        _cboTable.SelectedIndex = 0;

        _rbDineIn.CheckedChanged += (_, _) =>
        {
            bool isDineIn = _rbDineIn.Checked;
            _lblTableCaption.Enabled = isDineIn;
            _cboTable.Enabled = isDineIn;
        };

        var lblPayment = new Label
        {
            Text = "Phương thức thanh toán:",
            Font = CustomerFonts.BodyBold,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(24, 234),
            AutoSize = true
        };

        _cboPayment = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = CustomerFonts.Body,
            Location = new Point(24, 260),
            Size = new Size(432, 32)
        };
        _cboPayment.Items.Add(new PaymentOption(PaymentMethod.Cash, "Tiền mặt (Cash - Thanh toán khi nhận món)"));
        _cboPayment.Items.Add(new PaymentOption(PaymentMethod.PayOS, "Chuyển khoản QR (PayOS)"));
        _cboPayment.SelectedIndex = 0;

        var lblNote = new Label
        {
            Text = "Ghi chú thêm cho món:",
            Font = CustomerFonts.BodyBold,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(24, 304),
            AutoSize = true
        };

        _txtNote = new TextBox
        {
            Font = CustomerFonts.Body,
            Location = new Point(24, 330),
            Size = new Size(432, 56),
            Multiline = true,
            Text = _initialNote
        };

        decimal subtotal = _items.Sum(i => i.TotalPrice);
        decimal finalTotal = Math.Max(0m, subtotal - _discountAmount);

        var summaryPanel = new Panel
        {
            BackColor = AppColors.Surface,
            Location = new Point(24, 402),
            Size = new Size(432, 118),
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblCount = new Label
        {
            Text = $"Số lượng món: {_items.Sum(i => i.Quantity)} ly ({_items.Count} loại)",
            Font = CustomerFonts.Body,
            ForeColor = AppColors.TextSecondary,
            Location = new Point(14, 12),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = $"Tạm tính: {Formatter.Currency(subtotal)}",
            Font = CustomerFonts.Body,
            ForeColor = AppColors.TextPrimary,
            Location = new Point(14, 38),
            AutoSize = true
        };

        var lblDisc = new Label
        {
            Text = _discountAmount > 0m
                ? $"Giảm giá ({_voucherCode}): -{Formatter.Currency(_discountAmount)}"
                : "Giảm giá: 0đ",
            Font = CustomerFonts.Body,
            ForeColor = AppColors.TextSecondary,
            Location = new Point(14, 62),
            AutoSize = true
        };

        var lblTotal = new Label
        {
            Text = $"Thành tiền: {Formatter.Currency(finalTotal)}",
            Font = CustomerFonts.Heading,
            ForeColor = AppColors.Primary,
            Location = new Point(14, 86),
            AutoSize = true
        };

        summaryPanel.Controls.AddRange([lblCount, lblSub, lblDisc, lblTotal]);

        _btnCancel = new Button
        {
            Text = "Quay lại",
            Font = CustomerFonts.BodyBold,
            Size = new Size(130, 42),
            Location = new Point(182, 540),
            FlatStyle = FlatStyle.Flat,
            BackColor = AppColors.Surface,
            ForeColor = AppColors.TextPrimary,
            Cursor = Cursors.Hand
        };
        _btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        _btnConfirm = new Button
        {
            Text = "Xác nhận đặt đơn",
            Font = CustomerFonts.BodyBold,
            Size = new Size(134, 42),
            Location = new Point(322, 540),
            FlatStyle = FlatStyle.Flat,
            BackColor = AppColors.Primary,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        _btnConfirm.FlatAppearance.BorderSize = 0;
        _btnConfirm.Click += async (_, _) => await SubmitOrderAsync();

        Controls.AddRange([
            lblTitle, lblOrderType, _rbTakeaway, _rbDineIn,
            _lblTableCaption, _cboTable, lblPayment, _cboPayment,
            lblNote, _txtNote, summaryPanel, _btnCancel, _btnConfirm
        ]);
        _rbTakeaway.Checked = true;
    }

    private async Task LoadTablesAsync()
    {
        var result = await _orderApi.GetTablesAsync();
        if (result.Success && result.Data is { Count: > 0 })
        {
            _cboTable.Items.Clear();
            foreach (var t in result.Data)
            {
                _cboTable.Items.Add(new TableOption(t.TableID, $"Bàn {t.TableNumber} ({t.Capacity} chỗ)"));
            }
            _cboTable.SelectedIndex = 0;
        }
    }

    private async Task SubmitOrderAsync()
    {
        if (!SessionManager.Current.IsAuthenticated)
        {
            MessageBox.Show("Bạn cần đăng nhập trước khi đặt đơn hàng.", "Yêu cầu đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _btnConfirm.Enabled = false;
        _btnCancel.Enabled = false;
        _btnConfirm.Text = "Đang xử lý...";

        try
        {
            bool isDineIn = _rbDineIn.Checked;
            int? tableId = isDineIn && _cboTable.SelectedItem is TableOption opt ? opt.Id : null;
            var paymentMethod = _cboPayment.SelectedItem is PaymentOption payOpt
                ? payOpt.Method
                : PaymentMethod.Cash;
            string orderNote = _txtNote.Text.Trim();

            var request = new CreateOrderRequest
            {
                OrderType = isDineIn ? OrderType.DineIn : OrderType.Takeaway,
                PaymentMethod = paymentMethod,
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
            MessageBox.Show(
                $"Đặt đơn #{result.Data.OrderID} thành công! Quán đã nhận được đơn hàng của bạn.",
                "Hoàn tất thanh toán",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        finally
        {
            _btnConfirm.Text = "Xác nhận đặt đơn";
            _btnConfirm.Enabled = true;
            _btnCancel.Enabled = true;
        }
    }

    private sealed record TableOption(int Id, string Name)
    {
        public override string ToString() => Name;
    }

    private sealed record PaymentOption(PaymentMethod Method, string DisplayName)
    {
        public override string ToString() => DisplayName;
    }
}
