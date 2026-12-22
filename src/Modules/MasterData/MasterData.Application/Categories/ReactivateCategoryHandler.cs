using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Common;

namespace MasterData.Application.Categories;

public sealed class ReactivateCategoryHandler(IItemCategoryRepository categories, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid categoryId, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(categoryId, ct)
            ?? throw ApplicationErrors.CategoryNotFound();

        var parentIsActive =
            category.ParentCategoryId is { } parentId &&
            await categories.GetByIdAsync(parentId, ct) is { Status: ActiveStatus.Active };

        category.Reactivate(parentIsActive, clock);

        await uow.SaveChangesAsync(ct);
    }
}
