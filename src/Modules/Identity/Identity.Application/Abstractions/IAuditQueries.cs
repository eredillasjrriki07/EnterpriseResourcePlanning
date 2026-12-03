using Identity.Application.Audit;
using Identity.Application.Common;

namespace Identity.Application.Abstractions;

public interface IAuditQueries
{
    Task<PagedResult<AuditLogItem>> SearchAsync(AuditSearch search, CancellationToken ct);
}