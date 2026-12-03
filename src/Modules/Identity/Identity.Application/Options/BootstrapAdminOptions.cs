namespace Identity.Application.Options;

public sealed class BootstrapAdminOptions
{
    public const string SectionName = "Identity:Bootstrap";

    public string? Email { get; set; }
    public string? DisplayName { get; set; }
    public string? Password { get; set; }   // keep this in user secrets or an environment variable
}