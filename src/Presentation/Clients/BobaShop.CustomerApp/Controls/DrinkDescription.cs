using System.Drawing.Text;

namespace BobaShop.CustomerApp.Controls;

internal sealed class DrinkDescription : Control
{
    public DrinkDescription(string? text)
    {
        Text = text ?? string.Empty;
        Font = CustomerFonts.Description;
        ForeColor = ShopPalette.TextSecondary;
        TabStop = false;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e) => Draw(e.Graphics, Text, ClientRectangle);

    internal static void Draw(Graphics graphics, string? text, RectangleF bounds)
    {
        if (string.IsNullOrWhiteSpace(text) || bounds.Width <= 0) return;
        var font = CustomerFonts.Description;
        bounds.Height = Math.Min(bounds.Height, (float)Math.Ceiling(font.GetHeight(graphics) * 2) + 1);
        using var format = new StringFormat
        {
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.LineLimit
        };
        using var brush = new SolidBrush(ShopPalette.TextSecondary);
        graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        graphics.DrawString(text, font, brush, bounds, format);
    }
}
