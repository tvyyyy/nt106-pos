using System;
using System.Drawing;
using static BobaShop.ClientNetworkLogic.Helpers.UiScale;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic.Theme;

namespace BobaShop.CustomerApp.Controls
{
    public class ProductMiniCard : UserControl
    {
        private PictureBox picProductImage = null!;
        private Label lblProductName = null!;
        private Label lblPrice = null!;
        private readonly DrinkDescription _reason = new(null);


        public ProductMiniCard()
        {
            this.Size = new Size(Px(208), Px(240));
            this.BackColor = ShopPalette.Surface;
            this.Margin = new Padding(0, 0, Px(16), 0);
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Hand;
            InitializeUI();
            foreach (Control child in Controls)
                child.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        }

        private void InitializeUI()
        {
            picProductImage = new PictureBox
            {
                Size = new Size(Px(208), Px(112)),
                Location = new Point(0, 0),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = ShopPalette.Surface
            };
            this.Controls.Add(picProductImage);

            lblProductName = new Label
            {
                Text = "Trà Sữa Trân Châu",
                Font = CustomerFonts.ProductName,
                ForeColor = ShopPalette.TextPrimary,
                Location = new Point(Px(16), Px(120)),
                Size = new Size(Px(176), Px(42)),
                AutoEllipsis = true
            };
            this.Controls.Add(lblProductName);

            lblPrice = new Label
            {
                Text = "35.000đ",
                Font = CustomerFonts.Price,
                ForeColor = ShopPalette.Highlight,
                Location = new Point(Px(16), Px(200)),
                Size = new Size(Px(176), Px(32))
            };
            this.Controls.Add(lblPrice);
            _reason.SetBounds(Px(16), Px(164), Px(176), Px(34));
            _reason.ForeColor = ShopPalette.TextSecondary;
            _reason.Font = CustomerFonts.Caption;
            Controls.Add(_reason);
        }

        public void SetData(string name, decimal price, string reason, Image? productImage)
        {
            lblProductName.Text = name;
            lblPrice.Text = price.ToString("N0") + "đ";
            _reason.Text = reason;
            picProductImage.Image = productImage;
        }
    }
}
