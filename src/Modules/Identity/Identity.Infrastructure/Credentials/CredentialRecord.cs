namespace Identity.Infrastructure.Credentials;

public sealed class CredentialRecord
{
    public Guid Id { get; set; }
    public string? PasswordHash { get; set; }          // null until the user sets a password
    public string SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");
    public int AccessFailedCount { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
}