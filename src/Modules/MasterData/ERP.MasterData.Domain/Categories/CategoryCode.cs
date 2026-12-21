using ERP.MasterData.Domain.Common;
using ERP.MasterData.Domain.Errors;
using System.Text.RegularExpressions;

namespace ERP.MasterData.Domain.Categories;

/// <summary>Server-generated, e.g. CAT-0001 (spec 6.1).</summary>
public sealed partial class CategoryCode : CodeValueObject
{
    private CategoryCode(string value) : base(value) { }

    public static CategoryCode Create(string? raw)
    {
        var v = raw?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(v) || !Pattern().IsMatch(v)) throw MasterDataErrors.InvalidCode("Category code");
        return new CategoryCode(v);
    }

    [GeneratedRegex(@"^[A-Z0-9][A-Z0-9\-]{1,19}$")]
    private static partial Regex Pattern();
}