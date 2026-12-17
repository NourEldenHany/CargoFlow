using CargoFlow.Api.Persistence.Entities;

namespace CargoFlow.Api.Features.Users.ListUsers;

public sealed record UserListItem(
    Guid Id,
    string DisplayName,
    string Email,
    TenantRole? Role,
    UserStatus Status);
