using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;
using Identity.Domain.Sessions;

namespace Identity.Application.Auth;

public sealed class LogoutHandler(
    ISessionRepository sessions,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(CancellationToken ct)
    {
        if (actor.SessionId is not { } sessionId)
            return;

        var session = await sessions.GetByIdAsync(sessionId, ct);
        if (session is null)
            return;

        session.Revoke(SessionRevokeReason.Logout, clock.UtcNow); // does nothing if already revoked

        await uow.SaveChangesAsync(ct);
    }
}
