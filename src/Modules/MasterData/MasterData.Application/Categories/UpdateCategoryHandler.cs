using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.Categories;

public sealed class UpdateCategoryHandler(IItemCategoryRepository categories, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid categoryId, UpdateCategoryRequest input, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(categoryId, ct)
            ?? throw ApplicationErrors.CategoryNotFound();

        categories.SetExpectedVersion(category, input.Version);
        category.Update(input.Name, input.Description, input.SortOrder, clock);

        await uow.SaveChangesAsync(ct);
    }
}
