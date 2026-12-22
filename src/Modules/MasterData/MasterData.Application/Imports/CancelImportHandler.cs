using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using MasterData.Domain.Common;

namespace MasterData.Application.Imports;

public sealed class CancelImportHandler(
    IImportBatchRepository batches,
    ImporterResolver importers,
    IFileStorage storage,
    AuditTrail audit,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid batchId, CancellationToken ct)
    {
        var batch = await batches.GetByIdAsync(batchId, ct)
            ?? throw ApplicationErrors.ImportBatchNotFound();

        _ = importers.GetAllowed(batch.EntityKind);

        if (batch.Status == ImportBatchStatus.Cancelled)
            return;

        batch.Cancel(clock); // throws when it is already committed
        audit.Record("ImportCancelled", AuditSubjects.ImportBatch, batch.Id);

        await uow.SaveChangesAsync(ct);
        await storage.DeleteAsync(ImportFiles.KeyFor(batch.Id), CancellationToken.None);
    }
}
