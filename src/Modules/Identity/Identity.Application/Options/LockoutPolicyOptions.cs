namespace Identity.Application.Options;

public sealed class LockoutPolicyOptions
{
    public const string SectionName = "Identity:Lockout";

    public int MaxFailedAttempts { get; set; } = 5;
    public TimeSpan Duration { get; set; } = TimeSpan.FromMinutes(15);
}