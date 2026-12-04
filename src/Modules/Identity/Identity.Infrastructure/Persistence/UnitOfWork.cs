using ERP.Messaging;
using ERP.SharedKernel.Primitives;
using Identity.Application.Abstractions;
using Identity.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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
            // Someone else changed the same row after it was loaded (see SetExpectedVersion)
            postCommit.Discard();
            throw IdentityErrors.ConcurrencyConflict();   // 409
        }
        catch (DbUpdateException ex) when (TryMapUniqueViolation(ex, out var mapped))
        {
            // Two requests did the same thing at the same moment and the database caught the second one
            postCommit.Discard();
            throw mapped;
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
            // Aggregates that EF Core is tracking and that have unhandled events
            var aggregates = db.ChangeTracker.Entries<AggregateRoot<Guid>>()
                .Select(entry => entry.Entity)
                .Where(aggregate => aggregate.DomainEvents.Count > 0)
                .ToList();

            if (aggregates.Count == 0)
                return;   // nothing left to handle

            // Copy the events first, then clear them so none is handled twice
            var events = aggregates.SelectMany(aggregate => aggregate.DomainEvents).ToList();
            aggregates.ForEach(aggregate => aggregate.ClearDomainEvents());

            // Handlers add audit entries and outbox messages to the DbContext.
            // They may also change other aggregates, which raises new events for the next round.
            await dispatcher.DispatchAsync(events, ct);
        }

        throw new InvalidOperationException(
            $"Domain events were still being raised after {MaxDispatchRounds} rounds. " +
            "A handler is probably raising events in a loop.");
    }

    // A unique index was broken. If we know which one, return the matching error instead of a 500.
    private static bool TryMapUniqueViolation(DbUpdateException ex, out DomainException mapped)
    {
        mapped = null!;

        if (ex.InnerException is not PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } postgres)
            return false;

        var error = postgres.ConstraintName switch
        {
            UniqueIndexes.UserEmail => IdentityErrors.EmailTaken(),
            UniqueIndexes.RoleName => IdentityErrors.RoleNameTaken(),
            UniqueIndexes.RoleAssignment => IdentityErrors.DuplicateAssignment(),
            _ => null
        };

        if (error is null)
            return false;

        mapped = error;
        return true;
    }
}