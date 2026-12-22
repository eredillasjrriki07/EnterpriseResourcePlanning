using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Application.Options;
using Microsoft.Extensions.Options;

namespace MasterData.Application.Audit;

public sealed class SearchAuditHistoryHandler(IAuditQueries queries, IOptions<PagingOptions> paging)
{
    public Task<PagedResult<AuditHistoryItem>> HandleAsync(SearchAuditHistoryRequest input, CancellationToken ct)
    {
        if (input.From is { } from && input.To is { } to && from > to)
            throw ValidationException.ForField("from", "'from' must not be later than 'to'.");

        var search = new AuditSearch(
            QueryParsing.TrimToNull(input.SubjectType),
            input.SubjectId,
            input.ActorId,
            QueryParsing.TrimToNull(input.Action),
            input.From,
            input.To,
            input.Descending,
            PageRequest.Create(input.Page, input.Size, paging.Value)
        );

        return queries.SearchAsync(search, ct);
    }
}
