using BobaShop.Application.Common.Constants;
using BobaShop.Application.Manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobaShop.WebAPI.Controllers.Manager;

[ApiController, Authorize(Policy = "AdminOnly"), Route(ApiRoutes.Manager.Products)]
public sealed class ManagerProductsController(ManagerService service) : ControllerBase
{
    [HttpGet]
    public Task<List<MenuRow>> List(CancellationToken ct) => service.MenuAsync(false, ct);

    [HttpPost]
    public Task Create(MenuInput input, CancellationToken ct) => service.SaveMenuAsync(false, null, input, ct);

    [HttpPut("{id:int}")]
    public Task Update(int id, MenuInput input, CancellationToken ct) => service.SaveMenuAsync(false, id, input, ct);

    [HttpDelete("{id:int}")]
    public Task Delete(int id, CancellationToken ct) => service.DeleteMenuAsync(false, id, ct);
}

[ApiController, Authorize(Policy = "AdminOnly"), Route(ApiRoutes.Manager.Toppings)]
public sealed class ManagerToppingsController(ManagerService service) : ControllerBase
{
    [HttpGet]
    public Task<List<MenuRow>> List(CancellationToken ct) => service.MenuAsync(true, ct);

    [HttpPost]
    public Task Create(MenuInput input, CancellationToken ct) => service.SaveMenuAsync(true, null, input, ct);

    [HttpPut("{id:int}")]
    public Task Update(int id, MenuInput input, CancellationToken ct) => service.SaveMenuAsync(true, id, input, ct);

    [HttpDelete("{id:int}")]
    public Task Delete(int id, CancellationToken ct) => service.DeleteMenuAsync(true, id, ct);
}

[ApiController, Authorize(Policy = "AdminOnly"), Route(ApiRoutes.Manager.Tables)]
public sealed class ManagerTablesController(ManagerService service) : ControllerBase
{
    [HttpGet]
    public Task<IEnumerable<TableRow>> List(CancellationToken ct) => service.TablesAsync(ct);

    [HttpPost]
    public Task Create(TableInput input, CancellationToken ct) => service.SaveTableAsync(null, input, ct);

    [HttpPut("{id:int}")]
    public Task Update(int id, TableInput input, CancellationToken ct) => service.SaveTableAsync(id, input, ct);

    [HttpDelete("{id:int}")]
    public Task Delete(int id, CancellationToken ct) => service.DeleteTableAsync(id, ct);
}

[ApiController, Authorize(Policy = "AdminOnly"), Route(ApiRoutes.Manager.Revenue)]
public sealed class ManagerReportsController(ManagerService service) : ControllerBase
{
    [HttpGet]
    public Task<RevenueReportResponse> Revenue(DateOnly from, DateOnly to, CancellationToken ct) =>
        service.RevenueAsync(from, to, ct);
}
