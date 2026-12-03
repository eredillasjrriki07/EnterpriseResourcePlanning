using ERP.Messaging;
using ERP.SharedKernel.Primitives;
using Identity.Application.Abstractions;
using Identity.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence;

public sealed class UnitOfWork(
    IdentityDbContext db,
    IDomainEventDispatcher dispatcher,
    PostCommitQueue postCommit
) : IUnitOfWork
{
    // A safety limit: stops a handler that keeps raising events forever
    private const int MaxDispatchRounds = 10;

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await DispatchDomainEventsAsync(ct);

            // One call, one transaction: the user, the credential row, sessions,
            // audit entries, and outbox messages are all saved together or not at all.
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            postCommit.Discard();
            throw IdentityErrors.ConcurrencyConflict();   // 409
        }
        catch
        {
            postCommit.Discard();   // nothing was committed, so the cache must not change
            throw;
        }

        await postCommit.RunAsync(ct);   // cache updates, only after a successful commit
    }

    private async Task DispatchDomainEventsAsync(CancellationToken ct)
    {
        for (var round = 0; round < MaxDispatchRounds; round++)
        {
            var aggregates = db.ChangeTracker.Entries<AggregateRoot<Guid>>()
                .Select(entry => entry.Entity)
                .Where(aggregate => aggregate.DomainEvents.Count > 0)
                .ToList();

            if (aggregates.Count == 0)
                return;

            var events = aggregates.SelectMany(aggregate => aggregate.DomainEvents).ToList();
            aggregates.ForEach(aggregate => aggregate.ClearDomainEvents());

            await dispatcher.DispatchAsync(events, ct);
        }

        throw new InvalidOperationException(
            $"Domain events were still being raised after {MaxDispatchRounds} rounds. " +
            "A handler is probably raising events in a loop.");
    }
}