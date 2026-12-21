using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace BobaShop.ClientNetworkLogic.Theme;

/// <summary>Process-wide fonts for both WinForms clients. Do not dispose shared instances.</summary>
public static class AppFonts
{
    private const uint FontResourcePrivate = 0x10;
    private static readonly PrivateFontCollection BundledFonts = LoadBundledFonts();
    public const string PreferredDisplayFamily = "Baloo 2";
    public const string PreferredBodyFamily = "Inter";
    public const string IconFamily = "Segoe MDL2 Assets";
    public static string FallbackFamily => SystemFonts.MessageBoxFont!.Name;
    private static readonly FontFamily? RegularFace = FindBundledFamily(PreferredBodyFamily);
    private static readonly FontFamily? MediumFace = FindBundledFamily("Inter Medium");
    private static readonly FontFamily? SemiBoldFace = FindBundledFamily("Inter SemiBold");
    private static readonly FontFamily? DisplayFace = FindBundledFamily(PreferredDisplayFamily);

    public static readonly Font Hero = Create(DisplayFace, PreferredDisplayFamily, 40F, FontStyle.Bold);
    public static readonly Font Brand = Create(DisplayFace, PreferredDisplayFamily, 21F, FontStyle.Bold);
    public static readonly Font Title = new("Cambria", 23F);
    public static readonly Font Display = new("Cambria", 29F);
    public static readonly Font Wordmark = new("Cambria", 16F);
    public static readonly Font LoginTitle = new("Cambria", 28F);
    public static readonly Font LoginBrand = new("Cambria", 19F);
    public static readonly Font NavigationIcon = new(IconFamily, 16F);

    public static readonly Font ProductName = Medium(10.5F);
    public static readonly Font Price = SemiBold(10.5F);
    public static readonly Font Description = Create(8.5F);
    public static readonly Font Button = Medium(10F);
    public static readonly Font Total = SemiBold(12F);
    public static readonly Font Heading = SemiBold(13F);
    public static readonly Font BodyLarge = Create(12.5F);
    public static readonly Font Body = Create(10.5F);
    public static readonly Font BodyBold = Price;
    public static readonly Font Caption = Description;

    public static Font Medium(float size) => Create(MediumFace, "Inter Medium", size, FontStyle.Regular);
    public static Font SemiBold(float size) => Create(SemiBoldFace, "Inter SemiBold", size, FontStyle.Regular);

    // Caller owns fonts created for custom sizes, e.g. owner-drawn reports.
    public static Font Create(float size, FontStyle style = FontStyle.Regular,
        GraphicsUnit unit = GraphicsUnit.Point, byte charSet = 1)
    {
        var face = style.HasFlag(FontStyle.Bold) ? SemiBoldFace : RegularFace;
        var actual = style & ~FontStyle.Bold;
        if (face != null) return new Font(face, size, actual, unit, charSet);
        return new Font(PreferredBodyFamily, size, style, unit, charSet);
    }

    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern int AddFontResourceEx(string fileName, uint flags, IntPtr reserved);

    /// <summary>
    /// Chép các file .ttf nhúng trong dll ra thư mục tạm rồi nạp cho cả GDI+ (Graphics.DrawString)
    /// và GDI (Label, Button, TextBox). Lỗi ở bước nào thì bỏ qua file đó.
    /// </summary>
    private static PrivateFontCollection LoadBundledFonts()
    {
        var collection = new PrivateFontCollection();
        try
        {
            var assembly = typeof(AppFonts).Assembly;
            var folder = Path.Combine(Path.GetTempPath(), "BobaShop", "Fonts");
            Directory.CreateDirectory(folder);

            foreach (var resourceName in assembly.GetManifestResourceNames())
            {
                if (!resourceName.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                try
                {
                    using var stream = assembly.GetManifestResourceStream(resourceName);
                    if (stream is null)
                    {
                        continue;
                    }

                    // Tên resource có dạng "BobaShop.ClientNetworkLogic.Theme.Fonts.Baloo2-Bold.ttf".
                    var parts = resourceName.Split('.');
                    var fileName = parts.Length >= 2 ? $"{parts[^2]}.{parts[^1]}" : resourceName;
                    var path = Path.Combine(folder, fileName);

                    if (!File.Exists(path) || new FileInfo(path).Length != stream.Length)
                    {
                        using var file = File.Create(path);
                        stream.CopyTo(file);
                    }

                    collection.AddFontFile(path);
                    AddFontResourceEx(path, FontResourcePrivate, IntPtr.Zero);
                }
                catch (Exception)
                {
                    // Bỏ qua file font hỏng hoặc không ghi được, các file khác vẫn nạp tiếp.
                }
            }
        }
        catch (Exception)
        {
            // Không nạp được font đi kèm thì dùng font đã cài hoặc font mặc định.
        }

        return collection;
    }

    private static FontFamily? FindBundledFamily(string familyName)
    {
        try
        {
            foreach (var family in BundledFonts.Families)
            {
                if (string.Equals(family.Name, familyName, StringComparison.OrdinalIgnoreCase))
                {
                    return family;
                }
            }
        }
        catch (Exception)
        {
            // Coi như không có font đi kèm.
        }

        return null;
    }

    private static Font Create(FontFamily? bundledFamily, string preferredFamily, float size, FontStyle style)
    {
        // Ưu tiên font đi kèm, kế đến font cùng tên đã cài trong Windows, cuối cùng là font hệ thống.
        if (bundledFamily is not null)
        {
            try
            {
                if (bundledFamily.IsStyleAvailable(style))
                {
                    return new Font(bundledFamily, size, style);
                }
            }
            catch (ArgumentException)
            {
                // Thử cách tiếp theo.
            }
        }

        try
        {
            var font = new Font(preferredFamily, size, style);
            if (string.Equals(font.Name, preferredFamily, StringComparison.OrdinalIgnoreCase))
            {
                return font;
            }

            font.Dispose();
        }
        catch (ArgumentException)
        {
            // Thử cách tiếp theo.
        }

        return new Font(FallbackFamily, size, style);
    }
}
