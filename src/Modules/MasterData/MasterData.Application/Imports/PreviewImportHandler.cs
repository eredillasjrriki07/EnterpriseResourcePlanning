using ERP.SharedKernel.Time;
using Identity.Contracts;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using MasterData.Application.Options;
using MasterData.Domain.Support;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;

namespace MasterData.Application.Imports;

// Upload, parse and check. Saves the batch and its row results, but no master data (spec 5.7).
public sealed class PreviewImportHandler(
    IImportBatchRepository batches,
    ImporterResolver importers,
    IImportFileParser parser,
    IFileStorage storage,
    IOptions<ImportOptions> options,
    AuditTrail audit,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<ImportBatchDetails> HandleAsync(PreviewImportRequest input, CancellationToken ct)
    {
        var importer = importers.GetAllowed(input.EntityKind);

        var key = QueryParsing.TrimToNull(input.IdempotencyKey)
            ?? throw ValidationException.ForField("idempotencyKey", "An idempotency key is required.");

        using var file = await ReadAsync(input.Content, ct);
        var checksum = Convert.ToHexStringLower(SHA256.HashData(file.GetBuffer().AsSpan(0, (int)file.Length)));

        // Sent twice: return the first batch instead of making a second one
        if (await batches.FindByIdempotencyKeyAsync(key, actor.IdOrNull(), ct) is { } existing)
            return existing.Checksum == checksum && existing.EntityKind == input.EntityKind
                ? ImportBatchDetails.From(existing)
                : throw ApplicationErrors.IdempotencyKeyReused();

        var table = await parser.ParseAsync(file, options.Value.MaxRows, ct);
        ImporterResolver.EnsureColumns(importer, table);

        var batch = ImportBatch.Create(input.EntityKind, input.FileName, checksum, key, table.Rows.Count, clock);
        batch.RecordValidation(await importer.RunAsync(table, ImportRunMode.Preview, ct), clock);

        // The commit reads the same file again
        var storageKey = ImportFiles.KeyFor(batch.Id);
        file.Position = 0;
        await storage.SaveAsync(storageKey, file, options.Value.MaxFileSizeBytes, ct);

        try
        {
            batches.Add(batch);
            audit.Record("ImportPreviewed", AuditSubjects.ImportBatch, batch.Id,
                new { batch.EntityKind, batch.FileName, batch.Checksum, batch.TotalRows });

            await uow.SaveChangesAsync(ct);
        }
        catch
        {
            await storage.DeleteAsync(storageKey, CancellationToken.None);
            throw;
        }

        return ImportBatchDetails.From(batch);
    }

    private async Task<MemoryStream> ReadAsync(Stream content, CancellationToken ct)
    {
        var max = options.Value.MaxFileSizeBytes;
        var copy = new MemoryStream();
        var buffer = new byte[81920];
        int read;

        while ((read = await content.ReadAsync(buffer, ct)) > 0)
        {
            if (copy.Length + read > max)
                throw ValidationException.ForField("file", $"The file must be at most {max} bytes.");

            copy.Write(buffer, 0, read);
        }

        copy.Position = 0;
        return copy;
    }
}
