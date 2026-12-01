namespace ERP.SharedKernel.Integration;

// Lives in SharedKernel so Identity.Contracts can declare its integration events
// (UserActivated, UserDeactivated) without referencing the messaging infrastructure.
public interface IIntegrationEvent
{
    Guid EventId { get; }
    DateTimeOffset OccurredAt { get; }
}
