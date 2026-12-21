using ERP.MasterData.Domain.Common;
using ERP.MasterData.Domain.Errors;
using System.Text.RegularExpressions;

namespace ERP.MasterData.Domain.BusinessPartners;

/// <summary>Server-generated, e.g. BP-000001 (spec 6.1).</summary>
public sealed partial class PartnerCode : CodeValueObject
{
    private PartnerCode(string value) : base(value) { }

    public static PartnerCode Create(string? raw)
    {
        var v = raw?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(v) || !Pattern().IsMatch(v)) throw MasterDataErrors.InvalidCode("Partner code");
        return new PartnerCode(v);
    }

    [GeneratedRegex(@"^[A-Z0-9][A-Z0-9\-]{1,19}$")]
    private static partial Regex Pattern();
}