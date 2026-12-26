using BobaShop.Application.Common.Exceptions;
using BobaShop.Domain.Constants;

namespace BobaShop.Application.Manager;

public sealed class ManagerService(IManagerRepository repository)
{
    private static ValidationException Invalid(string field, string message) =>
        new(new Dictionary<string, string[]> { [field] = [message] });

    public Task<List<MenuRow>> MenuAsync(bool topping, CancellationToken ct) => repository.MenuAsync(topping, ct);

    public async Task SaveMenuAsync(bool topping, int? id, MenuInput input, CancellationToken ct)
    {
        var name = input.Name.Trim();
        if (name.Length is 0 or > DbConstraints.NameMaxLength)
            throw Invalid("name", "Tên phải có từ 1 đến 100 ký tự.");
        if (input.BasePrice < 0) throw Invalid("basePrice", "Giá không được âm.");
        if (!topping && input.Description?.Length > 200)
            throw Invalid("description", "Mô tả tối đa 200 ký tự.");
        int? categoryId = null;
        if (!topping)
            categoryId = await repository.CategoryAsync(input.CategoryName?.Trim(), ct)
                ?? throw Invalid("categoryName", "Danh mục không tồn tại.");
        await repository.SaveMenuAsync(topping, id, input with { Name = name }, categoryId, ct);
    }

    public Task DeleteMenuAsync(bool topping, int id, CancellationToken ct) =>
        repository.DeleteMenuAsync(topping, id, ct);

    public static TableRow ToRow(TableState state)
    {
        var t = state.Table;
        var status = state.OrderId.HasValue ? "Occupied" : t.IsReserved ? "Reserved" : "Available";
        return new(t.TableID, t.TableNumber, t.Area, t.Capacity, status, t.Note, state.OrderId, state.Customer);
    }

    public async Task<IEnumerable<TableRow>> TablesAsync(CancellationToken ct) =>
        (await repository.TablesAsync(ct)).Select(ToRow);

    public Task SaveTableAsync(int? id, TableInput input, CancellationToken ct)
    {
        if (input.Status is not ("Available" or "Reserved"))
            throw Invalid("status", "Chỉ được đặt bàn trống hoặc đặt trước.");
        if (input.TableName.Trim().Length is 0 or > DbConstraints.TableNumberMaxLength || input.Capacity <= 0)
            throw Invalid("tableName", "Tên bàn từ 1 đến 20 ký tự và sức chứa phải dương.");
        return repository.SaveTableAsync(id, input with { TableName = input.TableName.Trim() }, ct);
    }

    public Task DeleteTableAsync(int id, CancellationToken ct) => repository.DeleteTableAsync(id, ct);

    public async Task<RevenueReportResponse> RevenueAsync(DateOnly from, DateOnly to, CancellationToken ct)
    {
        if (from > to || from == DateOnly.MinValue || to == DateOnly.MaxValue)
            throw Invalid("from", "Khoảng ngày không hợp lệ.");
        var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc).AddHours(-7);
        var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc).AddHours(-7);
        var totals = (await repository.DaysAsync(start, end, ct)).ToDictionary(x => x.Date);
        var days = new List<DailyRevenueRow>();
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            var date = day.ToDateTime(TimeOnly.MinValue);
            days.Add(totals.GetValueOrDefault(date) ?? new(date, 0, 0, 0, 0, 0));
        }
        return new(days.Sum(x => x.NetRevenue), days.Sum(x => x.CompletedOrders), days.Sum(x => x.CancelledOrders),
            days, await repository.TopAsync(start, end, ct));
    }
}
