namespace CargoFlow.Api.Features.Auth.Refresh;

public sealed record RefreshResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc);