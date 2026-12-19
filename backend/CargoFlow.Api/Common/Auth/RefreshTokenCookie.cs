namespace CargoFlow.Api.Common.Auth;

public sealed record IssuedRefreshToken(string Value, DateTime ExpiresAtUtc);

public sealed class RefreshTokenCookie(IHostEnvironment environment)
{
    public const string Name = "refresh_token";

    private const string CookiePath = "/api/auth";
    private const int MaxLength = 200;

    public string? Read(HttpRequest request) =>
        request.Cookies.TryGetValue(Name, out var value)
        && !string.IsNullOrEmpty(value)
        && value.Length <= MaxLength
            ? value
            : null;

    public void Append(HttpResponse response, IssuedRefreshToken token) =>
        response.Cookies.Append(
            Name,
            token.Value,
            CreateOptions(new DateTimeOffset(
                DateTime.SpecifyKind(token.ExpiresAtUtc, DateTimeKind.Utc))));

    public void Delete(HttpResponse response) =>
        response.Cookies.Delete(Name, CreateOptions(expires: null));

    private CookieOptions CreateOptions(DateTimeOffset? expires) => new()
    {
        HttpOnly = true,
        Secure = !environment.IsDevelopment(),
        SameSite = SameSiteMode.Strict,
        Path = CookiePath,
        Expires = expires
    };
}