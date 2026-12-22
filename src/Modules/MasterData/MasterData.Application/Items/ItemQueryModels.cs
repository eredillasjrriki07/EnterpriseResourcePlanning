using MasterData.Application.Common;
using MasterData.Domain.Common;

namespace MasterData.Application.Items;

public enum ItemSortField { ItemCode, Name, UpdatedAt }

public sealed record SearchItemsRequest(
    string? Text,                // code, name, description or identifier
    ItemStatus? Status,
    ItemType? ItemType,
    Guid? CategoryId,            // includes the categories below it
    Guid? UomId,
    bool? IsSellable,
    bool? IsPurchasable,
    bool? IsStockTracked,
    DateTimeOffset? UpdatedFrom,
    DateTimeOffset? UpdatedTo,
    string? SortBy,
    bool Descending,
    int? Page,
    int? Size
);

public sealed record ItemSearch(
    string? Text,
    ItemStatus? Status,
    ItemType? ItemType,
    Guid? CategoryId,
    Guid? UomId,
    bool? IsSellable,
    bool? IsPurchasable,
    bool? IsStockTracked,
    DateTimeOffset? UpdatedFrom,
    DateTimeOffset? UpdatedTo,
    ItemSortField SortBy,
    bool Descending,
    PageRequest Page
);

public sealed record ItemListItem(
    Guid Id,
    string ItemCode,
    string Name,
    ItemType ItemType,
    ItemStatus Status,
    string? CategoryName,
    string? BaseUomCode,
    bool IsSellable,
    bool IsPurchasable,
    bool IsStockTracked,
    DateTimeOffset UpdatedAt
);

public sealed record ItemDetails(
    Guid Id,
    string ItemCode,
    string Name,
    string? Description,
    ItemType ItemType,
    ItemStatus Status,
    Guid? CategoryId,
    string? CategoryName,
    bool IsSellable,
    bool IsPurchasable,
    bool IsStockTracked,
    ItemUnitDetails? Units,
    IReadOnlyList<ItemConversionDetails> Conversions,
    IReadOnlyList<ItemIdentifierDetails> Identifiers,
    IReadOnlyList<ItemAttributeDetails> Attributes,
    IReadOnlyList<SupplierReferenceDetails> SupplierReferences,
    DateTimeOffset CreatedAt,
    Guid? CreatedBy,
    DateTimeOffset UpdatedAt,
    Guid? UpdatedBy,
    string Version               // send this back in every update of the item
);

public sealed record ItemUnitDetails(Guid BaseUomId, Guid? SalesUomId, Guid? PurchaseUomId, IReadOnlyList<Guid> AllowedUomIds);
public sealed record ItemConversionDetails(Guid Id, Guid FromUomId, Guid ToUomId, decimal Numerator, decimal Denominator, string? Label);
public sealed record ItemIdentifierDetails(Guid Id, ItemIdentifierType Type, string Value, string Scope, bool IsPrimary);
public sealed record ItemAttributeDetails(Guid AttributeDefinitionId, string Code, string Label, AttributeDataType DataType, string Value);

public sealed record SupplierReferenceDetails(
    Guid Id,
    Guid SupplierPartnerId,
    string SupplierName,
    string SupplierItemCode,
    string? SupplierDescription,
    bool IsPreferred,
    Guid? DefaultPurchaseUomId,
    int? LeadTimeDays,
    string Version
);
