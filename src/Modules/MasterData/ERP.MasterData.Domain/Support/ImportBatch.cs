using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;
using ERP.SharedKernel.Time;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Domain.Support;

public sealed class ImportRowResult : Entity<Guid>
{
    private ImportRowResult() { }

    internal ImportRowResult(Guid batchId, int rowNumber, ImportRowOutcome outcome, string? naturalKey, string? errorCode, string? message)
        : base(GuidV7.New())
    {
        BatchId = batchId;
        RowNumber = rowNumber;
        Outcome = outcome;
        NaturalKey = naturalKey;
        ErrorCode = errorCode;
        Message = message?.Length > 500 ? message[..500] : message;
    }

    public Guid BatchId { get; private set; }
    public int RowNumber { get; private set; }
    public ImportRowOutcome Outcome { get; private set; }
    public string? NaturalKey { get; private set; }
    public string? ErrorCode { get; private set; }
    public string? Message { get; private set; }
}

public sealed record ImportRowData(int RowNumber, ImportRowOutcome Outcome, string? NaturalKey, string? ErrorCode, string? Message);

/// <summary>
/// One uploaded CSV. The IdempotencyKey (per caller) and Checksum let Application return the existing
/// batch when the same file is submitted twice, instead of importing it again (spec 5.7).
/// Flow: Uploaded -> Validated (preview) -> Committed, or Cancelled / Failed.
/// </summary>
public sealed class ImportBatch : MasterDataAggregateRoot
{
    private readonly List<ImportRowResult> _rows = [];

    private ImportBatch() { }

    private ImportBatch(ImportEntityKind kind, string fileName, string checksum, string idempotencyKey, int totalRows, DateTimeOffset now)
        : base(GuidV7.New(), now)
    {
        EntityKind = kind;
        FileName = fileName;
        Checksum = checksum;
        IdempotencyKey = idempotencyKey;
        TotalRows = totalRows;
        Status = ImportBatchStatus.Uploaded;
    }

    public ImportEntityKind EntityKind { get; private set; }
    public string FileName { get; private set; } = null!;
    public string Checksum { get; private set; } = null!;
    public string IdempotencyKey { get; private set; } = null!;
    public int TotalRows { get; private set; }
    public ImportBatchStatus Status { get; private set; }
    public DateTimeOffset? CommittedAt { get; private set; }
    public string? FailureReason { get; private set; }

    public IReadOnlyCollection<ImportRowResult> Rows => _rows.AsReadOnly();

    public int CountOf(ImportRowOutcome outcome) => _rows.Count(r => r.Outcome == outcome);

    public static ImportBatch Create(ImportEntityKind kind, string fileName, string checksum, string idempotencyKey, int totalRows, IClock clock) =>
        new(kind,
            Guard.Text(Path.GetFileName(fileName), "File name", 255),
            Guard.Text(checksum, "Checksum", 128).ToLowerInvariant(),
            Guard.Text(idempotencyKey, "Idempotency key", 100),
            totalRows, 
            clock.UtcNow
        );

    /// <summary>Stores the dry-run result so the user can review it before committing.</summary>
    public void RecordValidation(IEnumerable<ImportRowData> rows, IClock clock)
    {
        Require(ImportBatchStatus.Uploaded, ImportBatchStatus.Validated);

        _rows.Clear();
        _rows.AddRange(rows.Select(r => new ImportRowResult(Id, r.RowNumber, r.Outcome, r.NaturalKey, r.ErrorCode, r.Message)));
        Status = ImportBatchStatus.Validated;
        Touch(clock.UtcNow);
    }

    /// <summary>Failed rows are reported and skipped. Valid rows are applied by the handler in the same unit of work.</summary>
    public void Commit(IClock clock)
    {
        Require(ImportBatchStatus.Validated, ImportBatchStatus.Committed);

        Status = ImportBatchStatus.Committed;
        CommittedAt = clock.UtcNow;
        Touch(clock.UtcNow);
        Raise(new MasterDataImportCompleted(
            GuidV7.New(), 
            clock.UtcNow, 
            Id, 
            EntityKind,
            CountOf(ImportRowOutcome.Created), CountOf(ImportRowOutcome.Updated),
            CountOf(ImportRowOutcome.Skipped), CountOf(ImportRowOutcome.Failed))
        );
    }

    public void Cancel(IClock clock)
    {
        if (Status is ImportBatchStatus.Committed) throw MasterDataErrors.ImportInvalidState(Status.ToString(), nameof(ImportBatchStatus.Cancelled));
        Status = ImportBatchStatus.Cancelled;
        Touch(clock.UtcNow);
    }

    public void Fail(string reason, IClock clock)
    {
        if (Status is ImportBatchStatus.Committed) throw MasterDataErrors.ImportInvalidState(Status.ToString(), nameof(ImportBatchStatus.Failed));
        Status = ImportBatchStatus.Failed;
        FailureReason = reason.Length > 500 ? reason[..500] : reason;
        Touch(clock.UtcNow);
    }

    private void Require(ImportBatchStatus expected, ImportBatchStatus target)
    {
        if (Status != expected && !(expected == ImportBatchStatus.Uploaded && Status == ImportBatchStatus.Validated))
            throw MasterDataErrors.ImportInvalidState(Status.ToString(), target.ToString());
    }
}