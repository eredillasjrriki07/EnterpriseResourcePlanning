namespace MasterData.Contracts.Directories;

public sealed record ItemUnits(
    Guid BaseUomId,
    Guid? SalesUomId,
    Guid? PurchaseUomId,
    IReadOnlyCollection<Guid> AllowedUomIds
);

public sealed record ItemSummary(
    Guid Id,
    string Code,
    string Name,
    ItemKind Kind,
    bool IsActive,
    Guid? CategoryId,
    bool IsSellable,
    bool IsPurchasable,
    bool IsStockTracked,
    ItemUnits? Units
);

// Read-only. Inactive items still resolve, so old documents keep working.
public interface IItemDirectory
{
    Task<ItemSummary?> GetAsync(Guid itemId, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, ItemSummary>> GetManyAsync(IEnumerable<Guid> itemIds, CancellationToken ct);
    Task<ItemSummary?> FindByCodeAsync(string itemCode, CancellationToken ct);

    // GTIN or barcode, for scanning
    Task<ItemSummary?> FindByBarcodeAsync(string barcode, CancellationToken ct);
}
