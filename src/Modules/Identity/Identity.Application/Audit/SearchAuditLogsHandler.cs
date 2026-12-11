using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Application.Options;
using Microsoft.Extensions.Options;

namespace Identity.Application.Audit;

public sealed record SearchAuditLogsRequest(
    Guid? ActorId,
    Guid? SubjectId,
    string? Action,
    string? Outcome,
    string? Text,
    DateTimeOffset? From,
    DateTimeOffset? To,
    bool Descending = true,
    int? Page = null,
    int? Size = null
);

public sealed class SearchAuditLogsHandler(IAuditQueries queries, IOptions<PagingOptions> paging)
{
    public Task<PagedResult<AuditLogItem>> HandleAsync(SearchAuditLogsRequest input, CancellationToken ct)
    {
        if (input.From is { } from && input.To is { } to && from > to)
            throw ValidationException.ForField("from", "'from' must not be later than 'to'.");

        var search = new AuditSearch(
            input.ActorId,
            input.SubjectId,
            input.Action?.Trim(),
            input.Outcome?.Trim(),
            input.Text?.Trim(),
            input.From,
            input.To,
            input.Descending,
            PageRequest.Create(input.Page, input.Size, paging.Value)
        );

        return queries.SearchAsync(search, ct);
    }
}