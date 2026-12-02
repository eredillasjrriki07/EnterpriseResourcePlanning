using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;
using Identity.Domain.Events;

namespace Identity.Domain.Sessions;

public sealed class Session : AggregateRoot<Guid>
{
    private readonly List<RefreshToken> _refreshTokens = [];

    public Guid UserId { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset AbsoluteExpiresAt { get; private set; }   // the 30-day cap
    public DateTimeOffset? RevokedAt { get; private set; }
    public SessionRevokeReason? RevokeReason { get; private set; }

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    public bool IsRevoked => RevokedAt is not null;
    public bool IsActive(DateTimeOffset now) => !IsRevoked && now < AbsoluteExpiresAt;

    private Session() { }   // EF Core

    // Created on login. The Application layer passes the hash of the first refresh token.
    public static Session Start(Guid userId, string? ip, string? userAgent, string firstTokenHash, TimeSpan tokenLifetime, TimeSpan absoluteLifetime, DateTimeOffset now)
    {
        var session = new Session
        {
            Id = GuidV7.New(),
            UserId = userId,
            IpAddress = ip,
            UserAgent = userAgent,
            CreatedAt = now,
            AbsoluteExpiresAt = now + absoluteLifetime
        };

        session._refreshTokens.Add(new RefreshToken(
            GuidV7.New(), session.Id, firstTokenHash, Min(now + tokenLifetime, session.AbsoluteExpiresAt)));

        return session;
    }

    // Refresh: swap the presented token for a new one.
    public RotationResult Rotate(string presentedHash, string newHash, TimeSpan tokenLifetime, TimeSpan graceWindow, DateTimeOffset now)
    {
        if (IsRevoked || now >= AbsoluteExpiresAt)
            return new RotationResult(RotationStatus.Expired, null);

        var presented = _refreshTokens.FirstOrDefault(t => t.TokenHash == presentedHash);
        if (presented is null)
            return new RotationResult(RotationStatus.Invalid, null);

        if (presented.IsUsed)
        {
            // Used before. Within the grace window it is probably a parallel browser tab,
            // so issue another token. After that it looks like theft: kill the whole session.
            if (now - presented.UsedAt!.Value > graceWindow)
            {
                Revoke(SessionRevokeReason.RefreshTokenReuseDetected, now);
                Raise(new RefreshTokenReuseDetected(GuidV7.New(), now, Id, UserId));
                return new RotationResult(RotationStatus.ReuseDetected, null);
            }
        }
        else if (now >= presented.ExpiresAt)
        {
            return new RotationResult(RotationStatus.Expired, null);
        }

        var next = new RefreshToken(GuidV7.New(), Id, newHash,
            Min(now + tokenLifetime, AbsoluteExpiresAt));
        _refreshTokens.Add(next);

        if (!presented.IsUsed)
            presented.MarkUsed(next.Id, now);

        return new RotationResult(RotationStatus.Rotated, next);
    }

    public void Revoke(SessionRevokeReason reason, DateTimeOffset now)
    {
        if (IsRevoked) return;

        RevokedAt = now;
        RevokeReason = reason;
        Raise(new SessionRevoked(GuidV7.New(), now, Id, UserId, reason.ToString()));
    }

    private static DateTimeOffset Min(DateTimeOffset a, DateTimeOffset b) => a < b ? a : b;
}
