using MasterData.Application.Abstractions;
using MasterData.Application.UnitsOfMeasure;
using MasterData.Domain.Errors;
using MasterData.Domain.Items;
using MasterData.Domain.UoM;

namespace MasterData.Application.Common;

// The Domain port is synchronous, so everything it needs is loaded up front.
public sealed class UomCompatibility(
    IReadOnlyDictionary<Guid, UomUnitInfo> units,
    IReadOnlyCollection<UomConversion> conversions
) : IUomCompatibility
{
    public bool CanConvert(Guid fromUomId, Guid toUomId, DateOnly asOf)
    {
        if (fromUomId == toUomId)
            return true;

        // Same class: the reference factors connect them
        if (units.TryGetValue(fromUomId, out var from) &&
            units.TryGetValue(toUomId, out var to) &&
            from.UomClassId == to.UomClassId)
            return true;

        // Otherwise an effective conversion, in either direction
        return conversions.Any(c =>
            c.IsEffectiveOn(asOf) &&
            (c.FromUomId == fromUomId && c.ToUomId == toUomId ||
             c.FromUomId == toUomId && c.ToUomId == fromUomId));
    }

    public void EnsureActive(IEnumerable<Guid> uomIds)
    {
        foreach (var id in uomIds)
        {
            if (!units.TryGetValue(id, out var unit)) throw MasterDataErrors.UnitNotFound();
            if (!unit.IsActive) throw MasterDataErrors.UnitInactive();
        }
    }

    public UomCompatibility With(UomConversion conversion) => new(units, [.. conversions, conversion]);
}

public sealed class UomCompatibilityLoader(IUomQueries queries, IUomConversionRepository conversions)
{
    public async Task<UomCompatibility> LoadAsync(IReadOnlyCollection<Guid> uomIds, CancellationToken ct)
    {
        if (uomIds.Count == 0)
            return new UomCompatibility(new Dictionary<Guid, UomUnitInfo>(), []);

        var units = await queries.GetUnitsAsync(uomIds, ct);
        var among = await conversions.GetAmongAsync(uomIds, ct);

        return new UomCompatibility(units.ToDictionary(unit => unit.Id), among);
    }
}
