using ERP.Messaging;
using ERP.SharedKernel.Integration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Runtime.ExceptionServices;

namespace Identity.Infrastructure.Outbox;

// The modular monolith runs in one process, so "publishing" means calling the handlers directly.
// If modules ever become separate services, this class is replaced by a real message broker.
public sealed class InProcessEventBus(IServiceProvider services) : IEventBus
{
    public async Task PublishAsync(IIntegrationEvent integrationEvent, CancellationToken ct)
    {
        var handlerType = typeof(IIntegrationEventHandler<>).MakeGenericType(integrationEvent.GetType());
        var method = handlerType.GetMethod(nameof(IIntegrationEventHandler<IIntegrationEvent>.HandleAsync))!;

        foreach (var handler in services.GetServices(handlerType))
        {
            try
            {
                await (Task)method.Invoke(handler, [integrationEvent, ct])!;
            }
            catch (TargetInvocationException ex) when (ex.InnerException is not null)
            {
                ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            }
        }
    }
}