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

        // The search box: the actor's email, the name or email of the user involved,
        // or the name of the role involved
        if (!string.IsNullOrWhiteSpace(search.Text))
        {
            var pattern = $"%{EscapeLike(search.Text)}%";

            query = query.Where(a =>
                (a.ActorEmail != null && EF.Functions.ILike(a.ActorEmail, pattern, "\\")) ||
                db.Users.Any(u =>
                    (u.Id == a.ActorId || u.Id == a.SubjectId) &&
                    (EF.Functions.ILike(u.DisplayName, pattern, "\\") ||
                     EF.Functions.ILike(u.Email.Value, pattern, "\\"))) ||
                db.Roles.Any(r => r.Id == a.SubjectId && EF.Functions.ILike(r.Name, pattern, "\\")));
        }

        var totalCount = await query.CountAsync(ct);

        var ordered = search.Descending
            ? query.OrderByDescending(a => a.OccurredAt).ThenByDescending(a => a.Id)
            : query.OrderBy(a => a.OccurredAt).ThenBy(a => a.Id);

        var rows = await ordered
            .Skip(search.Page.Skip)
            .Take(search.Page.Size)
            .Select(a => new
            {
                a.Id,
                a.OccurredAt,
                a.ActorId,
                a.ActorEmail,
                ActorName = db.Users.Where(u => u.Id == a.ActorId).Select(u => u.DisplayName).FirstOrDefault(),
                a.Action,
                a.SubjectId,
                SubjectUserName = db.Users.Where(u => u.Id == a.SubjectId).Select(u => u.DisplayName).FirstOrDefault(),
                SubjectRoleName = db.Roles.Where(r => r.Id == a.SubjectId).Select(r => r.Name).FirstOrDefault(),
                a.Outcome,
                a.IpAddress,
                a.UserAgent,
                a.CorrelationId,
                a.DetailsJson
            })
            .ToListAsync(ct);

        var items = rows
            .Select(row => new AuditLogItem(
                row.Id,
                row.OccurredAt,
                row.ActorId,
                row.ActorEmail,
                row.ActorName,
                row.Action,
                row.SubjectId,
                row.SubjectUserName ?? row.SubjectRoleName,
                row.Outcome,
                row.IpAddress,
                row.UserAgent,
                row.CorrelationId,
                row.DetailsJson))
            .ToList();

        return new PagedResult<AuditLogItem>(items, search.Page.Page, search.Page.Size, totalCount);
    }

    // % and _ are wildcards in LIKE, so a search for "50%" must not match everything
    private static string EscapeLike(string text) =>
        text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}