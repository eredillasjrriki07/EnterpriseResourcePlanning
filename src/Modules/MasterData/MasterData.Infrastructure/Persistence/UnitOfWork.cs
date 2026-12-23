using ERP.Messaging;
using ERP.SharedKernel.Primitives;
using Identity.Contracts;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using MasterData.Domain.Errors;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MasterData.Infrastructure.Persistence;

public sealed class UnitOfWork(
    MasterDataDbContext db,
    IDomainEventDispatcher dispatcher,
    IUserDirectory users
) : IUnitOfWork
{
    // A safety limit: stops a handler that keeps raising events forever
    private const int MaxDispatchRounds = 10;

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await DispatchDomainEventsAsync(ct);
        await FillActorNamesAsync(ct);

        try
        {
            // One call, one transaction: the aggregates, audit entries and outbox messages
            // are all saved together or not at all.
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Someone else changed the same row after it was loaded (see SetExpectedVersion)
            throw ApplicationErrors.ConcurrencyConflict();   // 409
        }
        catch (DbUpdateException ex) when (MapUniqueViolation(ex) is { } mapped)
        {
            // Two requests did the same thing at the same moment and the database caught the second one
            throw mapped;
        }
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

    // Audit entries keep the actor's name as it was at the time of the action,
    // so the history stays readable even if the user is renamed later.
    private async Task FillActorNamesAsync(CancellationToken ct)
    {
        var pending = db.ChangeTracker.Entries<AuditEntry>()
            .Where(entry => entry.State == EntityState.Added)
            .Select(entry => entry.Entity)
            .Where(entry => entry.ActorId is not null && entry.ActorName is null)
            .ToList();

        if (pending.Count == 0)
            return;

        var names = await users.GetManyAsync(pending.Select(entry => entry.ActorId!.Value).Distinct(), ct);

        foreach (var entry in pending)
            entry.ActorName = names.GetValueOrDefault(entry.ActorId!.Value)?.DisplayName;
    }

    // A unique index was broken. If we know which one, return the matching error instead of a 500.
    private static DomainException? MapUniqueViolation(DbUpdateException ex)
    {
        if (ex.InnerException is not PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } postgres)
            return null;

        return postgres.ConstraintName switch
        {
            UniqueIndexes.PartnerCode => ApplicationErrors.PartnerCodeTaken(),
            UniqueIndexes.PartnerRole => ApplicationErrors.RoleAlreadyExists(),
            UniqueIndexes.PartnerIdentifier => MasterDataErrors.IdentifierDuplicate(),
            UniqueIndexes.Relationship => ApplicationErrors.RelationshipExists(),
            UniqueIndexes.ItemCode => ApplicationErrors.ItemCodeTaken(),
            UniqueIndexes.ItemIdentifier => ApplicationErrors.ItemIdentifierTaken(),
            UniqueIndexes.SupplierReference => ApplicationErrors.SupplierReferenceExists(),
            UniqueIndexes.SupplierItemCode => ApplicationErrors.SupplierItemCodeTaken(),
            UniqueIndexes.CategoryCode => ApplicationErrors.CategoryCodeTaken(),
            UniqueIndexes.AttributeCode => ApplicationErrors.AttributeCodeTaken(),
            UniqueIndexes.UomClassCode => ApplicationErrors.UomClassCodeTaken(),
            UniqueIndexes.UomCode => ApplicationErrors.UomCodeTaken(),
            // The same upload was sent twice at once. Trying again returns the first batch.
            UniqueIndexes.ImportIdempotencyKey => ApplicationErrors.ConcurrencyConflict(),
            _ => null
        };
    }
}
