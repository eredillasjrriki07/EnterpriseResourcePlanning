using ERP.Messaging;
using Identity.Application.Abstractions;
using Identity.Domain.Events;
using Identity.Domain.Sessions;

namespace Identity.Application.EventHandlers;

public sealed class RevokeSessionsOnUserDeactivated(ISessionRepository sessions) : IDomainEventHandler<UserDeactivated>
{
    public async Task HandleAsync(UserDeactivated e, CancellationToken ct)
    {
        // Each revoked session raises SessionRevoked, which the unit of work handles in its next round
        foreach (var session in await sessions.GetActiveByUserAsync(e.UserId, e.OccurredAt, ct))
            session.Revoke(SessionRevokeReason.UserDeactivated, e.OccurredAt);
    }
}