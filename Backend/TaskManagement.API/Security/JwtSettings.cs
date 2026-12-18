namespace TaskManagement.API.Security;

/// <summary>
/// appsettings.json ke "Jwt" section ki settings.
/// Key kam az kam 32 characters ki honi chahiye (HMAC-SHA256 ke liye 256 bits).
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;
}
