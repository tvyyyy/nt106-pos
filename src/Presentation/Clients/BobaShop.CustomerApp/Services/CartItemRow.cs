using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic.Helpers;

namespace BobaShop.CustomerApp.Services
{
    public partial class CartItemRow : UserControl
    {
        public CartItem? Item { get; private set; }

        public event EventHandler? ItemUpdated;
        public event EventHandler? ItemDeleted;

        public CartItemRow()
        {
            InitializeComponent();
        }

        public CartItemRow(CartItem item, Image? productImage = null) : this()
        {
            Bind(item, productImage);
        }

        public void Bind(CartItem item, Image? productImage = null)
        {
            Item = item ?? throw new ArgumentNullException(nameof(item));

            chkSelect.CheckedChanged -= ChkSelect_CheckedChanged;
            btnMinus.Click -= BtnMinus_Click;
            btnPlus.Click -= BtnPlus_Click;
            btnDelete.Click -= BtnDelete_Click;

            chkSelect.Checked = item.IsSelected;
            lblProductName.Text = item.ProductName;

            var toppingText = item.Toppings is { Count: > 0 }
                ? string.Join(", ", item.Toppings.Select(t => t.ToppingName))
                : "Không";

            var noteText = string.IsNullOrWhiteSpace(item.Note) ? "Không" : item.Note.Trim();

            lblOptions.Text =
                $"Size: {item.Size} | Đường: {item.SugarLevel} | Đá: {item.IceLevel}\r\n" +
                $"Topping: {toppingText}\r\n" +
                $"Ghi chú: {noteText}";

            picProduct.Image = productImage ?? BrandAssets.Logo;

            RefreshNumbers();

            chkSelect.CheckedChanged += ChkSelect_CheckedChanged;
            btnMinus.Click += BtnMinus_Click;
            btnPlus.Click += BtnPlus_Click;
            btnDelete.Click += BtnDelete_Click;
        }

        public void SetSelectedSilent(bool isSelected)
        {
            if (Item is null) return;
            Item.IsSelected = isSelected;

            chkSelect.CheckedChanged -= ChkSelect_CheckedChanged;
            chkSelect.Checked = isSelected;
            chkSelect.CheckedChanged += ChkSelect_CheckedChanged;
        }

        private void RefreshNumbers()
        {
            if (Item is null) return;

            decimal toppingUnit = Item.Toppings?.Sum(t => t.Price) ?? 0m;
            decimal unitPrice = Item.BasePrice + toppingUnit;

            lblQuantity.Text = Item.Quantity.ToString();
            lblUnitPrice.Text = Formatter.Currency(unitPrice);
            lblTotalPrice.Text = Formatter.Currency(Item.TotalPrice);
        }

        private void ChkSelect_CheckedChanged(object? sender, EventArgs e)
        {
            if (Item is null) return;
            Item.IsSelected = chkSelect.Checked;
            ItemUpdated?.Invoke(this, EventArgs.Empty);
        }

        private void BtnMinus_Click(object? sender, EventArgs e)
        {
            if (Item is null) return;

            if (Item.Quantity > 1)
            {
                Item.Quantity--;
                RefreshNumbers();
                CartService.Current.NotifyChanged();
                ItemUpdated?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                var confirm = MessageBox.Show(
                    $"Bạn muốn xóa \"{Item.ProductName}\" khỏi giỏ hàng?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    ItemDeleted?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void BtnPlus_Click(object? sender, EventArgs e)
        {
            if (Item is null) return;

            Item.Quantity++;
            RefreshNumbers();
            CartService.Current.NotifyChanged();
            ItemUpdated?.Invoke(this, EventArgs.Empty);
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (Item is null) return;
            ItemDeleted?.Invoke(this, EventArgs.Empty);
        }

        private void CartItemRow_Load(object sender, EventArgs e)
        {

        }
    }
}