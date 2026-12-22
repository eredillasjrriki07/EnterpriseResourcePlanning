using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using MasterData.Domain.Items;

namespace MasterData.Application.Items.SupplierReferences;

public sealed class UpdateSupplierReferenceHandler(
    ISupplierItemReferenceRepository references,
    IItemRepository items,
    SupplierReferenceRules rules,
    AuditTrail audit,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid itemId, Guid referenceId, UpdateSupplierReferenceRequest input, CancellationToken ct)
    {
        var reference = await references.GetByIdAsync(referenceId, ct);

        if (reference is null || reference.ItemId != itemId)
            throw ApplicationErrors.SupplierReferenceNotFound();

        var item = await items.GetByIdAsync(itemId, ct)
            ?? throw ApplicationErrors.ItemNotFound();

        references.SetExpectedVersion(reference, input.Version);

        var before = Snapshot(reference);

        reference.Update(
            input.SupplierItemCode,
            input.SupplierDescription,
            input.IsPreferred,
            input.DefaultPurchaseUomId,
            input.LeadTimeDays,
            clock
        );

        await rules.EnforceAsync(reference, item, ct);

        audit.Record("SupplierReferenceUpdated", AuditSubjects.SupplierItemReference, reference.Id,
            new { before, after = Snapshot(reference) });

        await uow.SaveChangesAsync(ct);
    }

    private static object Snapshot(SupplierItemReference r) =>
        new { r.SupplierItemCode, r.SupplierDescription, r.IsPreferred, r.DefaultPurchaseUomId, r.LeadTimeDays };
}
