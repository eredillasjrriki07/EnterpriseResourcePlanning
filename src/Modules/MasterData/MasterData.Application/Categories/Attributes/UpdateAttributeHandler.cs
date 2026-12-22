using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;

namespace MasterData.Application.Categories.Attributes;

public sealed class UpdateAttributeHandler(
    IAttributeDefinitionRepository attributes,
    IItemCategoryRepository categories,
    AuditTrail audit,
    IClock clock,
    IUnitOfWork uow
)
{
    // Existing items are not touched. A newly required attribute is asked for on their next attribute edit.
    public async Task HandleAsync(Guid attributeId, UpdateAttributeRequest input, CancellationToken ct)
    {
        var attribute = await attributes.GetByIdAsync(attributeId, ct)
            ?? throw ApplicationErrors.AttributeNotFound();

        attributes.SetExpectedVersion(attribute, input.Version);

        var categoryIds = (input.ApplicableCategoryIds ?? []).Distinct().ToList();

        if (categoryIds.Count > 0 && !await categories.AllExistAsync(categoryIds, ct))
            throw ApplicationErrors.CategoryNotFound();

        var before = new { attribute.Label, attribute.IsRequired, Categories = attribute.ApplicableCategoryIds.ToList() };
        attribute.Update(input.Label, input.IsRequired, categoryIds, clock);

        audit.Record("AttributeUpdated", AuditSubjects.AttributeDefinition, attribute.Id,
            new { before, after = new { attribute.Label, attribute.IsRequired, Categories = categoryIds } });

        await uow.SaveChangesAsync(ct);
    }
}
