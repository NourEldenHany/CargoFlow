using System.ComponentModel.DataAnnotations;

namespace CargoFlow.Api.Common.Auth
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        [Required] public string Issuer { get; init; } = null!;
        [Required] public string Audience { get; init; } = null!;
        [Required, MinLength(32)] public string SigningKey { get; init; } = null!;
        [Range(1, 1440)] public int AccessTokenMinutes { get; init; } = 15;
        [Range(1, 365)] public int RefreshTokenDays { get; init; } = 30;
    }
}
