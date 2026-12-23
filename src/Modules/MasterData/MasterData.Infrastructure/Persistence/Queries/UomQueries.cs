using MasterData.Application.Abstractions;
using MasterData.Application.UnitsOfMeasure;
using MasterData.Domain.Common;
using MasterData.Domain.UoM;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Queries;

public sealed class UomQueries(MasterDataDbContext db) : IUomQueries
{
    public async Task<IReadOnlyList<UomClassDetails>> GetClassesAsync(bool includeInactive, CancellationToken ct)
    {
        var rows = await db.UomClasses
            .AsNoTracking()
            .Include(c => c.Units)
            .Where(c => includeInactive || c.Status == ActiveStatus.Active)
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Select(c => new { Class = c, Version = EF.Property<uint>(c, "xmin") })
            .ToListAsync(ct);

        return rows.Select(row => ToDetails(row.Class, row.Version, includeInactive)).ToList();
    }

    public async Task<UomClassDetails?> GetClassAsync(Guid id, CancellationToken ct)
    {
        var row = await db.UomClasses
            .AsNoTracking()
            .Include(c => c.Units)
            .Where(c => c.Id == id)
            .Select(c => new { Class = c, Version = EF.Property<uint>(c, "xmin") })
            .FirstOrDefaultAsync(ct);

        return row is null ? null : ToDetails(row.Class, row.Version, includeInactive: true);
    }

    public async Task<IReadOnlyList<UomConversionDetails>> GetConversionsAsync(
        Guid? uomId, DateOnly? effectiveOn, CancellationToken ct)
    {
        var query = db.UomConversions.AsNoTracking();

        if (uomId is { } unit)
            query = query.Where(c => c.FromUomId == unit || c.ToUomId == unit);

        // A retired conversion still counts until its end date
        if (effectiveOn is { } date)
            query = query.Where(c => c.EffectiveFrom <= date && (c.EffectiveTo == null || c.EffectiveTo >= date));

        return await query
            .Join(db.UnitsOfMeasure, c => c.FromUomId, u => u.Id, (c, from) => new { Conversion = c, From = from.Code.Value })
            .Join(db.UnitsOfMeasure, x => x.Conversion.ToUomId, u => u.Id, (x, to) => new { x.Conversion, x.From, To = to.Code.Value })
            .OrderBy(x => x.From)
            .ThenBy(x => x.To)
            .ThenByDescending(x => x.Conversion.EffectiveFrom)
            .ThenBy(x => x.Conversion.Id)
            .Select(x => new UomConversionDetails(
                x.Conversion.Id,
                x.Conversion.FromUomId,
                x.From,
                x.Conversion.ToUomId,
                x.To,
                x.Conversion.Numerator,
                x.Conversion.Denominator,
                x.Conversion.EffectiveFrom,
                x.Conversion.EffectiveTo,
                x.Conversion.Status,
                EF.Property<uint>(x.Conversion, "xmin").ToString()))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<UomUnitInfo>> GetUnitsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct) =>
        await db.UnitsOfMeasure
            .AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .Join(db.UomClasses, u => u.UomClassId, c => c.Id, (u, c) => new UomUnitInfo(
                u.Id,
                u.Code.Value,
                u.UomClassId,
                u.Status == ActiveStatus.Active && c.Status == ActiveStatus.Active))
            .ToListAsync(ct);

    public Task<Guid?> FindUnitIdByCodeAsync(string code, CancellationToken ct)
    {
        var normalized = code.Trim().ToUpperInvariant();

        return db.UnitsOfMeasure
            .AsNoTracking()
            .Where(u => u.Code.Value == normalized)
            .Select(u => (Guid?)u.Id)
            .FirstOrDefaultAsync(ct);
    }

    private static UomClassDetails ToDetails(UomClass uomClass, uint version, bool includeInactive) => new(
        uomClass.Id,
        uomClass.ClassCode,
        uomClass.Name,
        uomClass.DimensionType,
        uomClass.Status,
        uomClass.Units
            .Where(u => includeInactive || u.Status == ActiveStatus.Active)
            .OrderByDescending(u => u.IsReferenceUnit)   // the reference unit first
            .ThenBy(u => u.ReferenceFactor)
            .ThenBy(u => u.Code.Value, StringComparer.Ordinal)
            .Select(u => new UnitDetails(
                u.Id,
                u.Code.Value,
                u.Name,
                u.Symbol,
                u.ReferenceFactor,
                u.DecimalPrecision,
                u.IsReferenceUnit,
                u.IsStandard,
                u.Status))
            .ToList(),
        version.ToString());
}
