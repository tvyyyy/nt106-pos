namespace BobaShop.CustomerApp;

internal static class BrandAssets
{
    private static Bitmap Load(string file)
    {
        using var source = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", file));
        return new Bitmap(source);
    }

    public static readonly Bitmap LoginPhoto = Load("Login-UI.jpg");
    public static readonly Bitmap Logo = Load("pos-logo.png");
    public static readonly Bitmap[] Slides = { Load("UI-1.jpg"), Load("UI-2.png"), Load("UI-3.jpg") };
    public static readonly Icon AppIcon = new(Path.Combine(AppContext.BaseDirectory, "Resources", "pos.ico"));
}
