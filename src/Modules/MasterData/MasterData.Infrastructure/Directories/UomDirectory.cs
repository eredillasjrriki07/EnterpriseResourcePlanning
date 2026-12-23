using MasterData.Contracts.Directories;
using MasterData.Domain.Common;
using MasterData.Domain.Items;
using MasterData.Domain.UoM;
using MasterData.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MasterData.Infrastructure.Directories;

public sealed class UomDirectory(MasterDataDbContext db) : IUomDirectory
{
    public async Task<UomSummary?> GetAsync(Guid uomId, CancellationToken ct) =>
        (await FindAsync(u => u.Id == uomId, ct)).FirstOrDefault();

    public async Task<IReadOnlyDictionary<Guid, UomSummary>> GetManyAsync(IEnumerable<Guid> uomIds, CancellationToken ct)
    {
        var ids = uomIds.Distinct().ToList();

        return ids.Count == 0
            ? new Dictionary<Guid, UomSummary>()
            : (await FindAsync(u => ids.Contains(u.Id), ct)).ToDictionary(unit => unit.Id);
    }

    public async Task<UomSummary?> FindByCodeAsync(string uomCode, CancellationToken ct)
    {
        var code = uomCode.Trim().ToUpperInvariant();
        return (await FindAsync(u => u.Code.Value == code, ct)).FirstOrDefault();
    }

    public async Task<UomConversionResult?> ConvertAsync(UomConversionQuery query, CancellationToken ct)
    {
        var item = query.ItemId is { } itemId
            ? await db.Items.AsNoTracking().Include(i => i.UomConversions).FirstOrDefaultAsync(i => i.Id == itemId, ct)
            : null;

        var baseUomId = item?.UnitProfile?.BaseUomId;

        List<Guid> ids = [query.FromUomId, query.ToUomId];
        if (baseUomId is { } id) ids.Add(id);

        var units = await db.UnitsOfMeasure
            .AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, ct);

        if (!units.TryGetValue(query.FromUomId, out var from) || !units.TryGetValue(query.ToUomId, out var to))
            return null;

        var asOf = query.AsOf;
        var conversions = await db.UomConversions
            .AsNoTracking()
            .Where(c => ids.Contains(c.FromUomId) && ids.Contains(c.ToUomId))
            .Where(c => c.EffectiveFrom <= asOf && (c.EffectiveTo == null || c.EffectiveTo >= asOf))
            .ToListAsync(ct);

        var packaging = item?.UomConversions ?? [];
        var factor = Direct(from, to, packaging, conversions);

        // Two packaging units (CASE and PALLET) are usually only connected through the item's base unit
        if (factor is null && baseUomId is { } middleId && units.TryGetValue(middleId, out var middle) &&
            Direct(from, middle, packaging, conversions) is { } first &&
            Direct(middle, to, packaging, conversions) is { } second)
            factor = new Factor(first.Numerator * second.Numerator, first.Denominator * second.Denominator);

        if (factor is not { } found)
            return null;

        var quantity = Math.Round(
            query.Quantity * found.Numerator / found.Denominator, to.DecimalPrecision, MidpointRounding.AwayFromZero);

        return new UomConversionResult(quantity, found.Numerator, found.Denominator);
    }

    // ---------- Helpers ----------

    private readonly record struct Factor(decimal Numerator, decimal Denominator);   // 1 From = Numerator / Denominator To

    // The most specific rule wins: the item's packaging, then a dated conversion, then the class factors
    private static Factor? Direct(
        UnitOfMeasure from,
        UnitOfMeasure to,
        IReadOnlyCollection<ItemUomConversion> packaging,
        IReadOnlyCollection<UomConversion> conversions)
    {
        if (from.Id == to.Id)
            return new Factor(1, 1);

        if (packaging.FirstOrDefault(c => c.FromUomId == from.Id && c.ToUomId == to.Id) is { } pack)
            return new Factor(pack.Numerator, pack.Denominator);

        if (packaging.FirstOrDefault(c => c.FromUomId == to.Id && c.ToUomId == from.Id) is { } packBack)
            return new Factor(packBack.Denominator, packBack.Numerator);

        if (conversions.FirstOrDefault(c => c.FromUomId == from.Id && c.ToUomId == to.Id) is { } general)
            return new Factor(general.Numerator, general.Denominator);

        if (conversions.FirstOrDefault(c => c.FromUomId == to.Id && c.ToUomId == from.Id) is { } generalBack)
            return new Factor(generalBack.Denominator, generalBack.Numerator);

        if (from.UomClassId == to.UomClassId)
            return new Factor(from.ReferenceFactor, to.ReferenceFactor);

        return null;
    }

    private Task<List<UomSummary>> FindAsync(Expression<Func<UnitOfMeasure, bool>> filter, CancellationToken ct) =>
        db.UnitsOfMeasure
            .AsNoTracking()
            .Where(filter)
            .Join(db.UomClasses, u => u.UomClassId, c => c.Id, (u, c) => new UomSummary(
                u.Id,
                u.Code.Value,
                u.Name,
                u.Symbol,
                u.DecimalPrecision,
                u.Status == ActiveStatus.Active && c.Status == ActiveStatus.Active))
            .ToListAsync(ct);
}
