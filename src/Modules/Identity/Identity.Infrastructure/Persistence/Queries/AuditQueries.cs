using Identity.Application.Abstractions;
using Identity.Application.Audit;
using Identity.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Queries;

public sealed class AuditQueries(IdentityDbContext db) : IAuditQueries
{
    public async Task<PagedResult<AuditLogItem>> SearchAsync(AuditSearch search, CancellationToken ct)
    {
        var query = db.AuditEntries.AsNoTracking().AsQueryable();

        if (search.ActorId is { } actorId)
            query = query.Where(a => a.ActorId == actorId);

        if (search.SubjectId is { } subjectId)
            query = query.Where(a => a.SubjectId == subjectId);

        if (!string.IsNullOrWhiteSpace(search.Action))
        {
            var action = search.Action;
            query = query.Where(a => a.Action == action);
        }

        if (!string.IsNullOrWhiteSpace(search.Outcome))
        {
            var outcome = search.Outcome;
            query = query.Where(a => a.Outcome == outcome);
        }

        if (search.From is { } from)
            query = query.Where(a => a.OccurredAt >= from);

        if (search.To is { } to)
            query = query.Where(a => a.OccurredAt <= to);

        var totalCount = await query.CountAsync(ct);

        // Sorted by time. The id is a tie-breaker, so paging is stable.
        var ordered = search.Descending
            ? query.OrderByDescending(a => a.OccurredAt).ThenByDescending(a => a.Id)
            : query.OrderBy(a => a.OccurredAt).ThenBy(a => a.Id);

        var items = await ordered
            .Skip(search.Page.Skip)
            .Take(search.Page.Size)
            .Select(a => new AuditLogItem(
                a.Id,
                a.OccurredAt,
                a.ActorId,
                a.ActorEmail,
                a.Action,
                a.SubjectId,
                a.Outcome,
                a.IpAddress,
                a.UserAgent,
                a.CorrelationId,
                a.DetailsJson))
            .ToListAsync(ct);

        return new PagedResult<AuditLogItem>(items, search.Page.Page, search.Page.Size, totalCount);
    }
}