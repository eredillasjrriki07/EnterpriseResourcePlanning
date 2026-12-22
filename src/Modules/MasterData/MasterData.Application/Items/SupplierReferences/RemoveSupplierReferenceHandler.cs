using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;

namespace MasterData.Application.Items.SupplierReferences;

public sealed class RemoveSupplierReferenceHandler(
    ISupplierItemReferenceRepository references,
    AuditTrail audit,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid itemId, Guid referenceId, CancellationToken ct)
    {
        var reference = await references.GetByIdAsync(referenceId, ct);

        if (reference is null || reference.ItemId != itemId)
            throw ApplicationErrors.SupplierReferenceNotFound();

        references.Remove(reference);
        audit.Record("SupplierReferenceRemoved", AuditSubjects.SupplierItemReference, reference.Id,
            new { reference.ItemId, reference.SupplierPartnerId, reference.SupplierItemCode });

        await uow.SaveChangesAsync(ct);
    }
}
