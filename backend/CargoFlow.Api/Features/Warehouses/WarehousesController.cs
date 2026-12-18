using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Features.Warehouses.CreateWarehouse;
using CargoFlow.Api.Features.Warehouses.ListWarehouses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoFlow.Api.Features.Warehouses;

[ApiController]
[Route("api/warehouses")]
public class WarehousesController : ControllerBase
{
    [Authorize(Roles = Roles.Managers)]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateWarehouseRequest request,
        [FromServices] CreateWarehouseHandler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : this.ToProblem(result.Error);
    }

    [Authorize(Roles = Roles.WarehouseAccess)]
    [HttpGet]
    public async Task<IActionResult> List(
        [FromServices] ListWarehousesHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(ct));
}
