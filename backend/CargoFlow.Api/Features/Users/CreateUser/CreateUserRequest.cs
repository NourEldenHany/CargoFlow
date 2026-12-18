using System.ComponentModel.DataAnnotations;
using CargoFlow.Api.Persistence.Entities;

namespace CargoFlow.Api.Features.Users.CreateUser;

public sealed record CreateUserRequest(
    [Required, StringLength(150, MinimumLength = 2)]
    string DisplayName,

    [Required, EmailAddress, StringLength(254)]
    string Email,

    TenantRole Role,

    [Required, StringLength(128, MinimumLength = 8)]
    string InitialPassword);
