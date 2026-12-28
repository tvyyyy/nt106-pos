using static BobaShop.CustomerApp.Controls.PosUi;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobaShop.Application.DTOs.Menu;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.ClientNetworkLogic.Services;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp.Forms
{
    public partial class picProduct : Form
    {
        private readonly MenuProduct? _product;
        private readonly OrderApiService _orderApi = new();
        private IReadOnlyList<ToppingDto> _apiToppings = Array.Empty<ToppingDto>();
        private int _quantity = 1;

        public picProduct()
        {
            InitializeComponent();
            FormClosed += (_, _) => _orderApi.Dispose();
        }

        public picProduct(MenuProduct product, Image? image) : this()
        {
            _product = product ?? throw new ArgumentNullException(nameof(product));

            Text = $"Chi tiết món - {_product.ProductName}";
            lblProductName.Text = _product.ProductName;
            lblBasePrice.Text = Formatter.Currency(_product.Price);

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = image ?? ProductImages.Find(product.ProductName);

            rbSizeS.Text = "S (+0đ)";
            rbSizeM.Text = "M (+5.000đ)";
            rbSizeL.Text = "L (+10.000đ)";

            chkTranChauDen.Text = "Trân châu đen (+5k)";
            chkTranChauTrang.Text = "Trân châu trắng (+6k)";
            chkThachDua.Text = "Thạch dừa (+5k)";
            chkPudding.Text = "Pudding (+7k)";
            chkKemCheese.Text = "Kem Cheese (+10k)";

            rbSizeS.CheckedChanged += Option_CheckedChanged;
            rbSizeM.CheckedChanged += Option_CheckedChanged;
            rbSizeL.CheckedChanged += Option_CheckedChanged;

            chkTranChauDen.CheckedChanged += Option_CheckedChanged;
            chkTranChauTrang.CheckedChanged += Option_CheckedChanged;
            chkThachDua.CheckedChanged += Option_CheckedChanged;
            chkPudding.CheckedChanged += Option_CheckedChanged;
            chkKemCheese.CheckedChanged += Option_CheckedChanged;

            btnMinus.Click += BtnMinus_Click;
            btnPlus.Click += BtnPlus_Click;
            btnAddToCart.Click += BtnAddToCart_Click;

            ArrangeDetails(product);
            UpdateTotalDisplay();
        }

        private void ArrangeDetails(MenuProduct product)
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.None;
            Icon = BrandAssets.AppIcon;
            BackColor = ShopPalette.Background;
            ForeColor = ShopPalette.TextPrimary;
            Font = CustomerFonts.Body;
            ClientSize = new Size(UiScale.Px(752), UiScale.Px(496));
            OrderDialogLayout.Configure(this);
            foreach (Control old in Controls) old.Visible = false;
            var photo = new Panel { BackColor = ShopPalette.Surface };
            this.Place(photo, 24, 24, 248, 448);
            void Put(Control host, Control control, int x, int y, int width, int height)
            {
                control.Visible = true;
                control.AutoSize = false;
                control.Dock = DockStyle.None;
                control.Anchor = AnchorStyles.Left | AnchorStyles.Top;
                control.BackColor = host.BackColor;
                control.ForeColor = ShopPalette.TextPrimary;
                control.Font = Medium;
                host.Place(control, x, y, width, height);
            }
            Put(photo, pictureBox1, 16, 16, 216, 184);
            pictureBox1.BorderStyle = BorderStyle.None;
            Put(photo, lblProductName, 16, 208, 216, 48);
            lblProductName.Font = CustomerFonts.Heading;
            lblProductName.TextAlign = ContentAlignment.MiddleLeft;
            Put(photo, lblBasePrice, 16, 256, 216, 28);
            lblBasePrice.ForeColor = ShopPalette.Highlight;
            lblBasePrice.Font = CustomerFonts.Total;
            photo.Place(Caption(product.Description ?? ""), 16, 284, 216, 44);
            Put(photo, btnMinus, 16, 336, 48, 40);
            Put(photo, btnPlus, 184, 336, 48, 40);
            Put(photo, lblQuantity, 72, 336, 104, 40);
            lblQuantity.TextAlign = ContentAlignment.MiddleCenter;
            Put(photo, btnAddToCart, 8, 392, 232, 48);
            foreach (var b in new[] { btnMinus, btnPlus, btnAddToCart })
            {
                b.BorderRadius = UiScale.Px(8);
                b.BackColor = b == btnAddToCart ? ShopPalette.Primary : ShopPalette.Divider;
                b.Cursor = Cursors.Hand;
            }
            void Options(string title, int top, params RadioButton[] choices)
            {
                this.Place(Caption(title, Medium, ShopPalette.Highlight), 296, top, 432, 24);
                var row = new Panel();
                this.Place(row, 296, top + 28, 432, 40);
                int step = 440 / choices.Length;
                for (int i = 0; i < choices.Length; i++)
                {
                    var r = choices[i];
                    Put(row, r, step * i, 0, step - 8, 40);
                    r.Appearance = Appearance.Button;
                    r.TextAlign = ContentAlignment.MiddleCenter;
                    r.FlatStyle = FlatStyle.Flat;
                    r.Font = Small;
                    r.Cursor = Cursors.Hand;
                    r.BackColor = ShopPalette.Surface;
                    r.FlatAppearance.BorderColor = ShopPalette.Divider;
                    r.FlatAppearance.CheckedBackColor = ShopPalette.Primary;
                    r.FlatAppearance.MouseOverBackColor = ShopPalette.PrimaryDark;
                }
            }
            Options("Kích cỡ", 16, rbSizeS, rbSizeM, rbSizeL);
            Options("Lượng đường", 96, rbSugar100, rbSugar70, rbSugar50, rbSugar0);
            Options("Lượng đá", 176, rbIce100, rbIce70, rbIce50, rbIce0);
            this.Place(Caption("Topping", Medium, ShopPalette.Highlight), 296, 256, 432, 24);
            var extras = new[] { chkTranChauDen, chkPudding, chkThachDua, chkTranChauTrang, chkKemCheese };
            for (int i = 0; i < extras.Length; i++)
            {
                var box = extras[i];
                Put(this, box, 296 + i % 2 * 220, 284 + i / 2 * 32, 212, 28);
                box.Appearance = Appearance.Button;
                box.TextAlign = ContentAlignment.MiddleCenter;
                box.Font = Small;
                box.FlatStyle = FlatStyle.Flat;
                box.FlatAppearance.BorderColor = ShopPalette.Divider;
                box.FlatAppearance.CheckedBackColor = ShopPalette.Primary;
                box.BackColor = ShopPalette.Surface;
                box.Cursor = Cursors.Hand;
            }
            this.Place(Caption("Ghi chú", Medium, ShopPalette.Highlight), 296, 388, 432, 28);
            Put(this, textBox1, 296, 420, 432, 52);
            textBox1.Multiline = true;
            textBox1.BackColor = ShopPalette.Surface;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.PlaceholderText = "Ví dụ: ít đá, để riêng topping";
            ResumeLayout(true);
        }

        private async void picProduct_Load(object sender, EventArgs e)
        {
            if (_product is not null)
            {
                chkTranChauDen.Checked = false;
                chkTranChauTrang.Checked = false;
                chkThachDua.Checked = false;
                chkPudding.Checked = false;
                chkKemCheese.Checked = false;
                UpdateTotalDisplay();
                await LoadApiToppingsAsync();
            }
        }

        private async Task LoadApiToppingsAsync()
        {
            foreach (var box in new[] { chkTranChauDen, chkTranChauTrang, chkThachDua, chkPudding, chkKemCheese })
                box.Enabled = false;
            var res = await _orderApi.GetToppingsAsync();
            if (IsDisposed) return;
            if (res.Success && res.Data is not null)
            {
                _apiToppings = res.Data;
                BindToppingLabel(chkTranChauDen, "Trân châu đen");
                BindToppingLabel(chkTranChauTrang, "Trân châu trắng");
                BindToppingLabel(chkThachDua, "Thạch dừa");
                BindToppingLabel(chkPudding, "Pudding");
                BindToppingLabel(chkKemCheese, "Kem Cheese");
                UpdateTotalDisplay();
            }
        }

        private void BindToppingLabel(CheckBox chk, string name)
        {
            var match = _apiToppings.FirstOrDefault(t =>
                string.Equals(t.ToppingName, name, StringComparison.OrdinalIgnoreCase));
            chk.Enabled = match is not null;
            if (match is null)
            {
                chk.BackColor = ShopPalette.Divider;
                chk.ForeColor = ShopPalette.TextSecondary;
            }
            else
            {
                chk.BackColor = ShopPalette.Surface;
                chk.ForeColor = ShopPalette.TextPrimary;
            }
            chk.Tag = match;
            chk.Text = match is null ? $"{name} (hết)" : $"{match.ToppingName} (+{Formatter.Currency(match.Price)})";
        }

        private void Option_CheckedChanged(object? sender, EventArgs e) => UpdateTotalDisplay();

        private void BtnMinus_Click(object? sender, EventArgs e)
        {
            if (_quantity > 1)
            {
                _quantity--;
                lblQuantity.Text = _quantity.ToString();
                UpdateTotalDisplay();
            }
        }

        private void BtnPlus_Click(object? sender, EventArgs e)
        {
            _quantity++;
            lblQuantity.Text = _quantity.ToString();
            UpdateTotalDisplay();
        }

        internal void SetOptions(string size, string sugar, string ice, int quantity)
        {
            (size == "L" ? rbSizeL : size == "M" ? rbSizeM : rbSizeS).Checked = true;
            (sugar == "100%" ? rbSugar100 : sugar == "70%" ? rbSugar70 : sugar == "50%" ? rbSugar50 : rbSugar0).Checked = true;
            (ice == "100%" ? rbIce100 : ice == "70%" ? rbIce70 : ice == "50%" ? rbIce50 : rbIce0).Checked = true;
            _quantity = quantity;
            lblQuantity.Text = quantity.ToString();
            UpdateTotalDisplay();
        }

        private decimal GetSizeExtraPrice() =>
            MenuProduct.SizeExtra(rbSizeL.Checked ? "L" : rbSizeM.Checked ? "M" : "S");

        private List<CartTopping> GetSelectedToppings()
        {
            var toppings = new List<CartTopping>();
            foreach (var box in new[] { chkTranChauDen, chkTranChauTrang, chkThachDua, chkPudding, chkKemCheese })
                if (box.Checked && box.Tag is ToppingDto topping)
                    toppings.Add(new CartTopping { ToppingID = topping.ToppingID, ToppingName = topping.ToppingName, Price = topping.Price });
            return toppings;
        }

        private void UpdateTotalDisplay()
        {
            if (_product is null) return;

            decimal toppingTotal = GetSelectedToppings().Sum(t => t.Price);
            decimal unitPrice = _product.Price + GetSizeExtraPrice() + toppingTotal;
            decimal total = unitPrice * _quantity;

            lblBasePrice.Text = Formatter.Currency(unitPrice);
            btnAddToCart.Text = $"Thêm vào giỏ · {Formatter.Currency(total)}";
        }

        private void BtnAddToCart_Click(object? sender, EventArgs e)
        {
            if (_product is null) return;

            string size = rbSizeL.Checked ? "L" : rbSizeM.Checked ? "M" : "S";
            string sugar = rbSugar100.Checked ? "100%" : rbSugar70.Checked ? "70%" : rbSugar50.Checked ? "50%" : "0%";
            string ice = rbIce100.Checked ? "100%" : rbIce70.Checked ? "70%" : rbIce50.Checked ? "50%" : "0%";

            var item = new CartItem
            {
                ProductID = _product.ProductId,
                ProductName = _product.ProductName,
                ProductImage = pictureBox1.Image,
                BasePrice = _product.Price + GetSizeExtraPrice(),
                Quantity = _quantity,
                Size = size,
                SugarLevel = sugar,
                IceLevel = ice,
                Note = textBox1.Text.Trim(),
                Toppings = GetSelectedToppings(),
                IsSelected = true
            };

            CartService.Current.AddItem(item);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void txtNote_TextChanged(object sender, EventArgs e) { }
        private void roundedTextBox1_TextChanged(object sender, EventArgs e) { }
    }
}

