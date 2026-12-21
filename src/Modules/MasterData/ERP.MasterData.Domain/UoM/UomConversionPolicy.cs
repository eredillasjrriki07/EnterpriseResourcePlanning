using ERP.MasterData.Domain.Errors;

namespace ERP.MasterData.Domain.UoM;

/// <summary>Cross-record rules for conversions that no single conversion can check on its own.</summary>
public static class UomConversionPolicy
{
    public static void EnsureNoConflict(UomConversion candidate, IEnumerable<UomConversion> existing)
    {
        foreach (var other in existing)
        {
            if (other.Id == candidate.Id) continue;
            if (!Overlaps(candidate, other)) continue;

            var sameDirection = other.FromUomId == candidate.FromUomId && other.ToUomId == candidate.ToUomId;
            var reverse = other.FromUomId == candidate.ToUomId && other.ToUomId == candidate.FromUomId;

            if (sameDirection) throw MasterDataErrors.UomConversionOverlap();

            // Reciprocal: (n1/d1) * (n2/d2) must equal 1, compared without division to stay exact.
            if (reverse && candidate.Numerator * other.Numerator != candidate.Denominator * other.Denominator)
                throw MasterDataErrors.UomConversionInconsistent();
        }
    }

    private static bool Overlaps(UomConversion a, UomConversion b)
    {
        var aEnd = a.EffectiveTo ?? DateOnly.MaxValue;
        var bEnd = b.EffectiveTo ?? DateOnly.MaxValue;
        return a.EffectiveFrom <= bEnd && b.EffectiveFrom <= aEnd;
    }
}
