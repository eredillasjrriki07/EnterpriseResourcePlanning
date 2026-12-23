using Identity.Contracts;
using MasterData.Application.Common;
using MasterData.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MasterData.Infrastructure.Persistence;

// Fills CreatedBy and UpdatedBy on every aggregate that is about to be saved
public sealed class ActorStampInterceptor(ICurrentActor actor) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Stamp(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Stamp(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void Stamp(DbContext? db)
    {
        if (db is null)
            return;

        var changed = db.ChangeTracker.Entries<MasterDataAggregateRoot>()
            .Where(entry => entry.State is EntityState.Added or EntityState.Modified)
            .ToList();

        foreach (var entry in changed)
            entry.Entity.StampActor(actor.IdOrNull(), isNew: entry.State == EntityState.Added);
    }
}
