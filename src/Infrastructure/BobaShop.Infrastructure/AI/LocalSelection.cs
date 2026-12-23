using BobaShop.Application.DTOs.Menu;
using static BobaShop.Infrastructure.AI.DrinkSlots;
using System.Text.RegularExpressions;

namespace BobaShop.Infrastructure.AI;

internal sealed record LocalSelection(ProductDto[] Products, ToppingDto[] Extras, bool Direct, string? Intro = null)
{
    internal static async Task<LocalSelection> SelectAsync(MenuTools tools, TasteHead? head,
        string message, ChatSessions.Session session, DrinkSlots slots, ProductDto[] menu, CancellationToken ct)
    {
        var lastIds = session.LastIds;
        var q = DrinkSlots.Normalize(message);
        bool Has(params string[] words) => words.Any(w => q.Contains($" {w} "));
        if (Has("topping","pudding","thach","tran chau trang","them tran chau","kem cheese"))
        {
            var extras = await tools.Toppings(ct);
            var exact = extras.Where(t=>Has(Clean(t.ToppingName))).ToArray();
            return new([], (exact.Length > 0 ? exact : Has("topping") ? extras : [])
                .Where(t=>!(t.Price>slots.Max || t.Price<slots.Min)).ToArray(),true);
        }

        var byId = menu.ToDictionary(p=>p.ProductID);
        var prior = lastIds.Where(byId.ContainsKey).Select(id=>byId[id]).ToArray();
        int ordinal = Has("dau tien","thu nhat","mon dau","mon 1") ? 1 :
            Has("thu hai","mon 2") ? 2 : Has("thu ba","mon 3") ? 3 : 0;
        if (ordinal > 0)
            return new(lastIds.Length >= ordinal && byId.TryGetValue(lastIds[ordinal-1],out var item) && slots.Accept(item) ? [item] : [], [], true);

        var anchor = menu.OrderByDescending(p=>p.ProductName.Length).FirstOrDefault(p=>Has(Clean(p.ProductName)));
        if (anchor == null && Has("ca phe den","ca phe sua"))
            anchor = menu.FirstOrDefault(p=>Clean(p.ProductName)==(Has("ca phe den") ? "ca phe den da" : "ca phe sua da"));
        if (anchor!=null && slots.Avoid.Any(x=>(" "+Clean(anchor.ProductName)+" ").Contains($" {x} ")))
            anchor=null;
        var available=menu.Where(slots.Accept).ToArray();
        if (slots.Similar && (anchor ?? prior.FirstOrDefault()) is {} source)
        {
            var near = await tools.Suggestions(ct,source.ProductID);
            var same = near.Concat(available).DistinctBy(p=>p.ProductID)
                .Where(p=>p.ProductID!=source.ProductID && p.CategoryID==source.CategoryID && slots.Accept(p));
            return new(same.Take(3).ToArray(), [], true,
                $"Nếu thích {source.ProductName}, bạn thử các món này nhé.");
        }
        if (anchor!=null && !Has("xay","tra sua","lam") && !slots.Similar)
            return new(slots.Accept(anchor) ? [anchor] : [], [], true);
        if (anchor!=null && slots.Accept(anchor) && Clean(anchor.ProductName).Contains(" "))
            return new([anchor],[],true);
        if (Has("ly do","mon nay","mon do","cai do") && prior.Length>0)
            return new(prior.Where(slots.Accept).Take(1).ToArray(),[],true);
        if (available.Length==0) return new([],[],true);
        if (slots.Order!=null)
        {
            var ordered=slots.Order is "high" or "max" ? available.OrderByDescending(p=>p.Price)
                : available.OrderBy(p=>p.Price);
            // Keep the extreme price tier and ties instead of filling with unrelated prices.
            int limit=slots.Order is "high" or "low" ? (int)Math.Ceiling(available.Length*.1) : 1;
            var cutoff=ordered.ElementAt(limit-1).Price;
            return new(ordered.Where(p=>slots.Order is "high" or "max" ? p.Price>=cutoff : p.Price<=cutoff)
                .Take(3).ToArray(),[],true);
        }
        if (slots.Flavor!=null)
            return new(available.OrderByDescending(p=>Clean(p.ProductName).Contains(slots.Flavor)).Take(3).ToArray(),[],true);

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

        if (slots.Min!=null || slots.Max!=null || slots.Categories.Length>0 || slots.Avoid.Length>0 || preference)
        {
            var suggested = await tools.Suggestions(ct);
            var picks = suggested.Where(available.Contains).Concat(available.OrderBy(p=>p.Price))
                .DistinctBy(p=>p.ProductID).Take(3).ToArray();
            return new(picks,[],true);
        }
        return new(available,[],false);
    }
}
