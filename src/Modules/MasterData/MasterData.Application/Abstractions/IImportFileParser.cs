using MasterData.Application.Imports;

namespace MasterData.Application.Abstractions;

public interface IImportFileParser
{
    // Throws ValidationException when the file is not readable CSV or has more than maxRows rows
    Task<ImportTable> ParseAsync(Stream content, int maxRows, CancellationToken ct);
}
