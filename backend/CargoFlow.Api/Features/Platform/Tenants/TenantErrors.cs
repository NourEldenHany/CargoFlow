using CargoFlow.Api.Common.Results;

namespace CargoFlow.Api.Features.Platform.Tenants;

public static class TenantErrors
{
    public static readonly Error EmailTaken = new(
        "Tenants.EmailTaken",
        "Email is already registered.",
        ErrorType.Conflict);

    public static readonly Error SlugTaken = new(
        "Tenants.SlugTaken",
        "Company slug is already taken.",
        ErrorType.Conflict);
}
