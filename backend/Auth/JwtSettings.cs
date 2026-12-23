namespace backend.Auth;

// Учебный JWT: настройки подписи токена. Секрет — в user-secrets (вне Git), не в appsettings.
public class JwtSettings
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "license-api";
    public string Audience { get; set; } = "license-client";
    // Ключ подписи: читается из user-secrets (Jwt:Key). В коде — только fallback для Development.
    public string Key { get; set; } = string.Empty;
}
