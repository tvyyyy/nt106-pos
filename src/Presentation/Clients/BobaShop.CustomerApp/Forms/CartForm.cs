using System;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp.Forms
{
    public partial class CartForm : Form
    {
        private static readonly HttpClient SharedHttp = new()
        {
            BaseAddress = new Uri(BobaShop.ClientNetworkLogic.ApiSettings.BaseUrl)
        };

        private string? _appliedVoucherCode;
        private decimal _discountAmount;
        private bool _isSyncingSelectAll;

        public CartForm()
        {
            InitializeComponent();
            OrderDialogLayout.Configure(this);
            Load += (_, _) => RenderCartItems();
            Shown += (_, _) => RenderCartItems();
            chkSelectAll.CheckedChanged += ChkSelectAll_CheckedChanged;
            btnApplyVoucher.Click += async (_, _) => await ApplyVoucherAsync();
            btnClearCart.Click += BtnClearCart_Click;
            btnUpdateCart.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            btnCheckout.Click += (_, _) => OpenCheckout();
        }

        private void RenderCartItems()
        {
            flpCartItems.SuspendLayout();
            flpCartItems.Controls.Clear();
            int rowWidth = Math.Max(960, flpCartItems.ClientSize.Width - 28);
            var items = CartService.Current.Items;

            if (items.Count == 0)
            {
                flpCartItems.Controls.Add(new Label
                {
                    Text = "Giỏ hàng của bạn đang trống. Hãy chọn thêm trà sữa nhé!",
                    Font = CustomerFonts.Create(11F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(110, 125, 105),
                    Size = new Size(rowWidth, 180),
                    TextAlign = ContentAlignment.MiddleCenter
                });
            }
            else
            {
                foreach (var item in items.ToList())
                {
                    var row = new CartItemRow(item, item.ProductImage)
                    {
                        Width = rowWidth,
                        Height = 126,
                        Margin = new Padding(0, 0, 0, 14)
                    };
                    row.ItemUpdated += (_, _) => RecalculateSummary();
                    row.ItemDeleted += (_, _) => { CartService.Current.RemoveItem(item); RenderCartItems(); };
                    flpCartItems.Controls.Add(row);
                }
            }

            flpCartItems.ResumeLayout(true);
            RecalculateSummary();
        }

        private void ChkSelectAll_CheckedChanged(object? sender, EventArgs e)
        {
            if (_isSyncingSelectAll) return;
            bool checkAll = chkSelectAll.Checked;
            foreach (var row in flpCartItems.Controls.OfType<CartItemRow>()) row.SetSelectedSilent(checkAll);
            RecalculateSummary();
        }

        private void RecalculateSummary()
        {
            var items = CartService.Current.Items;
            _isSyncingSelectAll = true;
            chkSelectAll.Checked = items.Count > 0 && items.All(i => i.IsSelected);
            _isSyncingSelectAll = false;

            decimal subtotal = CartService.Current.SelectedSubtotal;
            if (subtotal <= 0M) _discountAmount = 0M;
            else if (_discountAmount > subtotal) _discountAmount = subtotal;

            decimal finalTotal = Math.Max(0M,  subtotal - _discountAmount);
            lblSubtotal.Text = Formatter.Currency(subtotal);
            lblDiscount.Text = _discountAmount > 0M ? $"-({Formatter.Currency(_discountAmount)})" : "0 đ";
            lblFinalTotal.Text = Formatter.Currency(finalTotal);
            btnCheckout.Enabled = subtotal > 0M;
        }

        private async Task ApplyVoucherAsync()
        {
            string code = txtVoucherCode.Text.Trim().ToUpperInvariant();
            decimal subtotal = CartService.Current.SelectedSubtotal;

            if (string.IsNullOrEmpty(code))
            {
                _appliedVoucherCode = null;
                _discountAmount = 0M;
                lblVoucherStatus.ForeColor = Color.FromArgb(180, 60, 50);
                lblVoucherStatus.Text = "Vui lòng nhập mã ưu đãi.";
                RecalculateSummary();
                return;
            }

            if (subtotal <= 0M)
            {
                lblVoucherStatus.ForeColor = Color.FromArgb(180, 60, 50);
                lblVoucherStatus.Text = "Vui lòng chọn ít nhất 1 món trước khi áp mã.";
                return;
            }

            btnApplyVoucher.Enabled = false;
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, $"/api/vouchers/validate?code={Uri.EscapeDataString(code)}&orderAmount={subtotal}".Replace("Uri.EscapeDataString", "Uri.EscapeDataString"));
                if (!string.IsNullOrWhiteSpace(SessionManager.Current.AccessToken))
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.Current.AccessToken);

                using var res = await SharedHttp.SendAsync(req);
                var body = await res.Content.ReadAsStringAsync();

                if (!res.IsSuccessStatusCode)
                {
                    _appliedVoucherCode = null;
                    _discountAmount = 0M;
                    lblVoucherStatus.ForeColor = Color.FromArgb(180, 60, 50);
                    lblVoucherStatus.Text = ExtractErrorMessage(body, $"HTTP {(int)res.StatusCode}: Mã giảm giá không hợp lệ.");
                    RecalculateSummary();
                    return;
                }

                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                decimal discount = 0M;
                if (TryGetDecimal(root, "discountAmount", out var d1)) discount = d1;
                else if (TryGetDecimal(root, "discount", out var d2)) discount = d2;
                else if (TryGetDecimal(root, "discountValue", out var d3)) discount = d3;

                _appliedVoucherCode = code;
                _discountAmount = Math.Min(subtotal, Math.Max(0M,  discount));
                lblVoucherStatus.ForeColor = Color.FromArgb(46, 107, 46);
                lblVoucherStatus.Text = $"Đã áp dụng lã {code} (-{Formatter.Currency(_discountAmount)})";
                RecalculateSummary();
            }
            catch (Exception ex)
            {
                lblVoucherStatus.ForeColor = Color.FromArgb(180, 60, 50);
                lblVoucherStatus.Text = $"Không kiểm tra được mã: {ex.Message}";
            }
            finally { btnApplyVoucher.Enabled = true; }
        }

        private void BtnClearCart_Click(object? sender, EventArgs e)
        {
            if (CartService.Current.Items.Count == 0) return;
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ giỏ hàng không?", "Xóa giỏ hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _appliedVoucherCode = null;
                _discountAmount = 0M;
                txtVoucherCode.Clear();
                lblVoucherStatus.Text = string.Empty;
                CartService.Current.ClearAll();
                RenderCartItems();
            }
        }

        private void OpenCheckout()
        {
            var selectedItems = CartService.Current.Items.Where(i => i.IsSelected).ToList();
            if (selectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn át nhất một món để thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var checkout = new CheckoutForm(selectedItems, _appliedVoucherCode, _discountAmount, txtOrderNote.Text.Trim());
            if (checkout.ShowDialog(this) == DialogResult.OK)
            {
                CartService.Current.ClearSelected();
                _appliedVoucherCode = null;
                _discountAmount = 0M;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private static bool TryGetDecimal(JsonElement element, string propertyName, out decimal value)
        {
            value = 0M;
            if (element.ValueKind != JsonValueKind.Object) return false;
            foreach (var prop in element.EnumerateObject())
                if (string.Equals(prop.Name, propertyName, StringComparison.OrdinalIgnoreCase) && prop.Value.TryGetDecimal(out value))
                    return true;
            return false;
        }

        private static string ExtractErrorMessage(string jsonBody, string fallback)
        {
            if (string.IsNullOrWhiteSpace(jsonBody)) return fallback;
            try
            {
                using var doc = JsonDocument.Parse(jsonBody);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                    foreach (var key in new[] { "detail", "message", "title", "error" })
                        foreach (var prop in doc.RootElement.EnumerateObject())
                            if (string.Equals(prop.Name, key, StringComparison.OrdinalIgnoreCase) && prop.Value.ValueKind == JsonValueKind.String)
                                return prop.Value.GetString() ?? fallback;
            }
            catch { }
            return fallback;
        }
    }
}
