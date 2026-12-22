using MasterData.Domain.Common;
using MasterData.Domain.Support;

namespace MasterData.Application.Imports;

// One per record type. The preview and the commit run the same checks.
// Imports only create: a row whose key already exists is skipped, never overwritten.
public interface IRowImporter
{
    ImportEntityKind Kind { get; }
    string ImportPermission { get; }
    IReadOnlyList<string> RequiredColumns { get; }
    IReadOnlyList<string> OptionalColumns { get; }

    Task<IReadOnlyList<ImportRowData>> RunAsync(ImportTable table, ImportRunMode mode, CancellationToken ct);
}

// Apply = false is the preview: nothing is added and no code number is used
public sealed record ImportRunMode(bool Apply, bool SkipPossibleDuplicates)
{
    public static readonly ImportRunMode Preview = new(false, false);
}
