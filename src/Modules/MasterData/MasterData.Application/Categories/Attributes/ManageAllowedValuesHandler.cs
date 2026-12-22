using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;

namespace MasterData.Application.Categories.Attributes;

public sealed class ManageAllowedValuesHandler(
    IAttributeDefinitionRepository attributes,
    AuditTrail audit,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task AddAsync(Guid attributeId, AddAllowedValueRequest input, CancellationToken ct)
    {
        var attribute = await attributes.GetByIdAsync(attributeId, ct)
            ?? throw ApplicationErrors.AttributeNotFound();

        attribute.AddAllowedValue(input.Code, input.Label, input.SortOrder, clock);
        audit.Record("AttributeValueAdded", AuditSubjects.AttributeDefinition, attribute.Id, new { input.Code });

        await uow.SaveChangesAsync(ct);
    }

    // The code never changes, because items store it. Set IsActive to false to retire a value.
    public async Task UpdateAsync(Guid attributeId, string valueCode, UpdateAllowedValueRequest input, CancellationToken ct)
    {
        var attribute = await attributes.GetByIdAsync(attributeId, ct)
            ?? throw ApplicationErrors.AttributeNotFound();

        attributes.SetExpectedVersion(attribute, input.Version);

        attribute.UpdateAllowedValue(valueCode, input.Label, input.SortOrder, input.IsActive, clock);
        audit.Record("AttributeValueUpdated", AuditSubjects.AttributeDefinition, attribute.Id,
            new { Code = valueCode, input.Label, input.IsActive });

        await uow.SaveChangesAsync(ct);
    }
}
