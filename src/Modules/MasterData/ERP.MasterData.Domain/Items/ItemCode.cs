using ERP.MasterData.Domain.Common;
using ERP.MasterData.Domain.Errors;
using System.Text.RegularExpressions;

namespace ERP.MasterData.Domain.Items;

/// <summary>Generated (ITM-000001) or a business SKU, depending on configuration (spec 6.1).</summary>
public sealed partial class ItemCode : CodeValueObject
{
    private ItemCode(string value) : base(value) { }

    public static ItemCode Create(string? raw)
    {
        var v = raw?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(v) || !Pattern().IsMatch(v)) throw MasterDataErrors.InvalidCode("Item code");
        return new ItemCode(v);
    }

    [GeneratedRegex(@"^[A-Z0-9][A-Z0-9\-_./]{0,39}$")]
    private static partial Regex Pattern();
}