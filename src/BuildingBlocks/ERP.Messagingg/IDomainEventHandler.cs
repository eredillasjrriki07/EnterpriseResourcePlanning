using ERP.SharedKernel.Primitives;

namespace ERP.Messaging;

// In-process, same transaction. Used by the audit writer, cache invalidator,
// session revoker, and email notifier.
public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent, CancellationToken ct);
}
