using MasterData.Application.Abstractions;

namespace MasterData.Application.Categories;

public sealed class GetCategoryTreeHandler(ICategoryQueries queries)
{
    public async Task<IReadOnlyList<CategoryNode>> HandleAsync(bool includeInactive, CancellationToken ct)
    {
        var all = await queries.GetAllAsync(includeInactive, ct);
        var byParent = all.ToLookup(category => category.ParentCategoryId);

        return Build(null);

        IReadOnlyList<CategoryNode> Build(Guid? parentId) => byParent[parentId]
            .OrderBy(category => category.SortOrder)
            .ThenBy(category => category.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(category => category.CategoryCode, StringComparer.Ordinal)
            .Select(category => new CategoryNode(
                category.Id, category.CategoryCode, category.Name, category.SortOrder, category.Status, Build(category.Id)))
            .ToList();
    }
}
