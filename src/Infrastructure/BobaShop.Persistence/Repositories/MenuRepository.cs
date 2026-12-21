using System.Linq.Expressions;
using BobaShop.Application.DTOs.Menu;
using BobaShop.Application.Interfaces;
using BobaShop.Domain.Entities;
using BobaShop.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BobaShop.Persistence.Repositories;

public sealed class MenuRepository(ApplicationDbContext db) : IMenuRepository
{
    private static readonly Expression<Func<Product, ProductDto>> Project = p =>
        new ProductDto(p.ProductID, p.CategoryID, p.Category.CategoryName, p.ProductName, p.Price, p.ImageURL, p.IsAvailable, p.CreatedAt, p.Description);

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken ct) =>
        await db.Categories.AsNoTracking().OrderBy(c => c.CategoryName).ThenBy(c => c.CategoryID)
            .Select(c => new CategoryDto(c.CategoryID, c.CategoryName)).ToListAsync(ct);

    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(ProductQuery query, CancellationToken ct)
    {
        var products = db.Products.AsNoTracking().Where(p => p.IsAvailable);
        if (query.CategoryID.HasValue) products = products.Where(p => p.CategoryID == query.CategoryID);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
            products = products.Where(p => EF.Functions.ILike(p.ProductName, "%" + term + "%", @"\"));
        }
        return await products.OrderBy(p => p.Category.CategoryName).ThenBy(p => p.ProductName).ThenBy(p => p.ProductID)
            .Select(Project).ToListAsync(ct);
    }

    public Task<ProductDto?> FindProductAsync(int id, CancellationToken ct) =>
        db.Products.AsNoTracking().Where(p => p.ProductID == id && p.IsAvailable).Select(Project).SingleOrDefaultAsync(ct);

    public async Task<IReadOnlyList<ToppingDto>> GetToppingsAsync(CancellationToken ct) =>
        await db.Toppings.AsNoTracking().Where(t => t.IsAvailable).OrderBy(t => t.ToppingName)
            .Select(t => new ToppingDto(t.ToppingID, t.ToppingName, t.Price)).ToListAsync(ct);

    public async Task<IReadOnlyList<DiningTableDto>> GetTablesAsync(CancellationToken ct) =>
        await db.DiningTables.AsNoTracking().Where(t => t.IsActive).OrderBy(t => t.TableNumber)
            .Select(t => new DiningTableDto(t.TableID, t.TableNumber, t.Capacity)).ToListAsync(ct);
}
