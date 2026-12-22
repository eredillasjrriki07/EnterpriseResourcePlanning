using ERP.MasterData.Domain.Common;
using ERP.MasterData.Domain.UoM;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Domain.UoM;

/// <summary>
/// ReferenceFactor is how many reference units one of this unit equals
/// (e.g. reference = gram, kilogram = 1000). The reference unit itself has factor 1.
/// </summary>
public sealed class UnitOfMeasure : Entity<Guid>
{
    public Guid UomClassId { get; private set; }
    public DimensionType DimensionType { get; private set; }
    public UomCode Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Symbol { get; private set; }
    public decimal ReferenceFactor { get; private set; }
    public int DecimalPrecision { get; private set; }
    public bool IsReferenceUnit { get; private set; }
    public bool IsStandard { get; private set; }
    public ActiveStatus Status { get; private set; }

    private UnitOfMeasure() { }

    private UnitOfMeasure(Guid classId, DimensionType dimension, UomCode code, string name, string? symbol, decimal referenceFactor, int decimalPrecision, bool isReference, bool isStandard) : base(GuidV7.New())
    {
        UomClassId = classId;
        DimensionType = dimension;
        Code = code;
        IsReferenceUnit = isReference;
        IsStandard = isStandard;
        Status = ActiveStatus.Active;
        Apply(name, symbol, referenceFactor, decimalPrecision);
    }

    internal static UnitOfMeasure Create(Guid classId, DimensionType dimension, UomCode code, string name, string? symbol, decimal referenceFactor, int decimalPrecision, bool isReference, bool isStandard) => 
        new(classId, dimension, code, name, symbol, referenceFactor, decimalPrecision, isReference, isStandard);

    internal void Update(string name, string? symbol, decimal referenceFactor, int decimalPrecision) =>
        Apply(name, symbol, IsReferenceUnit ? 1m : referenceFactor, decimalPrecision);

    internal void SetStatus(ActiveStatus status) => Status = status;

    private void Apply(string name, string? symbol, decimal referenceFactor, int decimalPrecision)
    {
        if (referenceFactor <= 0) throw MasterDataErrors.InvalidFactor();
        if (decimalPrecision is < 0 or > 6) throw MasterDataErrors.InvalidPrecision();

        Name = Guard.Text(name, "Unit name", 100);
        Symbol = Guard.OptionalText(symbol, "Symbol", 10);
        ReferenceFactor = referenceFactor;
        DecimalPrecision = decimalPrecision;
    }
}