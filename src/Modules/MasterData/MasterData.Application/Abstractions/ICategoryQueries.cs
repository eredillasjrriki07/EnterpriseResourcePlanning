using MasterData.Application.Categories;

namespace MasterData.Application.Abstractions;

public interface ICategoryQueries
{
    Task<IReadOnlyList<CategoryListItem>> GetAllAsync(bool includeInactive, CancellationToken ct);
    Task<CategoryDetails?> GetAsync(Guid id, CancellationToken ct);
    Task<Guid?> FindIdByCodeAsync(string code, CancellationToken ct);
    Task<IReadOnlyList<AttributeDetails>> GetAttributesAsync(bool includeInactive, CancellationToken ct);
}
