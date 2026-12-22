using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Forms;
using BobaShop.CustomerApp.Services;
using static BobaShop.CustomerApp.Controls.PosUi;
using static BobaShop.ClientNetworkLogic.Helpers.UiScale;

namespace BobaShop.CustomerApp.Controls;

internal sealed class DrinkTile : PosCard
{
    internal MenuProduct Product { get; }
    internal bool Matches;
    internal event Action? Selected;
    private readonly Image? _image;
    private readonly Label _price = Caption("", CustomerFonts.Price, ShopPalette.Highlight);
    private readonly Button _add = ActionButton("Thêm vào giỏ", true);
    private readonly Panel _options = new();
    private string _size = "S", _sugar = "100%", _ice = "100%";
    private int _quantity = 1;
    private decimal UnitPrice => Product.Price + MenuProduct.SizeExtra(_size);

    internal DrinkTile(MenuProduct product, string category)
    {
        Product = product;
        _image = ProductImages.Find(product);
        BackColor = ShopPalette.Surface;
        DoubleBuffered = true;
        Size = new Size(Px(288), Px(324));
        Cursor = Cursors.Hand;
        _price.TextAlign = ContentAlignment.MiddleRight;
        this.Place(Caption(product.ProductName, CustomerFonts.ProductName, ShopPalette.TextPrimary), 16, 8, 168, 40);
        this.Place(_price, 184, 8, 88, 40);
        _price.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Controls[0].Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        var photo = new PictureBox { Image = _image, SizeMode = PictureBoxSizeMode.Zoom, BackColor = ShopPalette.Photo };
        this.Place(photo, 16, 48, 64, 64);
        PosShape.Round(photo, ShopPalette.ButtonRadius);
        var description = new DrinkDescription(product.Description ?? category);
        this.Place(description, 88, 48, 188, 32);
        description.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        var details = ActionButton("Topping và ghi chú  ›");
        details.ForeColor = ShopPalette.Highlight;
        details.TextAlign = ContentAlignment.MiddleLeft;
        details.FlatAppearance.BorderSize = 0;
        this.Place(details, 88, 80, 184, 32);
        details.Click += (_, _) =>
        {
            using var dialog = new picProduct(Product, _image);
            dialog.SetOptions(_size, _sugar, _ice, _quantity);
            dialog.ShowDialog(this);
        };
        Click += (_, _) => Selected?.Invoke();
        foreach (Control control in Controls)
            if (control != details) control.Click += (_, _) => Selected?.Invoke();

        this.Place(_options, 8, 120, 272, 200);
        _options.SizeChanged += (_, _) => PosShape.Round(_options, ShopPalette.ButtonRadius);
        _options.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        _options.BackColor = ShopPalette.BrandDark;
        AddChoices("Cỡ", 8, ["S", "M", "L"], _size, s => _size = s);
        AddChoices("Đá", 56, ["0%", "50%", "70%", "100%"], _ice, s => _ice = s);
        AddChoices("Đường", 104, ["0%", "50%", "70%", "100%"], _sugar, s => _sugar = s);
        var quantity = Caption("1", Medium, ShopPalette.TextPrimary);
        quantity.TextAlign = ContentAlignment.MiddleCenter;
        var minus = ActionButton("−");
        var plus = ActionButton("+");
        minus.Click += (_, _) => { if (_quantity > 1) _quantity--; quantity.Text = _quantity.ToString(); UpdatePrice(); };
        plus.Click += (_, _) => { _quantity++; quantity.Text = _quantity.ToString(); UpdatePrice(); };
        _options.Place(minus, 8, 152, 32, 36);
        _options.Place(quantity, 40, 152, 36, 36);
        _options.Place(plus, 76, 152, 32, 36);
        _options.Place(_add, 116, 152, 148, 36);
        _add.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _add.Click += (_, _) => CartService.Current.AddItem(new CartItem
        {
            ProductID = Product.ProductId, ProductName = Product.ProductName, ProductImage = _image,
            BasePrice = UnitPrice, Size = _size, SugarLevel = _sugar, IceLevel = _ice, Quantity = _quantity
        });
        UpdatePrice();
    }

    private void AddChoices(string title, int y, string[] values, string initial, Action<string> select)
    {
        _options.Place(Caption(title), 8, y, 56, 36);
        var buttons = new List<Button>();
        int step = 200 / values.Length;
        foreach (string value in values)
        {
            var choice = ActionButton(value);
            choice.BackColor = value == initial ? ShopPalette.Selected : ShopPalette.Surface;
            choice.FlatAppearance.BorderSize = 0;
            _options.Place(choice, 64 + buttons.Count * step, y, step - 2, 36);
            buttons.Add(choice);
            choice.Click += (_, _) =>
            {
                select(value);
                foreach (var b in buttons) b.BackColor = b == choice ? ShopPalette.Selected : ShopPalette.Surface;
                UpdatePrice();
            };
        }
        _options.SizeChanged += (_, _) =>
        {
            int available = _options.ClientSize.Width - Px(72);
            for (int i = 0; i < buttons.Count; i++)
            {
                int left = available * i / buttons.Count;
                int right = available * (i + 1) / buttons.Count;
                buttons[i].SetBounds(Px(64) + left, Px(y), right - left - Px(8), Px(36));
            }
        };
    }

    private void UpdatePrice() => _price.Text = Formatter.Currency(UnitPrice * _quantity);

    internal void Expand(bool expanded)
    {
        if (_options.Visible == expanded && Visible) return;
        _options.Visible = expanded;
        Invalidate();
    }

}
