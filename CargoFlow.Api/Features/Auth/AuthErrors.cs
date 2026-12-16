using CargoFlow.Api.Common.Results;

namespace CargoFlow.Api.Features.Auth;

public static class AuthErrors
{
    public static readonly Error InvalidCredentials = new(
        "Auth.InvalidCredentials",
        "Invalid email or password.",
        ErrorType.Unauthorized);

    public static readonly Error AccountInactive = new(
        "Auth.AccountInactive",
        "Account is not active.",
        ErrorType.Forbidden);

    public static readonly Error InvalidRefreshToken = new(
        "Auth.InvalidRefreshToken",
        "Invalid refresh token.",
        ErrorType.Unauthorized);
}
