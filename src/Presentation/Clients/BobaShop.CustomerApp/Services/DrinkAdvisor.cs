using System.Text.RegularExpressions;
using BobaShop.ClientNetworkLogic.Helpers;

namespace BobaShop.CustomerApp.Services;

// Parse preferences locally. Only product IDs go to the two-model ALS endpoint.
internal sealed class DrinkAdvisor(IMenuService service)
{
    public IReadOnlyDictionary<int, string> Categories { get; set; } = new Dictionary<int, string>();
    private int? _source;
    private string _filter = "";
    private decimal _limit = decimal.MaxValue;
    private readonly HashSet<int> _seen = [];

    private static string Clean(string text) =>
        Regex.Replace(SearchText.Normalize(text), "[^a-z0-9]+", " ").Trim();

    public async Task<string> ReplyAsync(string message, MenuProduct[] menu, CancellationToken ct)
    {
        if (menu.Length == 0) return "Thực đơn chưa tải xong. Bạn thử lại nhé.";
        var q = " " + Clean(message.Replace(".000", "000").Replace(",000", "000")) + " ";
        bool Has(params string[] words) => words.Any(x => q.Contains($" {x} "));
        if (Has("di ung", "khong sua", "khong co sua", "khong caffeine", "khong cafein"))
            return "Mình chưa có bảng thành phần đầy đủ. Bạn hỏi nhân viên trước khi chọn món nhé.";
        var budget = Regex.Match(q, @"\b([0-9]{4,6}|[0-9]{1,3}(?= *(?:k|nghin|ngan)\b))");
        decimal limit = decimal.MaxValue;
        if (budget.Success)
        {
            limit = decimal.Parse(budget.Groups[1].Value);
            if (limit < 1000) limit *= 1000;
            if (Has("duoi", "nho hon", "it hon")) limit--;
        }

        var anchor = menu.OrderByDescending(p => p.ProductName.Length)
            .FirstOrDefault(p => Has(Clean(p.ProductName)));
        bool similar = Has("giong", "tuong tu", "thay cho", "thich", "gan giong", "khac");
        if (anchor != null && !similar && !budget.Success)
        {
            _source = anchor.ProductId;
            _filter = "";
            _limit = decimal.MaxValue;
            _seen.Clear();
            return Format(anchor) + "\nBạn muốn thử món tương tự không?";
        }

        string filter = Categories.Values.Select(Clean).OrderByDescending(x => x.Length)
            .FirstOrDefault(x => Has(x)) ?? "";
        if (Has("cafe", "ca phe", "coffee", "caphe")) filter = "ca phe";
        if (Has("trai cay", "hoa qua")) filter = "tra trai cay";
        foreach (var word in new[]{"matcha","tran chau","khoai mon","dao","xoai","vai","dau","socola","sua chua"})
            if (Has(word)) { filter = word; break; }
        if (filter == "" && Has("tra")) filter = "tra";
        if (anchor != null && similar) filter = "";
        if (anchor != null && !similar) filter = Clean(anchor.ProductName);
        bool more = Has("khac", "them", "nua", "tiep", "doi mon");
        bool cheaper = Has("re hon");
        bool follow = anchor == null && filter == "" &&
            (more || cheaper || similar || budget.Success || Has("co", "ok", "duoc", "uh", "it ngot"));
        int? source = similar && anchor != null ? anchor.ProductId : follow ? _source : null;
        if (follow)
        {
            filter = _filter;
            if (!budget.Success) limit = _limit;
        }
        if (cheaper)
        {
            decimal previous = menu.Where(p => _seen.Contains(p.ProductId) || p.ProductId == source)
                .Select(p => p.Price).DefaultIfEmpty(decimal.MaxValue).Min();
            limit = Math.Min(limit, previous - 1);
        }

        string taste = Has("beo", "ngay") ? "beo" : Has("dang") ? "dang" :
            Has("chua") && !Has("sua chua") ? "chua" : Has("dam", "dam da") ? "dam" :
            Has("mat", "giai khat", "thanh") ? "thanh|mat|chua" : "";
        bool lessSugar = Has("it ngot", "it duong", "khong ngot", "khong duong");
        if (source == null && filter == "" && taste == "" && !budget.Success && !lessSugar &&
            !Has("goi y","tu van","nen uong","thu gi","uong gi","mon nao","mon gi","ngon","re","bat ky","menu","thuc don","hom nay") && !more && !cheaper)
            return "Bạn thích cà phê, trà sữa hay trà trái cây? Mình có thể chọn theo giá, ví dụ “trà sữa dưới 40k”.";

        bool Fits(MenuProduct p)
        {
            if (p.ProductId == source || p.Price > limit || (more && _seen.Contains(p.ProductId))) return false;
            string name = Clean(p.ProductName);
            string category = Clean(Categories.GetValueOrDefault(p.CategoryId, ""));
            return filter == "" || category == filter || name.Contains(filter);
        }
        var candidates = menu.Where(Fits).ToArray();
        if (candidates.Length == 0)
            return "Mình chưa tìm thấy món phù hợp. Bạn thử đổi loại đồ uống hoặc tăng ngân sách nhé.";
        var ranking = await service.GetRankedIdsAsync(source, ct);
        var byId = candidates.ToDictionary(p => p.ProductId);
        var ranked = ranking.Where(byId.ContainsKey).Select(id => byId[id]).ToArray();
        IEnumerable<MenuProduct> pool = source != null && ranked.Length > 0 ? ranked :
            ranked.Concat(candidates.Except(ranked).OrderBy(p => p.Price));
        if (taste != "")
            pool = pool.OrderByDescending(p => Regex.IsMatch(Clean(p.Description ?? ""), @"\b(" + taste + @")\b"));
        if (Has("re nhat", "gia re", "tiet kiem")) pool = pool.OrderBy(p => p.Price);
        var picks = pool.Take(3).ToArray();
        var reference = menu.FirstOrDefault(p => p.ProductId == source);
        var intro = reference == null ? "Mình gợi ý:" :
            ranked.Length == 0 ? "Chưa có món tương tự phù hợp. Bạn có thể thử:" :
            $"Nếu thích {reference.ProductName}, bạn thử:";
        if (lessSugar) intro += "\nBạn có thể chọn mức đường 0% hoặc 50% khi đặt.";
        if (!more) _seen.Clear();
        foreach (var p in picks) _seen.Add(p.ProductId);
        _source = source;
        _filter = filter;
        _limit = limit;
        return intro + "\n" + string.Join("\n\n", picks.Select(Format));
    }

    private static string Format(MenuProduct p) =>
        $"{p.ProductName} · {p.Price.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN"))} đ\n{p.Description}".Trim();
}
