using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Features.Users.CreateUser;
using CargoFlow.Api.Features.Users.ListUsers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoFlow.Api.Features.Users;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    [Authorize(Roles = Roles.Owner)]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateUserRequest request,
        [FromServices] CreateUserHandler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : this.ToProblem(result.Error);
    }

    [Authorize(Roles = Roles.Managers)]
    [HttpGet]
    public async Task<IActionResult> List(
        [FromServices] ListUsersHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(ct));
}
