using System.ComponentModel.DataAnnotations;

namespace CargoFlow.Api.Features.Auth.Logout;

public sealed record LogoutRequest(
    [Required, StringLength(200)] string RefreshToken);
