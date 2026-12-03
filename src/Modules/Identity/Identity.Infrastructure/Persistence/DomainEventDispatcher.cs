using ERP.Messaging;
using ERP.SharedKernel.Primitives;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Runtime.ExceptionServices;

namespace Identity.Infrastructure.Persistence;

public sealed class DomainEventDispatcher(IServiceProvider services) : IDomainEventDispatcher
{
    public async Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken ct)
    {
        foreach (var domainEvent in events)
        {
            // IDomainEventHandler<UserDeactivated>, for example
            var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
            var method = handlerType.GetMethod(nameof(IDomainEventHandler<IDomainEvent>.HandleAsync))!;

            foreach (var handler in services.GetServices(handlerType))
            {
                try
                {
                    await (Task)method.Invoke(handler, [domainEvent, ct])!;
                }
                catch (TargetInvocationException ex) when (ex.InnerException is not null)
                {
                    // Rethrow the handler's real exception, with its original stack trace
                    ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
                }
            }
        }
    }
}