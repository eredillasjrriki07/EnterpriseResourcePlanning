namespace Identity.Api.RateLimiting;

public sealed class IdentityRateLimitOptions
{
    public const string SectionName = "Identity:RateLimits";

    public int LoginPerMinutePerIp { get; set; } = 10;
    public int RefreshPerMinutePerIp { get; set; } = 30;
    public int ForgotPasswordPerHourPerAccount { get; set; } = 3;
}