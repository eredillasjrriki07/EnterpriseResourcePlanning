using ERP.MasterData.Domain.Errors;
using System.Text.RegularExpressions;

namespace ERP.MasterData.Domain.Common;

internal static partial class Guard
{
    public static string Text(string? value, string field, int max)
    {
        var v = value?.Trim();
        if (string.IsNullOrEmpty(v)) throw MasterDataErrors.Required(field);
        if (v.Length > max) throw MasterDataErrors.TooLong(field, max);
        return v;
    }

    public static string? OptionalText(string? value, string field, int max)
    {
        var v = value?.Trim();
        if (string.IsNullOrEmpty(v)) return null;
        if (v.Length > max) throw MasterDataErrors.TooLong(field, max);
        return v;
    }

    /// <summary>Upper-cased business code: letters, digits, '-', '_', '.'.</summary>
    public static string Code(string? value, string field, int max = 30)
    {
        var v = value?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(v) || v.Length > max || !CodePattern().IsMatch(v))
            throw MasterDataErrors.InvalidCode(field);
        return v;
    }

    public static void DateRange(DateOnly? from, DateOnly? to)
    {
        if (from.HasValue && to.HasValue && to.Value < from.Value)
            throw MasterDataErrors.InvalidDateRange();
    }

    public static string CountryCode(string? value)
    {
        var v = value?.Trim().ToUpperInvariant();
        if (v is null || v.Length != 2 || !v.All(c => c is >= 'A' and <= 'Z'))
            throw MasterDataErrors.InvalidCountryCode();
        return v;
    }

    [GeneratedRegex(@"^[A-Z0-9][A-Z0-9\-_.]*$")]
    private static partial Regex CodePattern();
}