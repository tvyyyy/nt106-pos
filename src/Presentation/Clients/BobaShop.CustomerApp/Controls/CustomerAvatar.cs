using System.Drawing.Drawing2D;
using BobaShop.ClientNetworkLogic;

namespace BobaShop.CustomerApp.Controls;

internal static class CustomerAvatar
{
    private static readonly Lazy<Bitmap>[] Pictures = Enumerable.Range(1, 6)
        .Select(i => new Lazy<Bitmap>(() =>
        {
            using var source = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", $"avatar-{i}.jpg"));
            return new Bitmap(source);
        })).ToArray();

    public static void Draw(Graphics graphics, Rectangle bounds)
    {
        // Database identity stays stable across devices and sign-ins, including existing accounts.
        int id = SessionManager.Current.UserId.GetValueOrDefault(1);
        var image = Pictures[(Math.Max(1, id) - 1) % Pictures.Length].Value;
        int side = Math.Min(image.Width, image.Height);
        var saved = graphics.Save();
        using var clip = new GraphicsPath();
        clip.AddEllipse(bounds);
        graphics.SetClip(clip, CombineMode.Intersect);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.DrawImage(image, bounds, (image.Width - side) / 2, (image.Height - side) / 2, side, side, GraphicsUnit.Pixel);
        graphics.Restore(saved);
    }
}
