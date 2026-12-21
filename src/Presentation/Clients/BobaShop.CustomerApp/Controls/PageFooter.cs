using BobaShop.ClientNetworkLogic.Helpers;

namespace BobaShop.CustomerApp.Controls;

public sealed class PageFooter : Control
{
    public const int FooterHeight = 144;

    public PageFooter()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = ShopPalette.Surface;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        int x = UiScale.Px(24);
        void Line(string text, int top, Font font, Color color) =>
            TextRenderer.DrawText(e.Graphics, text, font,
                new Rectangle(x, UiScale.Px(top), Width - 2 * x, UiScale.Px(32)),
                color, TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        Line("Drink Management POS", 16, CustomerFonts.Wordmark, ShopPalette.TextPrimary);
        Line("Khu phố 6, phường Linh Trung, TP. Thủ Đức, TP. Hồ Chí Minh", 56,
            CustomerFonts.Body, ShopPalette.TextSecondary);
        Line("07:00 – 22:00 mỗi ngày     ·     1900 0000     ·     hotro@bobashop.example", 80,
            CustomerFonts.Body, ShopPalette.TextSecondary);
        Line("© 2026  ·  Đồ án NT106  ·  Thông tin minh họa", 112,
            CustomerFonts.Caption, ShopPalette.TextSecondary);
    }
}
