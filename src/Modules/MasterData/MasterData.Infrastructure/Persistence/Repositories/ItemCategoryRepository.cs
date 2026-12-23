using MasterData.Application.Abstractions;
using MasterData.Domain.Categories;
using MasterData.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Repositories;

public sealed class ItemCategoryRepository(MasterDataDbContext db)
    : Repository<ItemCategory>(db), IItemCategoryRepository
{
    public Task<bool> CodeExistsAsync(string code, CancellationToken ct) =>
        Db.ItemCategories.AnyAsync(c => c.CategoryCode.Value == code, ct);

    public async Task<bool> AllExistAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        var distinct = ids.Distinct().ToList();
        return await Db.ItemCategories.CountAsync(c => distinct.Contains(c.Id), ct) == distinct.Count;
    }

    public Task<int> CountActiveChildrenAsync(Guid categoryId, CancellationToken ct) =>
        Db.ItemCategories.CountAsync(c => c.ParentCategoryId == categoryId && c.Status == ActiveStatus.Active, ct);

    public async Task<IReadOnlyCollection<Guid>> GetPathIdsAsync(Guid categoryId, CancellationToken ct)
    {
        // Only two ids per category, and there are few categories, so read the whole tree in one query
        var parents = await Db.ItemCategories
            .AsNoTracking()
            .Select(c => new { c.Id, c.ParentCategoryId })
            .ToDictionaryAsync(c => c.Id, c => c.ParentCategoryId, ct);

        var path = new HashSet<Guid>();
        Guid? current = categoryId;

        // Add returns false for an id it has seen, so this ends even if the data ever contained a cycle
        while (current is { } id && path.Add(id))
            current = parents.GetValueOrDefault(id);

        return path;
    }
}
