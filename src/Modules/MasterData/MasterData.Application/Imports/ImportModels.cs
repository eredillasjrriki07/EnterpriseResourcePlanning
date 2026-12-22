using MasterData.Application.Common;
using MasterData.Domain.Common;
using MasterData.Domain.Support;

namespace MasterData.Application.Imports;

public sealed record PreviewImportRequest(
    ImportEntityKind EntityKind,
    string FileName,
    string IdempotencyKey,       // the same key and file return the same batch
    Stream Content
);

public sealed record CommitImportRequest(bool SkipPossibleDuplicates);

public sealed record ImportBatchDetails(
    Guid Id,
    ImportEntityKind EntityKind,
    string FileName,
    ImportBatchStatus Status,
    int TotalRows,
    int CreatedCount,            // before the commit: the rows that will be created
    int SkippedCount,
    int FailedCount,
    DateTimeOffset CreatedAt,
    Guid? CreatedBy,
    DateTimeOffset? CommittedAt,
    IReadOnlyList<ImportRowDetails> Rows
)
{
    public static ImportBatchDetails From(ImportBatch batch) => new(
        batch.Id,
        batch.EntityKind,
        batch.FileName,
        batch.Status,
        batch.TotalRows,
        batch.CountOf(ImportRowOutcome.Created),
        batch.CountOf(ImportRowOutcome.Skipped),
        batch.CountOf(ImportRowOutcome.Failed),
        batch.CreatedAt,
        batch.CreatedBy,
        batch.CommittedAt,
        batch.Rows
            .OrderBy(row => row.RowNumber)
            .Select(row => new ImportRowDetails(row.RowNumber, row.Outcome, row.NaturalKey, row.ErrorCode, row.Message))
            .ToList()
    );
}

public sealed record ImportRowDetails(int RowNumber, ImportRowOutcome Outcome, string? NaturalKey, string? ErrorCode, string? Message);

public sealed record SearchImportsRequest(ImportEntityKind? EntityKind, ImportBatchStatus? Status, int? Page, int? Size);
public sealed record ImportBatchSearch(ImportEntityKind? EntityKind, ImportBatchStatus? Status, PageRequest Page); // newest first

public sealed record ImportBatchListItem(
    Guid Id,
    ImportEntityKind EntityKind,
    string FileName,
    ImportBatchStatus Status,
    int TotalRows,
    int FailedCount,
    DateTimeOffset CreatedAt,
    Guid? CreatedBy
);
