using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Categories;

namespace MasterData.Application.Categories;

public sealed class MoveCategoryHandler(IItemCategoryRepository categories, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid categoryId, MoveCategoryRequest input, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(categoryId, ct)
            ?? throw ApplicationErrors.CategoryNotFound();

        categories.SetExpectedVersion(category, input.Version);

        ItemCategory? newParent = null;
        IReadOnlyCollection<Guid> parentPath = [];

        if (input.NewParentCategoryId is { } parentId)
        {
            newParent = await categories.GetByIdAsync(parentId, ct) ?? throw ApplicationErrors.CategoryNotFound();
            parentPath = await categories.GetPathIdsAsync(parentId, ct);
        }

        category.MoveTo(newParent, parentPath, clock); // throws when this would make a cycle

        await uow.SaveChangesAsync(ct);
    }
}
