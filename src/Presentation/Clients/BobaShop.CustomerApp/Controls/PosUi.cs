using static BobaShop.ClientNetworkLogic.Helpers.UiScale;

namespace BobaShop.CustomerApp.Controls;

internal static class PosUi
{
    internal static readonly Font Small = CustomerFonts.Description;
    internal static readonly Font Medium = CustomerFonts.Button;
    internal static readonly Font Icon = CustomerFonts.NavigationIcon;
    internal static Label Caption(string text, Font? font = null, Color? color = null) => new()
    {
        Text = text, Font = font ?? Small, ForeColor = color ?? ShopPalette.TextSecondary,
        TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true, UseMnemonic = false
    };

    internal static Button ActionButton(string text, bool primary = false)
    {
        var button = new Button
        {
            FlatStyle = FlatStyle.Flat, Font = CustomerFonts.Button, Text = text, Cursor = Cursors.Hand,
            ForeColor = primary ? ShopPalette.OnPrimary : ShopPalette.TextPrimary, BackColor = primary ? ShopPalette.Primary : ShopPalette.Surface,
            UseVisualStyleBackColor = false, UseMnemonic = false, Margin = Padding.Empty
        };
        button.FlatAppearance.BorderColor = ShopPalette.Divider;
        button.FlatAppearance.BorderSize = primary ? 0 : 1;
        button.FlatAppearance.MouseOverBackColor = primary ? ShopPalette.PrimaryDark : ShopPalette.Divider;
        button.FlatAppearance.MouseDownBackColor = primary ? ShopPalette.PrimaryDark : ShopPalette.Selected;
        return button;
    }

    internal static void Place(this Control host, Control child, int x, int y, int width, int height)
    {
        child.SetBounds(Px(x), Px(y), Px(width), Px(height));
        host.Controls.Add(child);
    }
}
