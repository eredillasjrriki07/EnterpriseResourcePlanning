using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;
using Identity.Domain.Sessions;

namespace Identity.Application.Auth;

public sealed class LogoutAllHandler(
    ISessionRepository sessions,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow)
{
    public async Task HandleAsync(CancellationToken ct)
    {
        var now = clock.UtcNow;

        foreach (var session in await sessions.GetActiveByUserAsync(actor.Id, now, ct))
            session.Revoke(SessionRevokeReason.LogoutAll, now);

        await uow.SaveChangesAsync(ct);
    }
}