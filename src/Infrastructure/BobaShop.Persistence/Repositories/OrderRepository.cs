using BobaShop.Application.DTOs.Orders;
using BobaShop.Application.Interfaces;
using BobaShop.Domain.Entities;
using BobaShop.Domain.Enums;
using BobaShop.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BobaShop.Persistence.Repositories;

public sealed class OrderRepository(ApplicationDbContext db) : IOrderRepository
{
    public Task<Voucher?> FindVoucherAsync(string code, CancellationToken ct) =>
        db.Vouchers.AsNoTracking().FirstOrDefaultAsync(v => v.Code.ToUpper() == code, ct);

    public async Task SaveWithVoucherAsync(Order order, Voucher voucher, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var reserved = await db.Vouchers.Where(v => v.VoucherID == voucher.VoucherID && v.IsActive &&
                v.Quantity > 0 && v.ExpiryDate >= DateTime.UtcNow && v.DiscountValue == voucher.DiscountValue &&
                v.DiscountType == voucher.DiscountType && v.MaxDiscountAmount == voucher.MaxDiscountAmount &&
                v.MinOrderValue <= order.TotalAmount && v.Code == voucher.Code)
            .ExecuteUpdateAsync(update => update.SetProperty(v => v.Quantity, v => v.Quantity - 1), ct);
        if (reserved != 1)
            throw new BobaShop.Application.Common.Exceptions.ConflictException("Mã giảm giá đã thay đổi hoặc hết lượt.");
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    public void Add(Order order) => db.Orders.Add(order);
    public Task<Dictionary<int, decimal>> ProductPricesAsync(int[] ids, CancellationToken ct) =>
        db.Products.AsNoTracking().Where(x => ids.Contains(x.ProductID) && x.IsAvailable).ToDictionaryAsync(x => x.ProductID, x => x.Price, ct);
    public Task<Dictionary<int, decimal>> ToppingPricesAsync(int[] ids, CancellationToken ct) =>
        db.Toppings.AsNoTracking().Where(x => ids.Contains(x.ToppingID) && x.IsAvailable).ToDictionaryAsync(x => x.ToppingID, x => x.Price, ct);
    public Task<bool> ActiveTableAsync(int id, CancellationToken ct) =>
        db.DiningTables.AnyAsync(x => x.TableID == id && x.IsActive, ct);
    public async Task<bool> TryUpdateStatusAsync(int orderId, OrderStatus from, OrderStatus to, string? reason, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var current = db.Orders.Where(o => o.OrderID == orderId && o.Status == from);
        // The conditional UPDATE locks the row until commit. Only its winner may refund.
        var changed = await current.ExecuteUpdateAsync(set =>
        {
            set.SetProperty(o => o.Status, to);
            if (to == OrderStatus.Cancelled)
                set.SetProperty(o => o.CancelReason, reason);
            if (to == OrderStatus.Completed)
            {
                set.SetProperty(o => o.PaymentStatus, o => o.PaymentMethod == PaymentMethod.Cash
                    ? PaymentStatus.Paid : o.PaymentStatus);
                set.SetProperty(o => o.PaidAt, o => o.PaymentMethod == PaymentMethod.Cash
                    ? o.PaidAt ?? DateTime.UtcNow : o.PaidAt);
            }
        }, ct);
        if (changed != 1) return false;

        if (to == OrderStatus.Cancelled)
        {
            var redemptions = db.VoucherRedemptions.Where(r => r.OrderID == orderId);
            await db.Vouchers.Where(v => redemptions.Any(r => r.VoucherID == v.VoucherID))
                .ExecuteUpdateAsync(set => set.SetProperty(v => v.Quantity, v => v.Quantity + 1), ct);
            await redemptions.ExecuteDeleteAsync(ct);
        }
        await transaction.CommitAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<OrderSummaryDto>> ListAsync(int? userId, OrderStatus? status, string? search, DateTime? from, DateTime? to, CancellationToken ct)
    {
        var query = db.Orders.AsNoTracking();
        if (userId.HasValue) query = query.Where(o => o.UserID == userId);
        if (status.HasValue) query = query.Where(o => o.Status == status);
        if (from.HasValue) query = query.Where(o => o.CreatedAt >= from.Value.ToUniversalTime());
        if (to.HasValue) query = query.Where(o => o.CreatedAt <= to.Value.ToUniversalTime());
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = "%" + search.Trim().Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_") + "%";
            int.TryParse(search.Trim(), out int orderId);
            query = query.Where(o => o.OrderID == orderId || EF.Functions.ILike(o.User.FullName, pattern, @"\") || EF.Functions.ILike(o.User.Phone, pattern, @"\"));
        }
        return await query.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.OrderID)
            .Select(o => new OrderSummaryDto(o.OrderID, o.UserID, o.Status, o.FinalAmount, o.CreatedAt)).ToListAsync(ct);
    }

    public Task<OrderDto?> FindAsync(int id, int? userId, CancellationToken ct) =>
        db.Orders.AsNoTracking().Where(o => o.OrderID == id && (!userId.HasValue || o.UserID == userId))
            .Select(o => new OrderDto(o.OrderID, o.UserID, o.Status, o.FinalAmount, o.CreatedAt, o.OrderType, o.TableID, o.PaymentMethod,
                o.PaymentStatus, o.TotalAmount, o.DiscountAmount, o.OrderDetails.OrderBy(d => d.OrderDetailID).Select(d =>
                    new OrderDetailDto(d.ProductID, d.Product.ProductName, d.UnitPrice, d.Quantity, d.Size, d.SugarLevel, d.IceLevel, d.Note,
                        d.OrderDetailToppings.OrderBy(t => t.ID).Select(t => new OrderDetailToppingDto(t.ToppingID, t.Topping.ToppingName, t.Price)).ToList())).ToList(), o.CancelReason))
            .SingleOrDefaultAsync(ct);
}
