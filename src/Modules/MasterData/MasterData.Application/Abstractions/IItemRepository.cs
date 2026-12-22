using MasterData.Domain.Common;
using MasterData.Domain.Items;

namespace MasterData.Application.Abstractions;

public interface IItemRepository : IRepository<Item>
{
    Task<bool> CodeExistsAsync(string code, CancellationToken ct);
    Task<bool> IdentifierExistsAsync(ItemIdentifierType type, string value, string scope, Guid excludingItemId, CancellationToken ct);
    Task<int> CountActiveInCategoryAsync(Guid categoryId, CancellationToken ct);

    // Active items whose allowed units include any of these
    Task<bool> AnyActiveUsingUnitsAsync(IReadOnlyCollection<Guid> uomIds, CancellationToken ct);

    // Active and inactive items: any use at all
    Task<bool> AnyUsingUnitAsync(Guid uomId, CancellationToken ct);

    // Active items whose allowed units include both, with their unit data
    Task<IReadOnlyList<Item>> GetActiveUsingBothUnitsAsync(Guid firstUomId, Guid secondUomId, CancellationToken ct);
}
