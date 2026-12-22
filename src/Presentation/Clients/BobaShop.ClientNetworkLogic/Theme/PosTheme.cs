namespace BobaShop.ClientNetworkLogic.Theme;

// Customer storefront only. Admin and legacy dialogs use the shared theme.
public static class PosTheme
{
    public const int Gap = 8, Padding = 16, CardRadius = 12, ButtonRadius = 8, Duration = 176;
    public static readonly Color Photo = Color.FromArgb(249, 248, 245);
    public static readonly Color Background = Color.FromArgb(18, 18, 18);
    public static readonly Color Surface = Color.FromArgb(31, 31, 31);
    public static readonly Color BrandDark = Color.FromArgb(41, 41, 41);
    public static readonly Color TextPrimary = Color.FromArgb(247, 231, 206);
    public static readonly Color TextSecondary = Color.FromArgb(175, 172, 168);
    public static readonly Color Highlight = Color.FromArgb(236, 222, 202);
    public static readonly Color Primary = Color.FromArgb(126, 83, 60);
    public static readonly Color PrimaryDark = Color.FromArgb(96, 61, 43);
    public static readonly Color OnPrimary = Color.FromArgb(255, 255, 255);
    public static readonly Color Selected = Color.FromArgb(126, 83, 60);
    public static readonly Color Divider = Color.FromArgb(59, 59, 59);
    public static readonly Color InputBorder = Color.FromArgb(98, 97, 94);
    public static readonly Color Error = Color.FromArgb(214, 93, 76);
}
