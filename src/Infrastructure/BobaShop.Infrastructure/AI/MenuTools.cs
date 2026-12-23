using Microsoft.Extensions.AI;
using BobaShop.Application.Interfaces;
using BobaShop.Application.DTOs.Menu;
using BobaShop.Application.Recommendations;

namespace BobaShop.Infrastructure.AI;

public sealed class MenuTools(IMenuService menu, IRecommendationService recommendations, MenuIndex index)
{
    internal DrinkSlots? Constraints { get; set; }
    public Dictionary<int,ProductDto> Products { get; } = [];
    public Dictionary<int,ToppingDto> Extras { get; } = [];

    public IList<AITool> Functions() =>
    [
        AIFunctionFactory.Create(Search, "search_menu", "List live drinks. Use keyword for taste or name, categoryId and maxPrice in VND optional."),
        AIFunctionFactory.Create(Product, "get_product", "Read one available drink by productId."),
        AIFunctionFactory.Create(Toppings, "get_toppings", "List available toppings and prices."),
        AIFunctionFactory.Create(Suggestions, "get_suggestions", "ALS recommendations. Pass productId for similar drinks or omit it for general suggestions.")
    ];

    private ProductDto[] Remember(IEnumerable<ProductDto> items)
    {
        var valid = items.Where(x=>x.IsAvailable && Constraints?.Accept(x)!=false).ToArray();
        foreach(var p in valid) Products[p.ProductID] = p;
        return valid;
    }

    public async Task<ProductDto[]> Search(CancellationToken ct, string? keyword=null, int? categoryId=null, int? maxPrice=null)
    {
        var items = (await menu.GetProductsAsync(new ProductQuery(),ct)).Where(p=>p.IsAvailable).ToArray();
        IEnumerable<ProductDto> ranked = items;
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var exact = items.Where(p=>p.ProductName.Contains(keyword,StringComparison.OrdinalIgnoreCase)).ToArray();
            ranked = exact.Length > 0 ? exact : await index.RankAsync(items,keyword,ct);
        }
        return Remember(ranked.Where(p=>Constraints?.Accept(p)!=false && (categoryId==null || p.CategoryID==categoryId)
            && (maxPrice==null || p.Price<=maxPrice)).Take(string.IsNullOrWhiteSpace(keyword)?50:10));
    }

    public async Task<ProductDto[]> Product(int productId, CancellationToken ct) =>
        Remember((await menu.GetProductsAsync(new ProductQuery(),ct)).Where(p=>p.ProductID==productId));

    public async Task<ToppingDto[]> Toppings(CancellationToken ct)
    {
        var items = await menu.GetToppingsAsync(ct);
        foreach(var t in items) Extras[t.ToppingID] = t;
        return items.ToArray();
    }

    internal async Task<ProductDto[]> Popular(CancellationToken ct)
    {
        var ranked = await recommendations.GetPopularAsync(topN: 20, cancellationToken: ct);
        return Remember(ranked.Where(x => Products.ContainsKey(x.ProductID)).Select(x => Products[x.ProductID]).ToArray());
    }

    public async Task<ProductDto[]> Suggestions(CancellationToken ct, int? productId=null)
    {
        var live = (await menu.GetProductsAsync(new ProductQuery(),ct)).Where(p=>p.IsAvailable).ToDictionary(p=>p.ProductID);
        if (productId.HasValue && !live.ContainsKey(productId.Value)) return [];
        using var elapsed = ChatMetrics.Measure("als","ALS");
        var ids = (await recommendations.GetSuggestionsAsync(productId,8,ct)).Select(x=>x.ProductID);
        return Remember(ids.Where(live.ContainsKey).Select(id=>live[id]));
    }
}
