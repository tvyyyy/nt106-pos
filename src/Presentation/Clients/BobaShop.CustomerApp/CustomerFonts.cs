using BobaShop.ClientNetworkLogic.Theme;

namespace BobaShop.CustomerApp;

internal static class CustomerFonts
{
    public static readonly Font Hero = Create(40F, FontStyle.Bold);
    public static readonly Font Brand = Create(21F, FontStyle.Bold);
    public static readonly Font Title = new Font("Cambria", 23F, FontStyle.Regular);
    public static readonly Font Display = new Font("Cambria", 29F, FontStyle.Regular);
    public static readonly Font Wordmark = new Font("Cambria", 16F, FontStyle.Regular);
    public static readonly Font Heading = Create(13F, FontStyle.Bold);
    public static readonly Font BodyLarge = Create(12.5F);
    public static readonly Font Body = Create(10.5F);
    public static readonly Font BodyBold = Create(10.5F, FontStyle.Bold);
    public static readonly Font Caption = Create(9F);
    public static readonly Font Button = Create(14F, FontStyle.Bold);

    public static Font Create(float size, FontStyle style = FontStyle.Regular)
    {
        return new Font("Segoe UI", size, style);
    }
}
