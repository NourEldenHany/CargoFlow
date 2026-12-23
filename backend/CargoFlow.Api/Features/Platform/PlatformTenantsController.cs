using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Features.Platform.Tenants.ChangeTenantStatus;
using CargoFlow.Api.Features.Platform.Tenants.CreateTenant;
using CargoFlow.Api.Features.Platform.Tenants.ListTenants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoFlow.Api.Features.Platform;

[ApiController]
[Route("api/platform/tenants")]
[Authorize(Policy = Policies.PlatformAdmin)]
public class PlatformTenantsController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromServices] ListTenantsHandler handler, CancellationToken ct) =>
        Ok(await handler.HandleAsync(ct));

    [HttpPost("{id:guid}/suspend")]
    public async Task<IActionResult> Suspend(
        Guid id, [FromServices] ChangeTenantStatusHandler handler, CancellationToken ct)
    {
        var result = await handler.SuspendAsync(id, ct);
        return result.IsSuccess ? NoContent() : this.ToProblem(result.Error);
    }

    [HttpPost("{id:guid}/reactivate")]
    public async Task<IActionResult> Reactivate(
        Guid id, [FromServices] ChangeTenantStatusHandler handler, CancellationToken ct)
    {
        var result = await handler.ReactivateAsync(id, ct);
        return result.IsSuccess ? NoContent() : this.ToProblem(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateTenantRequest request,
        [FromServices] CreateTenantHandler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : this.ToProblem(result.Error);
    }
}
