using MasterData.Application.Common;
using MasterData.Application.Imports;

namespace MasterData.Application.Abstractions;

public interface IImportQueries
{
    Task<PagedResult<ImportBatchListItem>> SearchAsync(ImportBatchSearch search, CancellationToken ct);
}
