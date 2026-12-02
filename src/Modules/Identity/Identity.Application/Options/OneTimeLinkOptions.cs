namespace Identity.Application.Options;

public sealed class OneTimeLinkOptions
{
    public const string SectionName = "Identity:Links";

    public TimeSpan InvitationLifetime { get; set; } = TimeSpan.FromHours(72);
    public TimeSpan PasswordResetLifetime { get; set; } = TimeSpan.FromHours(1);

    // Used by the email templates to build the links
    public string FrontendBaseUrl { get; set; } = "https://localhost:5173";
}