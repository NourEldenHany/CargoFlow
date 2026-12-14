using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Features.Platform.Tenants.CreateTenant;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoFlow.Api.Features.Platform
{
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

            return result.Outcome switch
            {
                CreateTenantOutcome.Created =>
                    StatusCode(StatusCodes.Status201Created, result.Response),

                CreateTenantOutcome.EmailTaken =>
                    Problem(statusCode: StatusCodes.Status409Conflict,
                        title: "Email is already registered."),

                CreateTenantOutcome.SlugTaken =>
                    Problem(statusCode: StatusCodes.Status409Conflict,
                        title: "Company slug is already taken."),

                _ => Problem()
            };
        }
    }
}
