using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Domain.Exceptions;

namespace Identity.Application.Sessions;

public sealed record UserSession(
    Guid Id,
    string? IpAddress,
    string? UserAgent,
    DateTimeOffset CreatedAt,
    DateTimeOffset AbsoluteExpiresAt
);

public sealed class GetUserSessionsHandler(
    IUserRepository users,
    ISessionRepository sessions,
    IClock clock
)
{
    // The active sessions of another user, newest first
    public async Task<IReadOnlyList<UserSession>> HandleAsync(Guid userId, CancellationToken ct)
    {
        _ = await users.GetByIdAsync(userId, ct)
            ?? throw IdentityErrors.UserNotFound();

        var active = await sessions.GetActiveByUserAsync(userId, clock.UtcNow, ct);

        return active
            .OrderByDescending(session => session.CreatedAt)
            .Select(session => new UserSession(
                session.Id,
                session.IpAddress,
                session.UserAgent,
                session.CreatedAt,
                session.AbsoluteExpiresAt))
            .ToList();
    }
}