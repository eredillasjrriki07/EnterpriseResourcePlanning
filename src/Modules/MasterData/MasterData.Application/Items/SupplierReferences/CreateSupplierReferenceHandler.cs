using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;
using MasterData.Domain.Items;

namespace MasterData.Application.Items.SupplierReferences;

public sealed class CreateSupplierReferenceHandler(
    ISupplierItemReferenceRepository references,
    IItemRepository items,
    IBusinessPartnerRepository partners,
    SupplierReferenceRules rules,
    AuditTrail audit,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<CreatedResponse> HandleAsync(Guid itemId, CreateSupplierReferenceRequest input, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(itemId, ct)
            ?? throw ApplicationErrors.ItemNotFound();

        var supplier = await partners.GetByIdAsync(input.SupplierPartnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        if (supplier.Status != PartyStatus.Active)
            throw MasterDataErrors.PartnerInactive();

        if (await references.ExistsAsync(supplier.Id, item.Id, ct))
            throw ApplicationErrors.SupplierReferenceExists();

        var reference = SupplierItemReference.Create(
            supplier.Id,
            supplier.HasEnabledRole(RoleType.Supplier),
            item.Id,
            item.Status == ItemStatus.Active,
            input.SupplierItemCode,
            input.SupplierDescription,
            input.IsPreferred,
            input.DefaultPurchaseUomId,
            input.LeadTimeDays,
            clock
        );

        await rules.EnforceAsync(reference, item, ct);

        references.Add(reference);
        audit.Record("SupplierReferenceCreated", AuditSubjects.SupplierItemReference, reference.Id,
            new { reference.ItemId, reference.SupplierPartnerId, reference.SupplierItemCode, reference.IsPreferred });

        await uow.SaveChangesAsync(ct);

        return new CreatedResponse(reference.Id);
    }
}
