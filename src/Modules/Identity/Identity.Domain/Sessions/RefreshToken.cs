using ERP.SharedKernel.Primitives;

namespace Identity.Domain.Sessions;

public sealed class RefreshToken : Entity<Guid>
{
    public Guid SessionId { get; private set; }
    public string TokenHash { get; private set; } = default!;   // SHA-256, never the raw token
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? UsedAt { get; private set; }
    public Guid? ReplacedById { get; private set; }

    public bool IsUsed => UsedAt is not null;

    private RefreshToken() { }   // EF Core

    internal RefreshToken(Guid id, Guid sessionId, string tokenHash, DateTimeOffset expiresAt) : base(id)
    {
        SessionId = sessionId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
    }

    internal void MarkUsed(Guid replacedById, DateTimeOffset now)
    {
        UsedAt = now;
        ReplacedById = replacedById;
    }
}
