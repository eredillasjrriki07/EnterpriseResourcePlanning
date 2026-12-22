using ERP.MasterData.Domain.Common;
using ERP.MasterData.Domain.UoM;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Time;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Domain.UoM;

/// <summary>
/// A family of units that share a dimension (Mass, Length...). Units in the same class convert
/// through their reference factors. Conversions across classes (e.g. a case to each) are
/// explicit UomConversion records.
/// </summary>
public sealed class UomClass : MasterDataAggregateRoot
{
    private readonly List<UnitOfMeasure> _units = [];
    public string ClassCode { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public DimensionType DimensionType { get; private set; }
    public ActiveStatus Status { get; private set; }

    public IReadOnlyCollection<UnitOfMeasure> Units => _units.AsReadOnly();
    public UnitOfMeasure ReferenceUnit => _units.Single(u => u.IsReferenceUnit);

    private UomClass() { }

    private UomClass(string classCode, string name, DimensionType dimension, DateTimeOffset now)
        : base(GuidV7.New(), now)
    {
        ClassCode = classCode;
        Name = name;
        DimensionType = dimension;
        Status = ActiveStatus.Active;
    }

    /// <summary>Creates the class together with its reference unit (factor 1).</summary>
    public static UomClass Create(string classCode, string name, DimensionType dimension, string referenceUnitCode, string referenceUnitName, string? referenceUnitSymbol, int decimalPrecision, bool isStandard, IClock clock)
    {
        var now = clock.UtcNow;
        var uomClass = new UomClass(Guard.Code(classCode, "Class code", 20), Guard.Text(name, "Class name", 100), dimension, now);

        var unit = UnitOfMeasure.Create(uomClass.Id, dimension, UomCode.Create(referenceUnitCode), referenceUnitName, referenceUnitSymbol, 1m, decimalPrecision, isReference: true, isStandard);
        uomClass._units.Add(unit);

        uomClass.Raise(new UnitOfMeasureChanged(GuidV7.New(), now, uomClass.Id, unit.Id, unit.Code.Value, ChangeKind.Created));
        return uomClass;
    }

    public void Rename(string name, IClock clock)
    {
        EnsureActive();
        Name = Guard.Text(name, "Class name", 100);
        Touch(clock.UtcNow);
    }

    public Guid AddUnit(string code, string name, string? symbol, decimal referenceFactor, int decimalPrecision, bool isStandard, IClock clock)
    {
        EnsureActive();
        var uomCode = UomCode.Create(code);
        if (_units.Any(u => u.Code == uomCode)) throw MasterDataErrors.UnitDuplicate();

        var unit = UnitOfMeasure.Create(Id, DimensionType, uomCode, name, symbol, referenceFactor, decimalPrecision, isReference: false, isStandard);
        _units.Add(unit);

        Touch(clock.UtcNow);
        Raise(new UnitOfMeasureChanged(GuidV7.New(), clock.UtcNow, Id, unit.Id, uomCode.Value, ChangeKind.Created));
        return unit.Id;
    }

    /// <summary>The factor of the reference unit is fixed at 1 and ignored here.</summary>
    public void UpdateUnit(Guid unitId, string name, string? symbol, decimal referenceFactor, int decimalPrecision, IClock clock)
    {
        EnsureActive();
        var unit = Find(unitId);
        unit.Update(name, symbol, referenceFactor, decimalPrecision);

        Touch(clock.UtcNow);
        Raise(new UnitOfMeasureChanged(GuidV7.New(), clock.UtcNow, Id, unitId, unit.Code.Value, ChangeKind.Updated));
    }

    /// <summary>Usage checks (items still using the unit) belong to the handler.</summary>
    public void DeactivateUnit(Guid unitId, IClock clock)
    {
        var unit = Find(unitId);
        if (unit.Status == ActiveStatus.Inactive) return;
        if (unit.IsReferenceUnit && _units.Any(u => !u.IsReferenceUnit && u.Status == ActiveStatus.Active))
            throw MasterDataErrors.ReferenceUnitProtected();

        unit.SetStatus(ActiveStatus.Inactive);
        Touch(clock.UtcNow);
        Raise(new UnitOfMeasureChanged(GuidV7.New(), clock.UtcNow, Id, unitId, unit.Code.Value, ChangeKind.Updated));
    }

    public void ReactivateUnit(Guid unitId, IClock clock)
    {
        EnsureActive();
        var unit = Find(unitId);
        if (unit.Status == ActiveStatus.Active) return;

        unit.SetStatus(ActiveStatus.Active);
        Touch(clock.UtcNow);
        Raise(new UnitOfMeasureChanged(GuidV7.New(), clock.UtcNow, Id, unitId, unit.Code.Value, ChangeKind.Updated));
    }

    public void Deactivate(IClock clock)
    {
        Status = ActiveStatus.Inactive;
        Touch(clock.UtcNow);
    }

    public void Reactivate(IClock clock)
    {
        Status = ActiveStatus.Active;
        Touch(clock.UtcNow);
    }

    /// <summary>Converts within the class through reference factors. Rounded to the target's precision.</summary>
    public decimal Convert(decimal quantity, Guid fromUnitId, Guid toUnitId)
    {
        var from = Find(fromUnitId);
        var to = Find(toUnitId);
        return Math.Round(quantity * from.ReferenceFactor / to.ReferenceFactor, to.DecimalPrecision, MidpointRounding.AwayFromZero);
    }

    private UnitOfMeasure Find(Guid unitId) =>
        _units.FirstOrDefault(u => u.Id == unitId) ?? throw MasterDataErrors.UnitNotFound();

    private void EnsureActive()
    {
        if (Status != ActiveStatus.Active) throw MasterDataErrors.UomClassInactive();
    }
}