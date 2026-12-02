namespace Identity.Application.Options;

public sealed class TokenLifetimeOptions
{
    public const string SectionName = "Identity:Tokens";

    public string Issuer { get; set; } = "erp-identity";
    public string Audience { get; set; } = "erp-api";

    public TimeSpan AccessTokenLifetime { get; set; } = TimeSpan.FromMinutes(15);
    public TimeSpan RefreshTokenLifetime { get; set; } = TimeSpan.FromDays(7);
    public TimeSpan RefreshAbsoluteLifetime { get; set; } = TimeSpan.FromDays(30); // session cap
    public TimeSpan RefreshReuseGraceWindow { get; set; } = TimeSpan.FromSeconds(10);
}