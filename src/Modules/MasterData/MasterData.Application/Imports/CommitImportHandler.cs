using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Application.Options;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;
using Microsoft.Extensions.Options;

namespace MasterData.Application.Imports;

public sealed class CommitImportHandler(
    IImportBatchRepository batches,
    ImporterResolver importers,
    IImportFileParser parser,
    IFileStorage storage,
    IOptions<ImportOptions> options,
    IClock clock,
    IUnitOfWork uow
)
{
    // The valid rows, the results and the batch are saved in one transaction: all or nothing.
    public async Task<ImportBatchDetails> HandleAsync(Guid batchId, CommitImportRequest input, CancellationToken ct)
    {
        var batch = await batches.GetByIdAsync(batchId, ct)
            ?? throw ApplicationErrors.ImportBatchNotFound();

        var importer = importers.GetAllowed(batch.EntityKind);

        if (batch.Status == ImportBatchStatus.Committed)
            return ImportBatchDetails.From(batch); // a repeated commit changes nothing

        if (batch.Status != ImportBatchStatus.Validated)
            throw MasterDataErrors.ImportInvalidState(batch.Status.ToString(), nameof(ImportBatchStatus.Committed));

        await using var file = await storage.OpenReadAsync(ImportFiles.KeyFor(batch.Id), ct);
        var table = await parser.ParseAsync(file, options.Value.MaxRows, ct);

        // Checked again, because the data may have changed since the preview
        var results = await importer.RunAsync(table, new ImportRunMode(true, input.SkipPossibleDuplicates), ct);

        batch.RecordValidation(results, clock);
        batch.Commit(clock);

        await uow.SaveChangesAsync(ct);

        return ImportBatchDetails.From(batch);
    }
}
