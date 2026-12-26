using BobaShop.Application.Common.Exceptions;
using BobaShop.Application.DTOs.Orders;
using BobaShop.Application.Interfaces;
using BobaShop.Domain.Entities;
using BobaShop.Domain.Enums;

namespace BobaShop.Application.Services;

public sealed record DemoCheckout(bool Enabled);

public sealed class OrderService(IOrderRepository repository, IUnitOfWork unitOfWork, OrderPriceCalculator prices, IOrderNotifier notifier,
    DemoCheckout? demo = null) : IOrderService
{
    public async Task<OrderDto> CreateAsync(int userId, CreateOrderRequest request, CancellationToken ct)
    {
        var errors = new Dictionary<string, string[]>();
        if (request.Items is not { Length: > 0 } || request.Items.Any(x => x is null || x.ToppingIDs is null))
            throw new ValidationException(new Dictionary<string, string[]> { ["items"] = ["Danh sách món không hợp lệ."] });
        if (request.PaymentMethod != PaymentMethod.Cash &&
            !(demo?.Enabled == true && request.PaymentMethod == PaymentMethod.VNPayDemo))
            errors["paymentMethod"] = ["Phương thức thanh toán chưa được hỗ trợ."];
        if (request.OrderType == OrderType.DineIn
            ? request.TableID is not int table || !await repository.ActiveTableAsync(table, ct)
            : request.TableID.HasValue) errors["tableID"] = ["Bàn không hợp lệ cho loại đơn này."];
        var products = await repository.ProductPricesAsync(request.Items.Select(i => i.ProductID).Distinct().ToArray(), ct);
        var toppings = await repository.ToppingPricesAsync(request.Items.SelectMany(i => i.ToppingIDs).Distinct().ToArray(), ct);
        var order = new Order { UserID = userId, OrderType = request.OrderType, TableID = request.TableID, PaymentMethod = request.PaymentMethod };
        for (int index = 0; index < request.Items.Length; index++)
        {
            var item = request.Items[index];
            if (!products.TryGetValue(item.ProductID, out var price) || item.Quantity is < 1 or > CreateOrderItemRequest.MaxQuantity
                || item.ToppingIDs.Distinct().Count() != item.ToppingIDs.Length || item.ToppingIDs.Any(id => !toppings.ContainsKey(id)))
            {
                errors[$"items[{index}]"] = ["Kiểm tra món còn bán, số lượng và topping trùng hoặc hết hàng."];
                continue;
            }
            order.OrderDetails.Add(new OrderDetail { ProductID = item.ProductID, Quantity = item.Quantity, UnitPrice = prices.UnitPrice(price, item.Size),
                Size = item.Size, IceLevel = item.IceLevel, SugarLevel = item.SugarLevel, Note = item.Note,
                OrderDetailToppings = item.ToppingIDs.Select(id => new OrderDetailTopping { ToppingID = id, Price = toppings[id] }).ToList() });
        }
        if (errors.Count != 0) throw new ValidationException(errors);
        prices.UpdateTotals(order);
        Voucher? voucher = null;
        if (!string.IsNullOrWhiteSpace(request.VoucherCode))
        {
            voucher = await repository.FindVoucherAsync(request.VoucherCode.Trim().ToUpperInvariant(), ct);
            if (voucher is null || !voucher.IsActive || voucher.Quantity <= 0 ||
                voucher.ExpiryDate < DateTime.UtcNow || order.TotalAmount < voucher.MinOrderValue)
                throw new ConflictException("Mã giảm giá không còn áp dụng được cho đơn này.");
            var discount = voucher.DiscountType == DiscountType.Percent
                ? Math.Round(order.TotalAmount * voucher.DiscountValue / 100m, 0)
                : voucher.DiscountValue;
            if (voucher.MaxDiscountAmount > 0) discount = Math.Min(discount, voucher.MaxDiscountAmount);
            order.DiscountAmount = Math.Clamp(discount, 0m, order.TotalAmount);
            order.VoucherID = voucher.VoucherID;
            order.VoucherRedemptions.Add(new VoucherRedemption { VoucherID = voucher.VoucherID, UserID = userId });
            prices.UpdateTotals(order);
        }
        if (request.ExpectedTotal.HasValue && request.ExpectedTotal != order.FinalAmount)
            throw new ConflictException("Tổng tiền đã thay đổi. Vui lòng kiểm tra lại giỏ hàng.");
        if (voucher is null)
        {
            repository.Add(order);
            await unitOfWork.SaveChangesAsync(ct);
        }
        else await repository.SaveWithVoucherAsync(order, voucher, ct);
        var saved = await GetAsync(order.OrderID, userId, ct);
        await notifier.NotifyOrderCreatedAsync(saved, ct);
        return saved;
    }

    public Task<IReadOnlyList<OrderSummaryDto>> ListAsync(int? userId, OrderStatus? status, string? search, DateTime? from, DateTime? to, CancellationToken ct) =>
        repository.ListAsync(userId, status, search, from, to, ct);
    public async Task<OrderDto> GetAsync(int orderId, int? userId, CancellationToken ct) =>
        await repository.FindAsync(orderId, userId, ct) ?? throw new NotFoundException("Không tìm thấy đơn hàng.");
    public Task CancelAsync(int orderId, int userId, CancelOrderRequest request, CancellationToken ct) =>
        ChangeAsync(orderId, userId, OrderStatus.Cancelled, request.Reason, ct);
    public Task UpdateStatusAsync(int orderId, UpdateOrderStatusRequest request, CancellationToken ct) =>
        ChangeAsync(orderId, null, request.Status, request.Reason, ct);

    private async Task ChangeAsync(int id, int? userId, OrderStatus next, string? reason, CancellationToken ct)
    {
        var order = await GetAsync(id, userId, ct);
        var allowed = (order.Status, next) switch
        {
            (OrderStatus.Pending, OrderStatus.Cancelled) => true,
            (OrderStatus.Pending, OrderStatus.Preparing) => !userId.HasValue,
            (OrderStatus.Preparing, OrderStatus.Completed or OrderStatus.Cancelled) => !userId.HasValue,
            _ => false
        };
        if (!allowed || !await repository.TryUpdateStatusAsync(id, order.Status, next, reason, ct))
            throw new ConflictException("Trạng thái đơn đã thay đổi hoặc không cho phép thao tác này.");
        await notifier.NotifyOrderStatusChangedAsync(new(id, order.UserID, order.Status, next, reason, DateTime.UtcNow), ct);
    }
}
