namespace MasterData.Contracts.Directories;

public sealed record UomSummary(
    Guid Id,
    string Code,
    string Name,
    string? Symbol,
    int DecimalPrecision,
    bool IsActive
);

// ItemId is optional. When it is set, the item's own packaging conversion wins (1 CASE = 12 EA).
public sealed record UomConversionQuery(
    decimal Quantity,
    Guid FromUomId,
    Guid ToUomId,
    DateOnly AsOf,
    Guid? ItemId = null
);

// Keep Numerator and Denominator on the posted line: history must not change when a conversion does.
public sealed record UomConversionResult(
    decimal Quantity,
    decimal Numerator,
    decimal Denominator
);

public interface IUomDirectory
{
    Task<UomSummary?> GetAsync(Guid uomId, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, UomSummary>> GetManyAsync(IEnumerable<Guid> uomIds, CancellationToken ct);
    Task<UomSummary?> FindByCodeAsync(string uomCode, CancellationToken ct);

    // Null when nothing connects the two units on that date
    Task<UomConversionResult?> ConvertAsync(UomConversionQuery query, CancellationToken ct);
}
