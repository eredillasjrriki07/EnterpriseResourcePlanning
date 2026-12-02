namespace Identity.Application.Options;

public sealed class PasswordPolicyOptions
{
    public const string SectionName = "Identity:Password";

    public int MinLength { get; set; } = 12;
    public int MaxLength { get; set; } = 128;
}