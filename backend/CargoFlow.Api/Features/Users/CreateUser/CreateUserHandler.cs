using CargoFlow.Api.Common;
using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Common.Tenancy;
using CargoFlow.Api.Persistence.Data;
using CargoFlow.Api.Persistence.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Users.CreateUser;

public sealed class CreateUserHandler(
    ApplicationDbContext db,
    IPasswordHasher<User> passwordHasher,
    ITenantContext tenantContext,
    TimeProvider timeProvider)
{
    private static readonly TenantRole[] AssignableRoles =
    [
        TenantRole.OperationsManager,
        TenantRole.WarehouseStaff,
        TenantRole.Driver
    ];

    public async Task<Result<CreateUserResponse>> HandleAsync(
        CreateUserRequest request,
        CancellationToken ct)
    {
        if (!AssignableRoles.Contains(request.Role))
            return UserErrors.RoleNotAllowed;

        var tenantId = tenantContext.TenantId
            ?? throw new InvalidOperationException(
                "Creating a user requires a tenant in context.");

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var user = new User
        {
            TenantId = tenantId,
            Email = request.Email.Trim(),
            NormalizedEmail = EmailNormalizer.Normalize(request.Email),
            DisplayName = request.DisplayName.Trim(),
            AccountType = AccountType.TenantUser,
            TenantRole = request.Role,
            Status = UserStatus.Active,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        user.PasswordHash = passwordHasher.HashPassword(
            user, request.InitialPassword);

        db.Users.Add(user);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 2601 or 2627 } sql
                  && sql.Message.Contains("IX_Users_NormalizedEmail"))
        {
            return UserErrors.EmailTaken;
        }

        return new CreateUserResponse(user.Id);
    }
}
