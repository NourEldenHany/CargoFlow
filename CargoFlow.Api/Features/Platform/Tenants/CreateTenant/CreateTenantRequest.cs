using System.ComponentModel.DataAnnotations;

namespace CargoFlow.Api.Features.Platform.Tenants.CreateTenant
{
    public sealed record CreateTenantRequest(
    [Required, StringLength(150, MinimumLength = 2)]
    string CompanyName,

    [Required, StringLength(80, MinimumLength = 3),
     RegularExpression("^[a-z0-9]+(-[a-z0-9]+)*$")]
    string Slug,

    [Required, StringLength(150, MinimumLength = 2)]
    string OwnerDisplayName,

    [Required, EmailAddress, StringLength(254)]
    string OwnerEmail,

    [Required, StringLength(128, MinimumLength = 8)]
    string OwnerInitialPassword);
}
