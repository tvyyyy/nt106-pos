using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Forms;
using BobaShop.CustomerApp.Services;
using static BobaShop.CustomerApp.Controls.PosUi;
using static BobaShop.ClientNetworkLogic.Helpers.UiScale;

namespace BobaShop.CustomerApp.Controls;

internal sealed class BillPanel : Panel
{
    private readonly Panel _rows = new() { AutoScroll = true };
    private readonly Label _count = Caption("");
    private readonly Label _total = Caption("", CustomerFonts.Total, ShopPalette.Highlight);
    private readonly Button _checkout = ActionButton("Thanh toán", true);

    internal BillPanel(UserChip profile, EventHandler openCart)
    {
        BackColor = ShopPalette.Surface;
        Width = Px(312);
        var top = new Panel { Dock = DockStyle.Top, Height = Px(112) };
        top.Place(profile, 16, 16, 220, 40);
        var cart = ActionButton("\uE7BF");
        cart.Font = PosUi.Icon;
        cart.AccessibleName = "Mở giỏ hàng";
        cart.Click += openCart;
        top.Place(cart, 256, 16, 40, 40);
        top.Place(Caption("Hóa đơn", CustomerFonts.Heading, ShopPalette.TextPrimary), 16, 72, 160, 32);
        _count.TextAlign = ContentAlignment.MiddleRight;
        top.Place(_count, 176, 72, 120, 32);

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = Px(168) };
        bottom.Place(Caption("Tổng đã chọn", Medium, ShopPalette.TextPrimary), 16, 8, 136, 32);
        _total.TextAlign = ContentAlignment.MiddleRight;
        bottom.Place(_total, 144, 8, 152, 32);
        var voucher = ActionButton("Mã giảm giá và ghi chú     →");
        voucher.Click += openCart;
        bottom.Place(voucher, 16, 56, 280, 40);
        _checkout.Font = Medium;
        _checkout.Click += (_, _) =>
        {
            var selected = CartService.Current.Items.Where(i => i.IsSelected).ToList();
            if (selected.Count == 0) return;
            using var checkout = new CheckoutForm(selected, null, 0m, string.Empty);
            if (checkout.ShowDialog(this) == DialogResult.OK) CartService.Current.ClearSelected();
        };
        bottom.Place(_checkout, 16, 104, 280, 48);
        Controls.AddRange([new DarkScrollHost(_rows) { Dock = DockStyle.Fill }, top, bottom]);
    }

    internal void RefreshBill()
    {
        var cart = CartService.Current;
        _count.Text = $"{cart.TotalQuantity} món";
        _total.Text = Formatter.Currency(cart.SelectedSubtotal);
        _checkout.Enabled = cart.Items.Any(i => i.IsSelected);
        var offset = -_rows.AutoScrollPosition.Y;
        _rows.SuspendLayout();
        _rows.AutoScrollPosition = Point.Empty;
        while (_rows.Controls.Count > 0) _rows.Controls[0].Dispose();
        if (cart.Items.Count == 0)
            _rows.Place(Caption("Chọn món để thêm vào hóa đơn."), 16, 8, 280, 40);
        int y = 0;
        foreach (var item in cart.Items)
        {
            var row = new Panel();
            row.Place(new PictureBox { Image = item.ProductImage, SizeMode = PictureBoxSizeMode.Zoom }, 0, 8, 48, 56);
            var title = Caption(item.ProductName, CustomerFonts.ProductName, ShopPalette.TextPrimary);
            row.Place(title, 56, 0, 216, 40);
            row.Place(Caption($"{item.Size}  ·  Đá {item.IceLevel}  ·  Đường {item.SugarLevel}"), 56, 40, 216, 24);
            var amount = Caption(Formatter.Currency(item.TotalPrice), CustomerFonts.Price, ShopPalette.Highlight);
            amount.TextAlign = ContentAlignment.MiddleRight;
            row.Place(amount, 160, 64, 112, 28);
            var minus = ActionButton(item.Quantity == 1 ? "×" : "−");
            var plus = ActionButton("+");
            minus.Click += (_, _) =>
            {
                if (item.Quantity == 1) cart.RemoveItem(item);
                else { item.Quantity--; cart.NotifyChanged(); }
            };
            plus.Click += (_, _) => { item.Quantity++; cart.NotifyChanged(); };
            row.Place(minus, 56, 64, 28, 28);
            row.Place(Caption(item.Quantity.ToString(), Small, ShopPalette.TextPrimary), 92, 64, 28, 28);
            row.Place(plus, 120, 64, 28, 28);
            var select = new AntdUI.Checkbox { Fill = ShopPalette.Primary, Checked = item.IsSelected, AccessibleName = item.ProductName };
            select.CheckedChanged += (_, _) => { item.IsSelected = select.Checked; cart.NotifyChanged(); };
            row.Place(select, 16, 64, 24, 24);
            _rows.Place(row, 16, y, 272, 104);
            y += 104;
        }
        _rows.ResumeLayout(true);
        _rows.AutoScrollPosition = new Point(0, offset);
    }
}
