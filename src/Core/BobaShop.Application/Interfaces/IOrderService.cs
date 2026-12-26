using BobaShop.Application.DTOs.Orders;
using BobaShop.Domain.Entities;
using BobaShop.Domain.Enums;

namespace BobaShop.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateAsync(int userId, CreateOrderRequest request, CancellationToken ct);
    Task<IReadOnlyList<OrderSummaryDto>> ListAsync(int? userId, OrderStatus? status, string? search, DateTime? from, DateTime? to, CancellationToken ct);
    Task<OrderDto> GetAsync(int orderId, int? userId, CancellationToken ct);
    Task CancelAsync(int orderId, int userId, CancelOrderRequest request, CancellationToken ct);
    Task UpdateStatusAsync(int orderId, UpdateOrderStatusRequest request, CancellationToken ct);
}

public interface IOrderRepository
{
    Task<Dictionary<int, decimal>> ProductPricesAsync(int[] ids, CancellationToken ct);
    Task<Dictionary<int, decimal>> ToppingPricesAsync(int[] ids, CancellationToken ct);
    Task<bool> ActiveTableAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<OrderSummaryDto>> ListAsync(int? userId, OrderStatus? status, string? search, DateTime? from, DateTime? to, CancellationToken ct);
    Task<OrderDto?> FindAsync(int id, int? userId, CancellationToken ct);
    Task<Voucher?> FindVoucherAsync(string code, CancellationToken ct);
    Task SaveWithVoucherAsync(Order order, Voucher voucher, CancellationToken ct);
    void Add(Order order);
    Task<bool> TryUpdateStatusAsync(int orderId, OrderStatus from, OrderStatus to, string? reason, CancellationToken ct);
}

public interface IOrderNotifier
{
    Task NotifyOrderCreatedAsync(OrderDto order, CancellationToken ct);
    Task NotifyOrderStatusChangedAsync(OrderStatusChangedDto change, CancellationToken ct);
}

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct);
}
