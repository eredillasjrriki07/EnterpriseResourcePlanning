using ERP.MasterData.Domain.Common;
using ERP.MasterData.Domain.Errors;
using System.Text.RegularExpressions;

namespace ERP.MasterData.Domain.UoM;

public sealed partial class UomCode : CodeValueObject
{
    private UomCode(string value) : base(value) { }

    public static UomCode Create(string? raw)
    {
        var v = raw?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(v) || !Pattern().IsMatch(v)) throw MasterDataErrors.InvalidCode("Unit code");
        return new UomCode(v);
    }

    [GeneratedRegex(@"^[A-Z0-9]{1,10}$")]
    private static partial Regex Pattern();
}
