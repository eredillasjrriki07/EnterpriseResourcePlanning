using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Application.Options;
using Microsoft.Extensions.Options;

namespace MasterData.Application.Imports;

public sealed class SearchImportsHandler(IImportQueries queries, IOptions<PagingOptions> paging)
{
    public Task<PagedResult<ImportBatchListItem>> HandleAsync(SearchImportsRequest input, CancellationToken ct) =>
        queries.SearchAsync(
            new ImportBatchSearch(input.EntityKind, input.Status, PageRequest.Create(input.Page, input.Size, paging.Value)),
            ct);
}
