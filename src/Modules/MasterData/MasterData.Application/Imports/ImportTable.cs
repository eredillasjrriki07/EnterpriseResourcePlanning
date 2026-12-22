using MasterData.Application.Common;

namespace MasterData.Application.Imports;

// A parsed file. Headers and lookups ignore case.
public sealed record ImportTable(IReadOnlyList<string> Headers, IReadOnlyList<ImportRow> Rows);

public sealed class ImportRow(int number, IReadOnlyDictionary<string, string?> values)
{
    private readonly Dictionary<string, string?> _values = new(values, StringComparer.OrdinalIgnoreCase);

    public int Number { get; } = number; // the line in the file, so the user can find it

    public string? Text(string column) => QueryParsing.TrimToNull(_values.GetValueOrDefault(column));

    public bool Flag(string column, bool fallback) => Text(column)?.ToUpperInvariant() switch
    {
        null => fallback,
        "TRUE" or "YES" or "Y" or "1" => true,
        "FALSE" or "NO" or "N" or "0" => false,
        _ => throw ValidationException.ForField(column, $"{column}: use true or false.")
    };

    public TEnum Choice<TEnum>(string column, TEnum? fallback = null) where TEnum : struct, Enum =>
        Text(column) is { } text ? ParseChoice<TEnum>(column, text)
        : fallback ?? throw ValidationException.ForField(column, $"{column} is required.");

    // "Customer;Supplier"
    public IReadOnlyList<TEnum> Choices<TEnum>(string column) where TEnum : struct, Enum =>
        (Text(column) ?? string.Empty)
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(text => ParseChoice<TEnum>(column, text))
            .Distinct()
            .ToList();

    // Every column with this prefix: "attr:COLOR" gives COLOR
    public IReadOnlyDictionary<string, string?> WithPrefix(string prefix) => _values
        .Where(pair => pair.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(pair.Value))
        .ToDictionary(pair => pair.Key[prefix.Length..].Trim(), pair => pair.Value);

    private static TEnum ParseChoice<TEnum>(string column, string text) where TEnum : struct, Enum =>
        Enum.TryParse<TEnum>(text, ignoreCase: true, out var value) && Enum.IsDefined(value)
            ? value
            : throw ValidationException.ForField(
                column, $"{column}: allowed values are {string.Join(", ", Enum.GetNames<TEnum>())}.");
}
