using BobaShop.Application.Common.Exceptions;
using BobaShop.Application.Manager;
using BobaShop.Domain.Entities;
using BobaShop.Domain.Enums;
using BobaShop.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BobaShop.Persistence.Repositories;

public sealed class ManagerRepository(ApplicationDbContext db) : IManagerRepository
{
    private static ConflictException Duplicate() => new("Tên đã tồn tại.");
    private static NotFoundException Missing() => new("Không tìm thấy dữ liệu.");
    private static ConflictException InUse() => new("Món đã có trong đơn hàng. Hãy chuyển sang ngừng bán.");

    private async Task SaveAsync(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw Duplicate();
        }
    }

    public Task<List<MenuRow>> MenuAsync(bool topping, CancellationToken ct) => topping
        ? db.Toppings.OrderBy(t => t.ToppingID)
            .Select(t => new MenuRow(t.ToppingID, t.ToppingName, "Topping", t.Price, "", t.IsAvailable, null)).ToListAsync(ct)
        : db.Products.OrderBy(p => p.ProductID)
            .Select(p => new MenuRow(p.ProductID, p.ProductName, p.Category.CategoryName, p.Price,
                p.Description ?? "", p.IsAvailable, p.ImageURL)).ToListAsync(ct);

    public Task<int?> CategoryAsync(string? name, CancellationToken ct) =>
        db.Categories.Where(c => c.CategoryName == name).Select(c => (int?)c.CategoryID).FirstOrDefaultAsync(ct);

    public async Task SaveMenuAsync(bool topping, int? id, MenuInput input, int? categoryId, CancellationToken ct)
    {
        // The existing product index is scoped to a category. Serialize name checks across categories.
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(1065227)", ct);
        if (topping)
        {
            if (await db.Toppings.AnyAsync(t => t.ToppingID != id && t.ToppingName.ToLower() == input.Name.ToLower(), ct))
                throw Duplicate();
            var item = id.HasValue ? await db.Toppings.FindAsync([id.Value], ct) ?? throw Missing()
                : db.Toppings.Add(new Topping()).Entity;
            item.ToppingName = input.Name;
            item.Price = input.BasePrice;
            item.IsAvailable = input.IsAvailable;
        }
        else
        {
            if (await db.Products.AnyAsync(p => p.ProductID != id && p.ProductName.ToLower() == input.Name.ToLower(), ct))
                throw Duplicate();
            var item = id.HasValue ? await db.Products.FindAsync([id.Value], ct) ?? throw Missing()
                : db.Products.Add(new Product()).Entity;
            item.ProductName = input.Name;
            item.Price = input.BasePrice;
            item.CategoryID = categoryId!.Value;
            item.Description = input.Description;
            item.IsAvailable = input.IsAvailable;
        }
        await SaveAsync(ct);
        await transaction.CommitAsync(ct);
    }

    public async Task DeleteMenuAsync(bool topping, int id, CancellationToken ct)
    {
        try
        {
            var count = topping
                ? await db.Toppings.Where(t => t.ToppingID == id).ExecuteDeleteAsync(ct)
                : await db.Products.Where(p => p.ProductID == id).ExecuteDeleteAsync(ct);
            if (count == 0) throw Missing();
        }
        catch (PostgresException error) when (error.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            throw InUse();
        }
    }

    private IQueryable<Order> ActiveOrders => db.Orders.Where(o => o.OrderType == OrderType.DineIn &&
        (o.Status == OrderStatus.Pending || o.Status == OrderStatus.Preparing));

    public Task<List<TableState>> TablesAsync(CancellationToken ct) =>
        (from table in db.DiningTables.AsNoTracking()
         where table.IsActive
         from order in ActiveOrders.Where(o => o.TableID == table.TableID)
             .OrderByDescending(o => o.OrderID).Take(1).DefaultIfEmpty()
         orderby table.TableID
         select new TableState(table, (int?)order.OrderID, order.User.FullName)).ToListAsync(ct);

    public async Task SaveTableAsync(int? id, TableInput input, CancellationToken ct)
    {
        var table = id.HasValue
            ? await db.DiningTables.SingleOrDefaultAsync(t => t.TableID == id && t.IsActive, ct) ?? throw Missing()
            : db.DiningTables.Add(new DiningTable()).Entity;
        table.TableNumber = input.TableName;
        table.Area = input.Area;
        table.Capacity = input.Capacity;
        table.Note = input.Note;
        table.IsReserved = input.Status == "Reserved";
        await SaveAsync(ct);
    }

    public async Task DeleteTableAsync(int id, CancellationToken ct)
    {
        var active = ActiveOrders;
        var table = db.DiningTables.Where(t => t.TableID == id && t.IsActive);
        if (await table.Where(t => !active.Any(o => o.TableID == t.TableID))
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.IsActive, false), ct) == 1) return;
        if (!await table.AnyAsync(ct)) throw Missing();
        throw new ConflictException("Bàn đang có đơn, không thể xóa.");
    }

    public Task<List<DailyRevenueRow>> DaysAsync(DateTime start, DateTime end, CancellationToken ct) =>
        db.Orders.Where(o => o.CreatedAt >= start && o.CreatedAt < end &&
                (o.Status == OrderStatus.Completed || o.Status == OrderStatus.Cancelled))
            .GroupBy(o => o.CreatedAt.AddHours(7).Date)
            .Select(g => new DailyRevenueRow(g.Key, g.Count(o => o.Status == OrderStatus.Completed),
                g.Count(o => o.Status == OrderStatus.Cancelled),
                g.Sum(o => o.Status == OrderStatus.Completed ? o.TotalAmount : 0),
                g.Sum(o => o.Status == OrderStatus.Completed ? o.DiscountAmount : 0),
                g.Sum(o => o.Status == OrderStatus.Completed ? o.FinalAmount : 0))).ToListAsync(ct);

    public async Task<List<TopProductRow>> TopAsync(DateTime start, DateTime end, CancellationToken ct)
    {
        var rows = await db.OrderDetails.Where(d => d.Order.Status == OrderStatus.Completed &&
                d.Order.CreatedAt >= start && d.Order.CreatedAt < end)
            .GroupBy(d => new { d.ProductID, d.Product.ProductName })
            .Select(g => new
            {
                g.Key.ProductID, g.Key.ProductName, Quantity = g.Sum(d => d.Quantity),
                Revenue = g.Sum(d => d.Quantity * (d.UnitPrice + d.OrderDetailToppings.Sum(t => t.Price)))
            })
            .OrderByDescending(x => x.Quantity).ThenBy(x => x.ProductID).Take(10).ToListAsync(ct);
        return rows.Select((x, i) => new TopProductRow(i + 1, x.ProductName, x.Quantity, x.Revenue)).ToList();
    }
}
