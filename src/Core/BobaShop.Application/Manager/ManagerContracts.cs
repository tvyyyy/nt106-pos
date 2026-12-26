using BobaShop.Domain.Entities;

namespace BobaShop.Application.Manager;

public record MenuInput(string Name, decimal BasePrice, bool IsAvailable, string? CategoryName = null,
    string? Description = null, string? ImagePath = null);
public record MenuRow(int Id, string Name, string CategoryName, decimal BasePrice, string Description,
    bool IsAvailable, string? ImagePath);
public record TableInput(string TableName, string Area, int Capacity, string Status, string? Note);
public record TableRow(int TableId, string TableName, string Area, int Capacity, string Status,
    string? Note, int? ActiveOrderId, string? ActiveCustomerName);
public record TableState(DiningTable Table, int? OrderId, string? Customer);
public record DailyRevenueRow(DateTime Date, int CompletedOrders, int CancelledOrders,
    decimal GrossRevenue, decimal DiscountAmount, decimal NetRevenue);
public record TopProductRow(int Rank, string ProductName, int QuantitySold, decimal Revenue);
public record RevenueReportResponse(decimal TotalNetRevenue, int TotalCompletedOrders, int TotalCancelledOrders,
    List<DailyRevenueRow> DailyBreakdown, List<TopProductRow> TopProducts);

public interface IManagerRepository
{
    Task<List<MenuRow>> MenuAsync(bool topping, CancellationToken ct);
    Task<int?> CategoryAsync(string? name, CancellationToken ct);
    Task SaveMenuAsync(bool topping, int? id, MenuInput input, int? categoryId, CancellationToken ct);
    Task DeleteMenuAsync(bool topping, int id, CancellationToken ct);
    Task<List<TableState>> TablesAsync(CancellationToken ct);
    Task SaveTableAsync(int? id, TableInput input, CancellationToken ct);
    Task DeleteTableAsync(int id, CancellationToken ct);
    Task<List<DailyRevenueRow>> DaysAsync(DateTime start, DateTime end, CancellationToken ct);
    Task<List<TopProductRow>> TopAsync(DateTime start, DateTime end, CancellationToken ct);
}
