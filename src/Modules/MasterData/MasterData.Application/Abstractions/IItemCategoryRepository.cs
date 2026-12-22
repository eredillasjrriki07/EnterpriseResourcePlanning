using MasterData.Domain.Categories;

namespace MasterData.Application.Abstractions;

public interface IItemCategoryRepository : IRepository<ItemCategory>
{
    Task<bool> CodeExistsAsync(string code, CancellationToken ct);
    Task<bool> AllExistAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task<int> CountActiveChildrenAsync(Guid categoryId, CancellationToken ct);

    // The category itself plus every ancestor
    Task<IReadOnlyCollection<Guid>> GetPathIdsAsync(Guid categoryId, CancellationToken ct);
}
