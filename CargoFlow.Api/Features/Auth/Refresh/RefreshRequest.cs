using System.ComponentModel.DataAnnotations;

namespace CargoFlow.Api.Features.Auth.Refresh;

public sealed record RefreshRequest(
    [Required, StringLength(200)] string RefreshToken);
