using ERP.SharedKernel.Integration;

namespace ERP.Messaging.Outbox;

public interface IOutbox
{
    // Adds to the current unit of work; saved atomically with the business change.
    void Add(IIntegrationEvent integrationEvent);
}
