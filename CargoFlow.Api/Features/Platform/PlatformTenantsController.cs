using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Features.Platform.Tenants.CreateTenant;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoFlow.Api.Features.Platform;

[ApiController]
[Route("api/platform/tenants")]
[Authorize(Policy = Policies.PlatformAdmin)]
public class PlatformTenantsController : ControllerBase
{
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
