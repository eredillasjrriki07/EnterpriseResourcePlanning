using ERP.SharedKernel.Integration;

namespace ERP.Messaging;

public interface IEventBus
{
    Task PublishAsync(IIntegrationEvent integrationEvent, CancellationToken ct);
}
