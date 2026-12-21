using System.ComponentModel.DataAnnotations;
using BobaShop.Domain.Constants;
using BobaShop.Domain.Enums;

namespace BobaShop.Application.DTOs.Orders;

public sealed class CreateOrderRequest
{
    public required OrderType OrderType { get; init; }
    public required PaymentMethod PaymentMethod { get; init; }
    [StringLength(100)]
    public string? VoucherCode { get; init; }
    public decimal? ExpectedTotal { get; init; }
    public int? TableID { get; init; }
    [Required, MinLength(1)]
    public required CreateOrderItemRequest[] Items { get; init; }
}

public sealed class CreateOrderItemRequest
{
    public const int MaxQuantity = 99;
    [Range(1, int.MaxValue)]
    public required int ProductID { get; init; }
    [Range(1, MaxQuantity)]
    public required int Quantity { get; init; }
    public required DrinkSize Size { get; init; }
    public required SugarLevel SugarLevel { get; init; }
    public required IceLevel IceLevel { get; init; }
    [StringLength(DbConstraints.NoteMaxLength)]
    public string? Note { get; init; }
    [Required]
    public int[] ToppingIDs { get; init; } = [];
}

public class CancelOrderRequest
{
    [StringLength(DbConstraints.NoteMaxLength)]
    public string? Reason { get; init; }
}

public sealed class UpdateOrderStatusRequest : CancelOrderRequest
{
    public required OrderStatus Status { get; init; }
}
