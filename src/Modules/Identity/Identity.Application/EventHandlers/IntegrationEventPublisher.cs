using ERP.Messaging;
using ERP.Messaging.Outbox;
using Identity.Domain.Events;
using IntegrationUserActivated = Identity.Contracts.IntegrationEvents.UserActivated;
using IntegrationUserDeactivated = Identity.Contracts.IntegrationEvents.UserDeactivated;

namespace Identity.Application.EventHandlers;

public sealed class IntegrationEventPublisher(IOutbox outbox) :
    IDomainEventHandler<UserActivated>,
    IDomainEventHandler<UserReactivated>,
    IDomainEventHandler<UserDeactivated>
{
    // Accepted an invitation, or the bootstrap admin was created
    public Task HandleAsync(UserActivated e, CancellationToken ct)
    {
        outbox.Add(new IntegrationUserActivated(e.EventId, e.OccurredAt, e.UserId));
        return Task.CompletedTask;
    }

    // To other modules, a reactivated user is simply active again
    public Task HandleAsync(UserReactivated e, CancellationToken ct)
    {
        outbox.Add(new IntegrationUserActivated(e.EventId, e.OccurredAt, e.UserId));
        return Task.CompletedTask;
    }

    public Task HandleAsync(UserDeactivated e, CancellationToken ct)
    {
        outbox.Add(new IntegrationUserDeactivated(e.EventId, e.OccurredAt, e.UserId));
        return Task.CompletedTask;
    }
}