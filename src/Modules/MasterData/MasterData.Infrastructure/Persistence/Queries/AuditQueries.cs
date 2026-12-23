using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Queries;

public sealed class AuditQueries(MasterDataDbContext db) : IAuditQueries
{
    public Task<PagedResult<AuditHistoryItem>> SearchAsync(AuditSearch search, CancellationToken ct)
    {
        var query = db.AuditEntries.AsNoTracking();

        if (search.SubjectType is { } subjectType)
            query = query.Where(a => a.SubjectType == subjectType);

        if (search.SubjectId is { } subjectId)
            query = query.Where(a => a.SubjectId == subjectId);

        if (search.ActorId is { } actorId)
            query = query.Where(a => a.ActorId == actorId);

        if (search.Action is { } action)
            query = query.Where(a => a.Action == action);

        // PostgreSQL only accepts times in UTC, and the caller may send another offset
        if (search.From?.ToUniversalTime() is { } from)
            query = query.Where(a => a.OccurredAt >= from);

        if (search.To?.ToUniversalTime() is { } to)
            query = query.Where(a => a.OccurredAt <= to);

        var ordered = search.Descending
            ? query.OrderByDescending(a => a.OccurredAt).ThenByDescending(a => a.Id)
            : query.OrderBy(a => a.OccurredAt).ThenBy(a => a.Id);

        return ordered.ToPageAsync(
            search.Page,
            a => new AuditHistoryItem(
                a.Id,
                a.OccurredAt,
                a.ActorId,
                a.ActorName,
                a.Action,
                a.SubjectType,
                a.SubjectId,
                a.Outcome,
                a.CorrelationId,
                a.DetailsJson),
            ct);
    }
}
