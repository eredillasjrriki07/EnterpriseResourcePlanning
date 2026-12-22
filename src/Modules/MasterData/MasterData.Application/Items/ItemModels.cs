using MasterData.Application.Common;
using MasterData.Domain.Common;
using MasterData.Domain.Items;

namespace MasterData.Application.Items;

public sealed record UnitProfileInput(
    Guid BaseUomId,
    Guid? SalesUomId,
    Guid? PurchaseUomId,
    IReadOnlyList<Guid>? AllowedUomIds
)
{
    public ItemUnitProfile ToProfile() => ItemUnitProfile.Create(BaseUomId, SalesUomId, PurchaseUomId, AllowedUomIds);
}

public sealed record ItemIdentifierInput(ItemIdentifierType Type, string Value, string? Scope, bool IsPrimary)
{
    public ItemIdentifierData ToData() => new(RequestGuard.Defined(Type, "type"), Value, Scope, IsPrimary);
}

public sealed record ItemConversionInput(Guid FromUomId, Guid ToUomId, decimal Numerator, decimal Denominator, string? Label);

public sealed record CreateItemRequest(
    string? ItemCode,            // empty = generated (ITM-000001)
    string Name,
    string? Description,
    ItemType ItemType,
    Guid? CategoryId,
    bool IsSellable,
    bool IsPurchasable,
    UnitProfileInput? Units,     // required for stocked items
    IReadOnlyList<ItemConversionInput>? Conversions,
    IReadOnlyList<ItemIdentifierInput>? Identifiers,
    IReadOnlyDictionary<string, string?>? Attributes // attribute code -> value
);

public sealed record CreateItemResponse(Guid ItemId, string ItemCode);

public sealed record UpdateItemRequest(
    string? ItemCode,            // empty = keep the current code
    string Name,
    string? Description,
    Guid? CategoryId,
    bool IsSellable,
    bool IsPurchasable,
    IReadOnlyDictionary<string, string?>? Attributes, // needed when the new category requires more attributes
    string Version
);

// All optional: fixes for what stopped being valid while the item was inactive,
// because an inactive item can't be edited
public sealed record ReactivateItemRequest(
    Guid? NewCategoryId,
    UnitProfileInput? Units,
    IReadOnlyDictionary<string, string?>? Attributes
);

public sealed record SetUnitProfileRequest(UnitProfileInput Units, string Version);
public sealed record SetItemAttributesRequest(IReadOnlyDictionary<string, string?> Attributes, string Version); // null value = clear

public sealed record CreateSupplierReferenceRequest(
    Guid SupplierPartnerId,
    string SupplierItemCode,
    string? SupplierDescription,
    bool IsPreferred,
    Guid? DefaultPurchaseUomId,
    int? LeadTimeDays
);

public sealed record UpdateSupplierReferenceRequest(
    string SupplierItemCode,
    string? SupplierDescription,
    bool IsPreferred,
    Guid? DefaultPurchaseUomId,
    int? LeadTimeDays,
    string Version
);
