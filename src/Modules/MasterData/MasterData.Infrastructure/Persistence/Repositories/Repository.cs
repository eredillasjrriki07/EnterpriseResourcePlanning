using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Repositories;

public abstract class Repository<T>(MasterDataDbContext db) : IRepository<T> where T : MasterDataAggregateRoot
{
    protected MasterDataDbContext Db { get; } = db;

    // The aggregate with all its child collections. Repositories of aggregates with children override this.
    protected virtual IQueryable<T> Aggregates => Db.Set<T>();

    public Task<T?> GetByIdAsync(Guid id, CancellationToken ct) =>
        Aggregates.FirstOrDefaultAsync(aggregate => aggregate.Id == id, ct);

    public void SetExpectedVersion(T aggregate, string version)
    {
        if (!uint.TryParse(version, out var expected))
            throw ValidationException.ForField("version", "The version is not valid.");

        var entry = Db.Entry(aggregate);

        entry.Property<uint>("xmin").OriginalValue = expected;

        // Children are in other tables, so a change to one of them might not touch the aggregate's row.
        // Marking one column as modified makes sure the row is updated and the version check runs.
        entry.Property(a => a.UpdatedAt).IsModified = true;
    }

    public void Add(T aggregate) => Db.Set<T>().Add(aggregate);
}
