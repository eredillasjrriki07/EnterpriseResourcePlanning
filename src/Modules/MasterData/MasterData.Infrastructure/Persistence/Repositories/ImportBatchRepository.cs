using MasterData.Application.Abstractions;
using MasterData.Domain.Support;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Repositories;

public sealed class ImportBatchRepository(MasterDataDbContext db) : Repository<ImportBatch>(db), IImportBatchRepository
{
    protected override IQueryable<ImportBatch> Aggregates => Db.ImportBatches.Include(b => b.Rows);

    public Task<ImportBatch?> FindByIdempotencyKeyAsync(string idempotencyKey, Guid? createdBy, CancellationToken ct) =>
        Aggregates.FirstOrDefaultAsync(b => b.IdempotencyKey == idempotencyKey && b.CreatedBy == createdBy, ct);
}
