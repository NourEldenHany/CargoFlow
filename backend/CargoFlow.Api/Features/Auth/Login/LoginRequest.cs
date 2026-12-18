using System.ComponentModel.DataAnnotations;

namespace CargoFlow.Api.Features.Auth.Login;

public sealed record LoginRequest(
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128)] string Password);
