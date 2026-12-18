using System.ComponentModel.DataAnnotations;

namespace CargoFlow.Api.Features.Auth.ChangePassword;

public sealed record ChangePasswordRequest(
    [Required, StringLength(128)]
    string CurrentPassword,

    [Required, StringLength(128, MinimumLength = 8)]
    string NewPassword);
