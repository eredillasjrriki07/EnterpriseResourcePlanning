using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.Imports;

public sealed class GetImportHandler(IImportBatchRepository batches)
{
    public async Task<ImportBatchDetails> HandleAsync(Guid batchId, CancellationToken ct) =>
        ImportBatchDetails.From(
            await batches.GetByIdAsync(batchId, ct) ?? throw ApplicationErrors.ImportBatchNotFound());
}
