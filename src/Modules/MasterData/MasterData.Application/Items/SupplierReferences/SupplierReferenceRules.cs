using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Errors;
using MasterData.Domain.Items;

namespace MasterData.Application.Items.SupplierReferences;

// The rules that span several references. Shared by create and update.
public sealed class SupplierReferenceRules(ISupplierItemReferenceRepository references, IClock clock)
{
    public async Task EnforceAsync(SupplierItemReference reference, Item item, CancellationToken ct)
    {
        // The purchase unit must be one the item can be bought in
        if (reference.DefaultPurchaseUomId is { } uomId &&
            item.UnitProfile?.AllowedUomIds.Contains(uomId) != true)
            throw MasterDataErrors.UomCannotConvert(uomId);

        if (await references.SupplierCodeExistsAsync(reference.SupplierPartnerId, reference.SupplierItemCode, reference.Id, ct))
            throw ApplicationErrors.SupplierItemCodeTaken();

        // One preferred supplier per item: the newest choice wins
        if (reference.IsPreferred)
            foreach (var other in await references.GetPreferredForItemAsync(item.Id, ct))
                if (other.Id != reference.Id)
                    other.ClearPreferred(clock);
    }
}
