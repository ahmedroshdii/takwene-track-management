using System.ComponentModel.DataAnnotations;

namespace TrackManagement.Api.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    /// <summary>HMAC-SHA256 key. Must be at least 32 characters (256 bits). Never commit a production key.</summary>
    [Required, MinLength(32)]
    public string SigningKey { get; init; } = string.Empty;

    [Range(1, 1440)]
    public int ExpiryMinutes { get; init; } = 60;
}

/// <summary>
/// Single demo account used to obtain a token. Stands in for a real identity provider.
/// </summary>
public sealed class DemoUserOptions
{
    public const string SectionName = "DemoUser";

    [Required]
    public string Username { get; init; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; init; } = string.Empty;
}
