using BobaShop.Domain.Enums;

namespace BobaShop.Application.DTOs.Orders;

public sealed record OrderDetailToppingDto(int ToppingID, string ToppingName, decimal Price);
public sealed record OrderDetailDto(int ProductID, string ProductName, decimal UnitPrice, int Quantity,
    DrinkSize Size, SugarLevel SugarLevel, IceLevel IceLevel, string? Note, IReadOnlyList<OrderDetailToppingDto> Toppings);
public record OrderSummaryDto(int OrderID, int UserID, OrderStatus Status, decimal FinalAmount, DateTime CreatedAt);
public sealed record OrderDto(int OrderID, int UserID, OrderStatus Status, decimal FinalAmount, DateTime CreatedAt,
    OrderType OrderType, int? TableID, PaymentMethod PaymentMethod, PaymentStatus PaymentStatus,
    decimal TotalAmount, decimal DiscountAmount, IReadOnlyList<OrderDetailDto> Items, string? CancelReason = null)
    : OrderSummaryDto(OrderID, UserID, Status, FinalAmount, CreatedAt);
public sealed record OrderStatusChangedDto(int OrderID, int UserID, OrderStatus OldStatus, OrderStatus NewStatus,
    string? Reason, DateTime ChangedAtUtc);
