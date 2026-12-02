namespace Identity.Application.Options;

public sealed class PermissionCacheOptions
{
    public const string SectionName = "Identity:PermissionCache";

    public TimeSpan Ttl { get; set; } = TimeSpan.FromMinutes(5);   // safety net, events invalidate sooner
}