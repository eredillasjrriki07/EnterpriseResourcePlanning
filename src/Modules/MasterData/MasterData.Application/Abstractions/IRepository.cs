using MasterData.Domain.Common;

namespace MasterData.Application.Abstractions;

// What every aggregate repository needs. There is no Remove here: used master data is
// deactivated, never deleted. The few aggregates that can be removed add it themselves.
public interface IRepository<T> where T : MasterDataAggregateRoot
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct); // with all child collections

    // Optimistic concurrency: the version the client last saw. A stale one gives a 409 on save.
    void SetExpectedVersion(T aggregate, string version);

    void Add(T aggregate);
}
