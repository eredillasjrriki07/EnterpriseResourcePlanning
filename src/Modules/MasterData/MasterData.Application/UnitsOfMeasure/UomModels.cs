using MasterData.Domain.Common;

namespace MasterData.Application.UnitsOfMeasure;

// ---------- Requests ----------

public sealed record CreateUomClassRequest(
    string ClassCode,
    string Name,
    DimensionType DimensionType,
    string ReferenceUnitCode,
    string ReferenceUnitName,
    string? ReferenceUnitSymbol,
    int DecimalPrecision,
    bool IsStandard
);

public sealed record RenameUomClassRequest(string Name, string Version);

public sealed record AddUnitRequest(
    string Code,
    string Name,
    string? Symbol,
    decimal ReferenceFactor,     // how many reference units one of this unit equals
    int DecimalPrecision,
    bool IsStandard
);

public sealed record UpdateUnitRequest(
    string Name,
    string? Symbol,
    decimal ReferenceFactor,
    int DecimalPrecision,
    string Version               // the version of the unit's class
);

public sealed record CreateConversionRequest(
    Guid FromUomId,
    Guid ToUomId,
    decimal Numerator,           // 1 From = Numerator / Denominator To
    decimal Denominator,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo
);

public sealed record ConversionReplacement(decimal Numerator, decimal Denominator, DateOnly? EffectiveTo);

// The replacement, if any, starts the day after EndDate
public sealed record RetireConversionRequest(DateOnly EndDate, ConversionReplacement? Replacement, string Version);
public sealed record RetireConversionResponse(Guid? ReplacementId);

// ---------- Results ----------

public sealed record UomClassDetails(
    Guid Id,
    string ClassCode,
    string Name,
    DimensionType DimensionType,
    ActiveStatus Status,
    IReadOnlyList<UnitDetails> Units,
    string Version
);

public sealed record UnitDetails(
    Guid Id,
    string Code,
    string Name,
    string? Symbol,
    decimal ReferenceFactor,
    int DecimalPrecision,
    bool IsReferenceUnit,
    bool IsStandard,
    ActiveStatus Status
);

public sealed record UomConversionDetails(
    Guid Id,
    Guid FromUomId,
    string FromUomCode,
    Guid ToUomId,
    string ToUomCode,
    decimal Numerator,
    decimal Denominator,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    ConversionStatus Status,
    string Version
);

public sealed record UomUnitInfo(Guid Id, string Code, Guid UomClassId, bool IsActive);
