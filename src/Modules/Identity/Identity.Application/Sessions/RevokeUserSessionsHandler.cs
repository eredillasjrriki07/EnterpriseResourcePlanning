using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Domain.Exceptions;
using Identity.Domain.Sessions;

namespace Identity.Application.Sessions;

public sealed class RevokeUserSessionsHandler(
    IUserRepository users,
    ISessionRepository sessions,
    IClock clock,
    IUnitOfWork uow)
{
    public async Task HandleAsync(Guid userId, CancellationToken ct)
    {
        _ = await users.GetByIdAsync(userId, ct)
            ?? throw IdentityErrors.UserNotFound();

        var now = clock.UtcNow;

        foreach (var session in await sessions.GetActiveByUserAsync(userId, now, ct))
            session.Revoke(SessionRevokeReason.AdminRevoked, now);

        await uow.SaveChangesAsync(ct);
    }
}