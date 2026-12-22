using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using MasterData.Domain.Common;

namespace MasterData.Application.Categories.Attributes;

public sealed class SetAttributeStatusHandler(
    IAttributeDefinitionRepository attributes,
    AuditTrail audit,
    IClock clock,
    IUnitOfWork uow
)
{
    public Task DeactivateAsync(Guid attributeId, CancellationToken ct) => SetAsync(attributeId, ActiveStatus.Inactive, ct);
    public Task ReactivateAsync(Guid attributeId, CancellationToken ct) => SetAsync(attributeId, ActiveStatus.Active, ct);

    private async Task SetAsync(Guid attributeId, ActiveStatus status, CancellationToken ct)
    {
        var attribute = await attributes.GetByIdAsync(attributeId, ct)
            ?? throw ApplicationErrors.AttributeNotFound();

        if (attribute.Status == status)
            return;

        if (status == ActiveStatus.Active) attribute.Reactivate(clock);
        else attribute.Deactivate(clock);

        audit.Record(
            status == ActiveStatus.Active ? "AttributeReactivated" : "AttributeDeactivated",
            AuditSubjects.AttributeDefinition, attribute.Id);

        await uow.SaveChangesAsync(ct);
    }
}
