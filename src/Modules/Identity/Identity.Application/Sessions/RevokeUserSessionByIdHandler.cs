using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Domain.Exceptions;
using Identity.Domain.Sessions;

namespace Identity.Application.Sessions;

// Ends ONE session of another user (the existing RevokeUserSessionsHandler ends all of them)
public sealed class RevokeUserSessionByIdHandler(
    ISessionRepository sessions,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid userId, Guid sessionId, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(sessionId, ct);

        // A session of another user looks the same as one that doesn't exist
        if (session is null || session.UserId != userId)
            throw IdentityErrors.SessionNotFound();

        session.Revoke(SessionRevokeReason.AdminRevoked, clock.UtcNow);   // does nothing if already revoked

        await uow.SaveChangesAsync(ct);   // the audit entry and the cache update follow from the event
    }
}