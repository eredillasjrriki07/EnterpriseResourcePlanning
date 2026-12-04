using Identity.Application.Abstractions;

namespace Identity.Infrastructure.Tokens;

public sealed class OneTimeTokenRecord
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public LinkPurpose Purpose { get; set; }
    public string TokenHash { get; set; } = default!;   // SHA-256 of the token, never the token itself
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
    public DateTimeOffset? InvalidatedAt { get; set; }  // replaced by a newer link, or a password change
}