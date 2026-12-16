using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Features.Auth.Login;
using CargoFlow.Api.Features.Auth.Logout;
using CargoFlow.Api.Features.Auth.LogoutAll;
using CargoFlow.Api.Features.Auth.Refresh;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoFlow.Api.Features.Auth;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request,
        [FromServices] LoginHandler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : this.ToProblem(result.Error);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(
        RefreshRequest request,
        [FromServices] RefreshHandler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : this.ToProblem(result.Error);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        LogoutRequest request,
        [FromServices] LogoutHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(request, ct);
        return NoContent();
    }

    [Authorize]
    [HttpPost("logout-all")]
    public async Task<IActionResult> LogoutAll(
        [FromServices] LogoutAllHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(User.GetUserId(), ct);
        return NoContent();
    }
}
