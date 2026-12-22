namespace MasterData.Contracts.UsageChecks;

public enum MasterDataRecordType
{
    BusinessPartner,
    CustomerRole,       // the id is the business partner's id
    SupplierRole,       // the id is the business partner's id
    Item,
    ItemCategory,
    UnitOfMeasure,
    UomConversion
}

// HasOpenReferences: open documents use the record, so it can't be deactivated.
// HasAnyReferences: any document (open or posted) uses it, so its code and meaning are locked.
public sealed record MasterDataUsage(bool HasOpenReferences, bool HasAnyReferences)
{
    public static readonly MasterDataUsage None = new(false, false);
}

// Implemented by Purchasing, Sales, Inventory... Master Data calls every registered check
// and never reads another module's tables. Return MasterDataUsage.None for types you don't use.
public interface IMasterDataUsageCheck
{
    Task<MasterDataUsage> CheckAsync(MasterDataRecordType type, Guid recordId, CancellationToken ct);
}
