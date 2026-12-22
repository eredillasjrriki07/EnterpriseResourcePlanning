using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Categories;

namespace MasterData.Application.Categories;

public sealed class CreateCategoryHandler(
    IItemCategoryRepository categories,
    CodeGenerator codes,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<CreateCategoryResponse> HandleAsync(CreateCategoryRequest input, CancellationToken ct)
    {
        ItemCategory? parent = null;

        if (input.ParentCategoryId is { } parentId)
            parent = await categories.GetByIdAsync(parentId, ct) ?? throw ApplicationErrors.CategoryNotFound();

        var code = await ResolveCodeAsync(input.CategoryCode, ct);

        var category = ItemCategory.Create(code, input.Name, input.Description, parent, input.SortOrder, clock);

        categories.Add(category);
        await uow.SaveChangesAsync(ct);

        return new CreateCategoryResponse(category.Id, code.Value);
    }

    private async Task<CategoryCode> ResolveCodeAsync(string? requested, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(requested))
            return CategoryCode.Create(
                await codes.NextCategoryCodeAsync(value => categories.CodeExistsAsync(value, ct), ct));

        var code = CategoryCode.Create(requested);

        return await categories.CodeExistsAsync(code.Value, ct)
            ? throw ApplicationErrors.CategoryCodeTaken()
            : code;
    }
}
