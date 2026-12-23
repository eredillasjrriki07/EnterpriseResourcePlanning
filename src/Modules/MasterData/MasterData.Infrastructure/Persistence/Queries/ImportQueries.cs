using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Application.Imports;
using MasterData.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Queries;

public sealed class ImportQueries(MasterDataDbContext db) : IImportQueries
{
    public Task<PagedResult<ImportBatchListItem>> SearchAsync(ImportBatchSearch search, CancellationToken ct)
    {
        var query = db.ImportBatches.AsNoTracking();

        if (search.EntityKind is { } kind)
            query = query.Where(b => b.EntityKind == kind);

        if (search.Status is { } status)
            query = query.Where(b => b.Status == status);

        return query
            .OrderByDescending(b => b.CreatedAt)
            .ThenByDescending(b => b.Id)
            .ToPageAsync(
                search.Page,
                b => new ImportBatchListItem(
                    b.Id,
                    b.EntityKind,
                    b.FileName,
                    b.Status,
                    b.TotalRows,
                    b.Rows.Count(r => r.Outcome == ImportRowOutcome.Failed),
                    b.CreatedAt,
                    b.CreatedBy),
                ct);
    }
}
