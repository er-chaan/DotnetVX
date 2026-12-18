using System.ComponentModel.DataAnnotations;

namespace DotnetVX.Api.Core.Config;

public sealed class AppOptions
{
    public const string SectionName = "App";

    [Required]
    public string Name { get; init; } = "DotnetVX";

    public string[] CorsOrigins { get; init; } = ["http://localhost:4200"];

    public bool SeedDemoData { get; init; } = true;
}

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; init; } = "DotnetVX";

    [Required]
    public string Audience { get; init; } = "DotnetVX.Clients";

    [Required]
    [MinLength(32)]
    public string SigningKey { get; init; } = string.Empty;

    [Range(1, 1440)]
    public int AccessTokenMinutes { get; init; } = 15;

    [Range(1, 90)]
    public int RefreshTokenDays { get; init; } = 7;
}
