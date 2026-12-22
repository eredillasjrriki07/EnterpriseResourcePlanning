using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Time;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Domain.UoM;

/// <summary>
/// Explicit, directional, effective-dated conversion: 1 From = (Numerator / Denominator) To.
/// There are no edit methods on purpose. A referenced conversion is retired and replaced,
/// never changed (spec 4.6), so history stays reproducible.
/// </summary>
public sealed class UomConversion : MasterDataAggregateRoot
{
    public Guid FromUomId { get; private set; }
    public Guid ToUomId { get; private set; }
    public decimal Numerator { get; private set; }
    public decimal Denominator { get; private set; }
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }
    public ConversionStatus Status { get; private set; }

    private UomConversion() { }

    private UomConversion(Guid fromUomId, Guid toUomId, decimal numerator, decimal denominator, DateOnly effectiveFrom, DateOnly? effectiveTo, DateTimeOffset now) : base(GuidV7.New(), now)
    {
        FromUomId = fromUomId;
        ToUomId = toUomId;
        Numerator = numerator;
        Denominator = denominator;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        Status = ConversionStatus.Active;
    }

    public decimal Factor => Numerator / Denominator;

    /// <param name="existing">All conversions between the same two units in either direction, loaded by the handler.</param>
    public static UomConversion Create(UnitOfMeasure from, UnitOfMeasure to, decimal numerator, decimal denominator, DateOnly effectiveFrom, DateOnly? effectiveTo, IEnumerable<UomConversion> existing, IClock clock)
    {
        if (from.Id == to.Id) throw MasterDataErrors.UomConversionSameUnit();
        if (from.DimensionType != to.DimensionType) throw MasterDataErrors.UomIncompatibleDimensions();
        if (from.Status != ActiveStatus.Active || to.Status != ActiveStatus.Active) throw MasterDataErrors.UnitInactive();
        if (numerator <= 0 || denominator <= 0) throw MasterDataErrors.InvalidFactor();
        Guard.DateRange(effectiveFrom, effectiveTo);

        var now = clock.UtcNow;
        var conversion = new UomConversion(from.Id, to.Id, numerator, denominator, effectiveFrom, effectiveTo, now);
        UomConversionPolicy.EnsureNoConflict(conversion, existing);

        conversion.Raise(new UomConversionChanged(GuidV7.New(), now, conversion.Id, from.Id, to.Id, ChangeKind.Created));
        return conversion;
    }

    public bool IsEffectiveOn(DateOnly date) =>
        date >= EffectiveFrom && (EffectiveTo is null || date <= EffectiveTo.Value);

    /// <summary>Ends the conversion on <paramref name="endDate"/>. Replacement is a new conversion starting the next day.</summary>
    public void Retire(DateOnly endDate, IClock clock)
    {
        if (Status == ConversionStatus.Retired) throw MasterDataErrors.UomConversionAlreadyRetired();
        Guard.DateRange(EffectiveFrom, endDate);
        if (EffectiveTo is not null && endDate > EffectiveTo.Value) endDate = EffectiveTo.Value;

        EffectiveTo = endDate;
        Status = ConversionStatus.Retired;
        Touch(clock.UtcNow);
        Raise(new UomConversionChanged(GuidV7.New(), clock.UtcNow, Id, FromUomId, ToUomId, ChangeKind.Updated));
    }

    public decimal Apply(decimal quantity, int targetPrecision) =>
        Math.Round(quantity * Numerator / Denominator, targetPrecision, MidpointRounding.AwayFromZero);
}