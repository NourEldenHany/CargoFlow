using CargoFlow.Api.Common;
using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Features.Platform.Tenants;
using CargoFlow.Api.Persistence.Data;
using CargoFlow.Api.Persistence.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Platform.Tenants.CreateTenant;

public sealed class CreateTenantHandler(
    ApplicationDbContext db,
    IPasswordHasher<User> passwordHasher,
    TimeProvider timeProvider)
{
    public async Task<Result<CreateTenantResponse>> HandleAsync(
        CreateTenantRequest request,
        CancellationToken ct)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var tenant = new Tenant
        {
            Name = request.CompanyName.Trim(),
            Slug = request.Slug,
            Status = TenantStatus.Active,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        var owner = new User
        {
            Email = request.OwnerEmail.Trim(),
            NormalizedEmail = EmailNormalizer.Normalize(request.OwnerEmail),
            DisplayName = request.OwnerDisplayName.Trim(),
            AccountType = AccountType.TenantUser,
            TenantRole = TenantRole.CompanyOwner,
            Status = UserStatus.Active,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        owner.PasswordHash = passwordHasher.HashPassword(
            owner, request.OwnerInitialPassword);

        tenant.Users.Add(owner);
        db.Tenants.Add(tenant);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 2601 or 2627 } sql)
        {
            if (sql.Message.Contains("IX_Users_NormalizedEmail"))
                return TenantErrors.EmailTaken;

            if (sql.Message.Contains("IX_Tenants_Slug"))
                return TenantErrors.SlugTaken;

            throw;
        }

        return new CreateTenantResponse(tenant.Id, owner.Id);
    }
}
