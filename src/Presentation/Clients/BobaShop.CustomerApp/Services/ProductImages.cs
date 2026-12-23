using BobaShop.ClientNetworkLogic.Helpers;

namespace BobaShop.CustomerApp.Services;

internal static class ProductImages
{
    private static readonly IReadOnlyDictionary<string, Lazy<Image?>> Photos =
        new Dictionary<string, Lazy<Image?>>(StringComparer.Ordinal)
        {
            ["tra sua tran chau duong den"] = Photo("tra-sua-tran-chau.jpg"),
            ["tra sua truyen thong"] = Photo("tra-sua-truyen-thong.jpg", "tra-sua-tran-chau.jpg"),
            ["hong tra sua"] = Photo("hong-tra-sua.jpg", "tra-sua-tran-chau.jpg"),
            ["tra sua matcha"] = Photo("tra-sua-matcha.jpg"),
            ["tra sua khoai mon"] = Photo("tra-sua-khoai-mon.jpg", "tra-sua-tran-chau.jpg"),
            ["tra sua thai xanh"] = Photo("tra-sua-thai-xanh.jpg", "tra-sua-matcha.jpg"),
            ["tra sua oolong nuong"] = Photo("tra-sua-oolong-nuong.jpg", "tra-sua-tran-chau.jpg"),
            ["tra sua socola"] = Photo("tra-sua-socola.jpg", "cookie-cream.jpg"),
            ["tra dao cam sa"] = Photo("tra-dao-cam-sa.png"),
            ["tra vai hoa hong"] = Photo("tra-vai.jpg"),
            ["tra dau tam"] = Photo("tra-dau-tam.jpg", "tra-dao-cam-sa.png"),
            ["tra chanh day"] = Photo("tra-chanh-day.jpg", "tra-dao-cam-sa.png"),
            ["tra xoai nhiet doi"] = Photo("tra-xoai.jpg", "tra-dao-cam-sa.png"),
            ["tra oi hong"] = Photo("tra-vai.jpg", "tra-dao-cam-sa.png"),
            ["bac xiu"] = Photo("bac-xiu.jpg"),
            ["ca phe sua da"] = Photo("ca-phe-sua-da.png"),
            ["cappuccino"] = Photo("cappuccino.png"),
            ["ca phe da xay"] = Photo("ca-phe-da-xay.jpg"),
            ["ca phe den da"] = Photo("ca-phe-den-da.jpg"),
            ["ca phe muoi"] = Photo("ca-phe-muoi.jpeg"),
            ["cold brew cam"] = Photo("cold-brew-cam.png"),
            ["cookie & cream da xay"] = Photo("cookie-cream.jpg"),
            ["matcha da xay"] = Photo("tra-sua-matcha.jpg"),
            ["socola da xay"] = Photo("socola-da-xay.jpg", "cookie-cream.jpg"),
            ["xoai da xay"] = Photo("xoai-da-xay.jpg", "tra-dao-cam-sa.png"),
            ["dau da xay"] = Photo("dau-da-xay.jpg", "tra-dao-cam-sa.png"),
            ["americano sua"] = Photo("americano-sua.jpg", "ca-phe-sua-da.png"),
            ["latte"] = Photo("latte.jpg", "cappuccino.png"),
            ["americano"] = Photo("americano.jpg", "ca-phe-den-da.jpg"),
            ["cortado"] = Photo("cortado.jpg", "ca-phe-sua-da.png"),
            ["espresso"] = Photo("espresso.jpg", "ca-phe-den-da.jpg"),
            ["chocolate nong"] = Photo("chocolate-nong.jpg", "cookie-cream.jpg"),
            ["ca cao"] = Photo("ca-cao.jpg", "cookie-cream.jpg"),
            ["tra den"] = Photo("tra-den.jpg", "tra-dao-cam-sa.png"),
            ["tra xanh nhai"] = Photo("tra-xanh-nhai.jpg", "tra-dao-cam-sa.png"),
            ["oolong"] = Photo("oolong.jpg", "tra-dao-cam-sa.png"),
            ["tra gao lut"] = Photo("tra-den.jpg", "tra-dao-cam-sa.png"),
            ["sua chua tran chau"] = Photo("sua-chua-tran-chau.jpg", "tra-sua-tran-chau.jpg"),
            ["sua chua dau"] = Photo("sua-chua-dau.jpg"),
            ["sua tuoi tran chau duong den"] = Photo("tra-sua-tran-chau.jpg"),
            ["yakult dao"] = Photo("yakult-dao.jpg", "tra-dao-cam-sa.png"),
            ["sua chua xoai"] = Photo("sua-chua-xoai.jpg", "tra-xoai.jpg"),
        };

    private static readonly Dictionary<string, Lazy<Image?>> CatalogPhotos =
        new[] { "fruittea-1", "fruittea-2", "iceblended-1", "milktea-1",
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
            return new Bitmap(original);
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or OutOfMemoryException
            or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
        {
            System.Diagnostics.Debug.WriteLine($"Không đọc được ảnh {fileName}: {ex.Message}");
            return null;
        }
    });
}
