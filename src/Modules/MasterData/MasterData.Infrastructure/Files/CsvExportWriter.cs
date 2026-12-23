using CsvHelper;
using CsvHelper.Configuration;
using MasterData.Application.Abstractions;
using MasterData.Application.Exports;
using System.Globalization;
using System.Text;

namespace MasterData.Infrastructure.Files;

public sealed class CsvExportWriter : IExportWriter
{
    // With the byte order mark, so Excel reads accented letters correctly
    private static readonly UTF8Encoding Utf8WithMark = new(encoderShouldEmitUTF8Identifier: true);

    public byte[] Write(ExportTable table)
    {
        using var buffer = new MemoryStream();

        using (var text = new StreamWriter(buffer, Utf8WithMark, leaveOpen: true))
        using (var csv = new CsvWriter(text, new CsvConfiguration(CultureInfo.InvariantCulture)))
        {
            WriteRow(csv, table.Columns);

            foreach (var row in table.Rows)
                WriteRow(csv, row);
        }

        return buffer.ToArray();
    }

    private static void WriteRow(CsvWriter csv, IReadOnlyList<string?> cells)
    {
        foreach (var cell in cells)
            csv.WriteField(Neutralize(cell));

        csv.NextRecord();
    }

    // A spreadsheet runs a cell that starts with one of these as a formula. A leading ' makes it text.
    private static string? Neutralize(string? cell)
    {
        if (string.IsNullOrEmpty(cell) || cell[0] is not ('=' or '+' or '-' or '@' or '\t' or '\r' or '\n'))
            return cell;

        // A negative number is safe, and must stay a number
        const NumberStyles plainNumber = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        if (cell[0] == '-' && decimal.TryParse(cell, plainNumber, CultureInfo.InvariantCulture, out _))
            return cell;

        return "'" + cell;
    }
}
