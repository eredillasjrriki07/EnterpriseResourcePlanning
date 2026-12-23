using CsvHelper;
using CsvHelper.Configuration;
using MasterData.Application.Abstractions;
using MasterData.Application.Imports;
using System.Globalization;
using System.Text;
using ValidationException = MasterData.Application.Common.ValidationException;   // CsvHelper has one too

namespace MasterData.Infrastructure.Files;

public sealed class CsvImportFileParser : IImportFileParser
{
    // Throws on bytes that are not UTF-8. The default would silently turn "é" into "?".
    private static readonly UTF8Encoding StrictUtf8 = new(false, throwOnInvalidBytes: true);

    // The stream stays open: the caller owns it, and may read it again
    public async Task<ImportTable> ParseAsync(Stream content, int maxRows, CancellationToken ct)
    {
        var configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            BadDataFound = args => throw Invalid($"Line {args.Context.Parser?.RawRow}: a quote is in the wrong place.")
        };

        using var text = new StreamReader(content, StrictUtf8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
        using var csv = new CsvParser(text, configuration, leaveOpen: true);

        try
        {
            if (!await csv.ReadAsync())
                throw Invalid("The file is empty.");

            var headers = ReadHeaders(csv.Record!);
            var rows = new List<ImportRow>();

            while (await csv.ReadAsync())
            {
                ct.ThrowIfCancellationRequested();
                var record = csv.Record!;

                // Excel often leaves rows like ",,,," at the end of a file
                if (record.All(string.IsNullOrWhiteSpace))
                    continue;

                if (rows.Count == maxRows)
                    throw Invalid($"The file has more than {maxRows} rows.");

                rows.Add(ToRow(FirstLineOf(csv), headers, record));
            }

            return new ImportTable(headers, rows);
        }
        catch (DecoderFallbackException)
        {
            throw Invalid("The file is not UTF-8. In Excel, save it as \"CSV UTF-8\".");
        }
        catch (CsvHelperException)
        {
            throw Invalid("The file is not a readable CSV file.");
        }
    }

    private static List<string> ReadHeaders(string[] record)
    {
        var headers = record.Select(header => header.Trim()).ToList();

        if (headers.Any(header => header.Length == 0))
            throw Invalid("Every column needs a name in the first row.");

        var repeated = headers
            .GroupBy(header => header, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);

        if (repeated is not null)
            throw Invalid($"The column {repeated.Key} is in the file more than once.");

        return headers;
    }

    private static ImportRow ToRow(int line, List<string> headers, string[] record)
    {
        // Usually a comma inside a value without quotes: every value after it is in the wrong column
        if (record.Length > headers.Count)
            throw Invalid($"Line {line} has more values than there are columns.");

        // PostgreSQL can't store this character in text
        if (record.Any(value => value.Contains('\0')))
            throw Invalid($"Line {line} contains a character that is not text.");

        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < headers.Count; i++)
            values[headers[i]] = i < record.Length ? record[i] : null;

        return new ImportRow(line, values);
    }

    // RawRow is the last line of the row. A quoted value can contain line breaks, so go back over them.
    private static int FirstLineOf(CsvParser csv) =>
        csv.RawRow - csv.RawRecord.TrimEnd('\r', '\n').TrimStart('\r', '\n').Count(c => c == '\n');

    private static ValidationException Invalid(string message) => ValidationException.ForField("file", message);
}
