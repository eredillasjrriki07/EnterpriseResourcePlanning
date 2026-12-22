using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using MasterData.Domain.Categories;

namespace MasterData.Application.Categories.Attributes;

public sealed class CreateAttributeHandler(
    IAttributeDefinitionRepository attributes,
    IItemCategoryRepository categories,
    AuditTrail audit,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<CreatedResponse> HandleAsync(CreateAttributeRequest input, CancellationToken ct)
    {
        var categoryIds = (input.ApplicableCategoryIds ?? []).Distinct().ToList();

        if (categoryIds.Count > 0 && !await categories.AllExistAsync(categoryIds, ct))
            throw ApplicationErrors.CategoryNotFound();

        var attribute = AttributeDefinition.Create(
            input.Code,
            input.Label,
            RequestGuard.Defined(input.DataType, "dataType"),
            input.IsRequired,
            categoryIds,
            clock
        );

        if (await attributes.CodeExistsAsync(attribute.Code, ct))
            throw ApplicationErrors.AttributeCodeTaken();

        foreach (var value in input.AllowedValues ?? [])
            attribute.AddAllowedValue(value.Code, value.Label, value.SortOrder, clock);

        attributes.Add(attribute);
        audit.Record("AttributeCreated", AuditSubjects.AttributeDefinition, attribute.Id, new { attribute.Code });

        await uow.SaveChangesAsync(ct);

        return new CreatedResponse(attribute.Id);
    }
}
