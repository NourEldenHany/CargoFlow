using CargoFlow.Api.Features.Auth.Login;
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

        return result.Outcome switch
        {
            LoginOutcome.Success => Ok(result.Response),

            LoginOutcome.InvalidCredentials =>
                Problem(statusCode: StatusCodes.Status401Unauthorized,
                    title: "Invalid email or password."),

            LoginOutcome.AccountInactive =>
                Problem(statusCode: StatusCodes.Status403Forbidden,
                    title: "Account is not active."),

            _ => Problem()
        };
    }
}
