using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Features.Auth.ChangePassword;
using CargoFlow.Api.Features.Auth.Login;
using CargoFlow.Api.Features.Auth.Logout;
using CargoFlow.Api.Features.Auth.LogoutAll;
using CargoFlow.Api.Features.Auth.Refresh;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoFlow.Api.Features.Auth;

[ApiController]
[Route("api/auth")]
public class AuthController(RefreshTokenCookie refreshCookie) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request,
        [FromServices] LoginHandler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        if (result.IsFailure)
            return this.ToProblem(result.Error);

        refreshCookie.Append(Response, result.Value.RefreshToken);
        return Ok(result.Value.Response);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(
        [FromServices] RefreshHandler handler,
        CancellationToken ct)
    {
        var token = refreshCookie.Read(Request);

        if (token is null)
            return this.ToProblem(AuthErrors.InvalidRefreshToken);

        var result = await handler.HandleAsync(token, ct);

        if (result.IsFailure)
        {
            // Do not leave a dead cookie in the browser
            refreshCookie.Delete(Response);
            return this.ToProblem(result.Error);
        }

        refreshCookie.Append(Response, result.Value.RefreshToken);
        return Ok(result.Value.Response);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        [FromServices] LogoutHandler handler,
        CancellationToken ct)
    {
        var token = refreshCookie.Read(Request);

        if (token is not null)
            await handler.HandleAsync(token, ct);

        refreshCookie.Delete(Response);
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

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordRequest request,
        [FromServices] ChangePasswordHandler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(User.GetUserId(), request, ct);

        return result.IsSuccess
            ? NoContent()
            : this.ToProblem(result.Error);
    }
}