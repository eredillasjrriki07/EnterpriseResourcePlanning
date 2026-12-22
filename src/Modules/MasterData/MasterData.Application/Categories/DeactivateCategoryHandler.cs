using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.UsageChecks;

namespace MasterData.Application.Categories;

public sealed class DeactivateCategoryHandler(
    IItemCategoryRepository categories,
    IItemRepository items,
    UsageGuard usage,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid categoryId, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(categoryId, ct)
            ?? throw ApplicationErrors.CategoryNotFound();

        await usage.EnsureNoOpenReferencesAsync(MasterDataRecordType.ItemCategory, categoryId, ct);

        category.Deactivate(
            await categories.CountActiveChildrenAsync(categoryId, ct),
            await items.CountActiveInCategoryAsync(categoryId, ct),
            clock
        );

        await uow.SaveChangesAsync(ct);
    }
}
