namespace Primer.Infrastructure.Auth;

public sealed class JwtOptions
{
    public string Issuer { get; set; } = "Primer";
    public string Audience { get; set; } = "Primer";
    public string Key { get; set; } = string.Empty;
    public int ExpiresMinutes { get; set; } = 480;
}
