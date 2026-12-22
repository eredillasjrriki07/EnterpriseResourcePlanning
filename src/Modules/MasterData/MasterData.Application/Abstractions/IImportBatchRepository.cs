using MasterData.Domain.Support;

namespace MasterData.Application.Abstractions;

public interface IImportBatchRepository : IRepository<ImportBatch>
{
    // The key is unique per caller
    Task<ImportBatch?> FindByIdempotencyKeyAsync(string idempotencyKey, Guid? createdBy, CancellationToken ct);
}
