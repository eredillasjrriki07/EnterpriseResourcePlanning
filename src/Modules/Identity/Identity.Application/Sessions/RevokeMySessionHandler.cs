using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;
using Identity.Domain.Exceptions;
using Identity.Domain.Sessions;

namespace Identity.Application.Sessions;

public sealed class RevokeMySessionHandler(
    ISessionRepository sessions,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid sessionId, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(sessionId, ct);

        // Someone else's session looks the same as one that doesn't exist
        if (session is null || session.UserId != actor.Id)
            throw IdentityErrors.SessionNotFound();

        session.Revoke(SessionRevokeReason.Logout, clock.UtcNow);

        await uow.SaveChangesAsync(ct);
    }
}