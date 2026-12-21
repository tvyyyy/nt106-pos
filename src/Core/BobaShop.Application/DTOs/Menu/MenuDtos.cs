using System.ComponentModel.DataAnnotations;
using BobaShop.Domain.Constants;

namespace BobaShop.Application.DTOs.Menu;

public sealed record CategoryDto(int CategoryID, string CategoryName);
public sealed record ProductDto(int ProductID, int CategoryID, string CategoryName, string ProductName,
    decimal Price, string? ImageURL, bool IsAvailable, DateTime CreatedAt, string? Description = null);
public sealed record ToppingDto(int ToppingID, string ToppingName, decimal Price);
public sealed record DiningTableDto(int TableID, string TableNumber, int Capacity);

public sealed class ProductQuery
{
    [Range(1, int.MaxValue)]
    public int? CategoryID { get; init; }

    [StringLength(DbConstraints.NameMaxLength)]
    public string? Search { get; init; }
}
