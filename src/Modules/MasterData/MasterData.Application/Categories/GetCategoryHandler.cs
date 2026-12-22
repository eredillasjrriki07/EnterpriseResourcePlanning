using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.Categories;

public sealed class GetCategoryHandler(ICategoryQueries queries)
{
    public async Task<CategoryDetails> HandleAsync(Guid id, CancellationToken ct) =>
        await queries.GetAsync(id, ct) ?? throw ApplicationErrors.CategoryNotFound();
}
