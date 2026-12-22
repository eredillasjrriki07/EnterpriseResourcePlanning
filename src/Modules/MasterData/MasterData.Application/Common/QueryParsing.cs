namespace MasterData.Application.Common;

public static class QueryParsing
{
    public static TEnum ParseSort<TEnum>(string? value, TEnum fallback) where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
            return fallback;

        if (Enum.TryParse<TEnum>(value, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
            return parsed;

        throw ValidationException.ForField(
            "sortBy", $"Allowed values: {string.Join(", ", Enum.GetNames<TEnum>())}.");
    }

    public static string? TrimToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
