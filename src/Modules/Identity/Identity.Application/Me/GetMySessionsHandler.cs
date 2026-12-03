using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;

namespace Identity.Application.Me;

public sealed record MySession(
    Guid Id,
    string? IpAddress,
    string? UserAgent,
    DateTimeOffset CreatedAt,
    DateTimeOffset AbsoluteExpiresAt,
    bool IsCurrent // the session making this request
);   

public sealed class GetMySessionsHandler(
    ISessionRepository sessions,
    ICurrentActor actor,
    IClock clock
)
{
    public async Task<IReadOnlyList<MySession>> HandleAsync(CancellationToken ct)
    {
        var active = await sessions.GetActiveByUserAsync(actor.Id, clock.UtcNow, ct);

        return active
            .OrderByDescending(session => session.CreatedAt)
            .Select(session => new MySession(
                session.Id,
                session.IpAddress,
                session.UserAgent,
                session.CreatedAt,
                session.AbsoluteExpiresAt,
                session.Id == actor.SessionId))
            .ToList();
    }
}