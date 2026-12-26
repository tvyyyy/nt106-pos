using BobaShop.ClientNetworkLogic.Helpers;

namespace BobaShop.CustomerApp.Services;

internal static class ProductImages
{
    private static readonly IReadOnlyDictionary<string, Lazy<Image?>> Photos =
        new Dictionary<string, Lazy<Image?>>(StringComparer.Ordinal)
        {
            ["bac xiu"] = Photo("bac-xiu.jpg"),
            ["ca phe sua da"] = Photo("ca-phe-sua-da.png"),
            ["cappuccino"] = Photo("cappuccino.png"),
            ["ca phe da xay"] = Photo("ca-phe-da-xay.jpg"),
            ["ca phe den da"] = Photo("ca-phe-den-da.jpg"),
            ["ca phe muoi"] = Photo("ca-phe-muoi.jpeg"),
            ["cold brew cam"] = Photo("cold-brew-cam.png"),
            ["cookie & cream da xay"] = Photo("cookie-cream.jpg"),
            ["americano sua"] = Photo("americano-sua.jpg", "ca-phe-sua-da.png"),
            ["latte"] = Photo("latte.jpg", "ca-phe-sua-da.png"),
            ["americano"] = Photo("americano.jpg", "ca-phe-den-da.jpg"),
            ["cortado"] = Photo("cortado.jpg", "ca-phe-sua-da.png"),
            ["espresso"] = Photo("espresso.jpg", "ca-phe-den-da.jpg"),
            ["chocolate nong"] = Photo("chocolate-nong.jpg", "cookie-cream.jpg"),
            ["ca cao"] = Photo("ca-cao.jpg", "cookie-cream.jpg"),
            ["tra dao cam sa"] = Photo("tra-dao-cam-sa.png"),
            ["tra vai"] = Photo("tra-vai.jpg"),
            ["tra sua tran chau"] = Photo("tra-sua-tran-chau.jpg"),
            ["tra sua matcha"] = Photo("tra-sua-matcha.jpg"),
        };

    private static readonly Dictionary<string, Lazy<Image?>> CatalogPhotos =
        new[] { "coffee-1", "fruittea-1", "fruittea-2", "iceblended-1", "milktea-1",
                "milktea-2", "puretea-1", "special-1", "yogurt-1" }
        .ToDictionary(name => $"/images/products/{name}.jpg", name => Photo($"{name}.jpg"),
            StringComparer.OrdinalIgnoreCase);

    public static Image? Find(MenuProduct product) =>
        Find(product.ProductName, product.ImageUrl);

    public static Image? Find(string name, string? imageUrl) =>
        Find(name) ??
        (imageUrl is not null && CatalogPhotos.TryGetValue(imageUrl, out var photo)
            ? photo.Value : null);

    // Ảnh dùng chung giữa thẻ, chi tiết và giỏ hàng trong suốt vòng đời ứng dụng.
    public static Image? Find(string productName) =>
        Photos.TryGetValue(SearchText.Normalize(productName), out var photo) ? photo.Value : null;

    private static Lazy<Image?> Photo(string fileName, string? fallbackFileName = null) => new(() =>
    {
        var baseDir = Path.Combine(AppContext.BaseDirectory, "Resources", "Products");
        var path = Path.Combine(baseDir, fileName);
        if (!File.Exists(path) && fallbackFileName is not null)
        {
            path = Path.Combine(baseDir, fallbackFileName);
        }

        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            using var original = Image.FromFile(path);
            return new Bitmap(original) { Tag = Path.GetFileName(path) };
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or OutOfMemoryException
            or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
        {
            System.Diagnostics.Debug.WriteLine($"Không đọc được ảnh {fileName}: {ex.Message}");
            return null;
        }
    });
}
