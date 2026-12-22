using BobaShop.Application.DTOs.Menu;
using System.Text;
using System.Text.RegularExpressions;

namespace BobaShop.Infrastructure.AI;

internal sealed record LocalSelection(ProductDto[] Products, ToppingDto[] Extras, bool Direct, string? Intro = null)
{
    private static string Fold(string text) =>
        Regex.Replace(text.Normalize(NormalizationForm.FormD).ToLowerInvariant(),@"\p{Mn}","").Replace('đ','d');

    private static string Clean(string s) => Regex.Replace(Fold(s), @"[^a-z0-9]+", " ").Trim();

    public static async Task<LocalSelection> SelectAsync(MenuTools tools, TasteHead? head,
        string message, ChatSessions.Session session, CancellationToken ct)
    {
        var lastIds = session.LastIds;
        var q = " " + Clean(message.Replace(".000","000").Replace(",000","000")) + " ";
        q = q.Replace(" cf "," ca phe ").Replace(" cafe "," ca phe ").Replace(" tsua "," tra sua ")
             .Replace(" ts "," tra sua ").Replace(" hnay "," hom nay ").Replace(" uong j "," uong gi ");
        bool Has(params string[] words) => words.Any(w => q.Contains($" {w} "));
        var amount = Regex.Match(q,@"\b(\d{4,6}|\d{1,3}(?= *(k|nghin|ngan)\b))");
        decimal max = decimal.MaxValue;
        if (amount.Success)
        {
            max = int.Parse(amount.Value);
            if (max < 1000) max *= 1000;
            if (Has("duoi","it hon","nho hon")) max--;
        }

        if (amount.Success) session.Budget = max;
        else if (Has("doi","chuyen","re hon","thay vi","mon khac","them nua")) max = session.Budget ?? max;
        else session.Budget = null;

        if (Has("topping","pudding","thach","tran chau trang","them tran chau","kem cheese"))
        {
            var extras = await tools.Toppings(ct);
            var exact = extras.Where(t=>Has(Clean(t.ToppingName))).ToArray();
            return new([], (exact.Length > 0 ? exact : Has("topping") ? extras : [])
                .Where(t=>t.Price<=max).ToArray(), true);
        }

        var menu = await tools.Search(ct);
        var byId = menu.ToDictionary(p=>p.ProductID);
        var prior = lastIds.Where(byId.ContainsKey).Select(id=>byId[id]).ToArray();
        int ordinal = Has("dau tien","thu nhat","mon dau","mon 1") ? 1 :
            Has("thu hai","mon 2") ? 2 : Has("thu ba","mon 3") ? 3 : 0;
        if (ordinal > 0)
            return new(lastIds.Length >= ordinal && byId.TryGetValue(lastIds[ordinal-1],out var item) ? [item] : [], [], true);

        var anchor = menu.OrderByDescending(p=>p.ProductName.Length).FirstOrDefault(p=>Has(Clean(p.ProductName)));
        if (anchor == null && Has("ca phe den","ca phe sua"))
            anchor = menu.FirstOrDefault(p=>Clean(p.ProductName)==(Has("ca phe den") ? "ca phe den da" : "ca phe sua da"));
        bool similar = Has("giong","tuong tu","thay the","thu gi khac","mon khac");
        if (anchor != null && !similar)
            return new(anchor.Price<=max ? [anchor] : [], [], true);
        if (similar && (anchor ?? prior.FirstOrDefault()) is {} source)
        {
            var near = await tools.Suggestions(ct,source.ProductID);
            var same = near.Where(p=>p.CategoryID==source.CategoryID && p.Price<=max).Take(3).ToArray();
            return new(same.Length>0 ? same : near.Where(p=>p.Price<=max).Take(3).ToArray(), [], true,
                $"Nếu thích {source.ProductName}, bạn thử các món này nhé.");
        }

        var group = menu.OrderByDescending(p=>p.CategoryName.Length).FirstOrDefault(p=>Has(Clean(p.CategoryName)));
        bool tea = group==null && Has("tra");
        bool cheaper = Has("re hon","gia thap hon","it tien hon");
        bool change = Has("doi","chuyen","thay vi");
        if (!change && group==null && !tea && prior.Length>0 && (cheaper || amount.Success))
            group = prior[0];
        string? comparison = null;
        if (cheaper && prior.Length>0)
        {
            var floor = prior.Min(p=>p.Price);
            // If the previous set included the cheapest item, offer unseen alternatives below the high end.
            bool lower = menu.Any(p=>p.Price<floor && (group==null || group.CategoryID==p.CategoryID));
            max = Math.Min(max,(lower ? floor : prior.Max(p=>p.Price))-1);
            if (!lower && prior.Length>1)
            {
                var cheapest = prior.MinBy(p=>p.Price)!;
                var highest = prior.MaxBy(p=>p.Price)!;
                comparison = $"{cheapest.ProductName} đã có giá thấp nhất trong nhóm. Các món sau rẻ hơn {highest.ProductName}:";
            }
        }
        var available = menu.Where(p=>p.Price<=max && (group==null || p.CategoryID==group.CategoryID)
            && (!tea || Clean(p.CategoryName).StartsWith("tra "))).ToArray();
        if (cheaper && available.Any(p=>!lastIds.Contains(p.ProductID)))
            available = available.Where(p=>!lastIds.Contains(p.ProductID)).ToArray();
        if (available.Length==0) return new([],[],true);
        if (Has("re nhat","thap nhat","it tien nhat"))
            return new(available.Where(p=>p.Price==available.Min(x=>x.Price)).ToArray(),[],true,"Mức giá thấp nhất hiện có:");

        bool preference = Has("thom","thanh","mat","chua","ngot","beo","dam","bui","dang","hoa","giai nhiet",
            "giai khat","khat","nong qua","nang","vi","ngay","ngay beo","mui","trai cay","hoa qua");
        if (preference)
        {
            var intent = head == null ? null : await head.PredictAsync(message,ct);
            var terms = Regex.Matches(q,@"\b(thom|thanh|chua|ngot|beo|mat|dam|bui|hoa|dang|lanh)\b")
                .Select(m=>m.Value).Distinct().ToArray();
            var semantic = await tools.Search(ct,message);
            var ranked = semantic.Concat(available).Where(p=>available.Contains(p)).DistinctBy(p=>p.ProductID)
                .Select(p=>
                {
                    string desc = " "+Clean(p.Description??"")+" ";
                    string name = Clean(p.ProductName);
                    bool fruit = Regex.IsMatch(name,@"\b(xoai|dau|dao|vai|oi|chanh|cam)\b");
                    bool cool = !name.Contains("nong") && (fruit || desc.Contains(" mat ") || name.Contains("da xay"));
                    // Specific aromas carry more information than broad adjectives like "thơm".
                    int score = terms.Where(w => desc.Contains($" {w} ") || (" "+name+" ").Contains($" {w} "))
                        .Sum(w => w switch { "hoa" when !Has("hoa qua") => 9, "bui" => 7, "thom" => 1, _ => 3 });
                    if (Has("hoa qua","trai cay") && fruit) score += 5;
                    if (Has("beo") && desc.Contains(" sua ")) score++;
                    if (Has("nong qua","khat","giai nhiet","giai khat") && cool) score += 5;
                    bool fit = intent switch
                    {
                        "floral" => desc.Contains(" hoa ") || name.Contains("nhai"),
                        "fresh" => cool,
                        "fruit" => fruit,
                        "creamy" => desc.Contains(" beo ") || desc.Contains(" bui "),
                        "tart" => desc.Contains(" chua "),
                        "bold" => desc.Contains(" dam ") || desc.Contains(" dang "),
                        _ => false
                    };
                    return (Item:p,Score:score+(fit?2:0));
                }).OrderByDescending(x=>x.Score).ToArray();
            if (ranked[0].Score>0)
                return new(ranked.Where(x=>x.Score==ranked[0].Score).Take(3).Select(x=>x.Item).ToArray(),[],true);
        }

        if (amount.Success || cheaper || group!=null || tea || Has("goi y","tu van","uong gi"))
        {
            var suggested = await tools.Suggestions(ct);
            var picks = suggested.Where(available.Contains).Concat(available.OrderBy(p=>p.Price))
                .DistinctBy(p=>p.ProductID).Take(3).ToArray();
            return new(picks,[],true,comparison);
        }
        return new(available,[],false);
    }
}
