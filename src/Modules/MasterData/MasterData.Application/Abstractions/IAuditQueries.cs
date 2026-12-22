using MasterData.Application.Audit;
using MasterData.Application.Common;

namespace MasterData.Application.Abstractions;

public interface IAuditQueries
{
    Task<PagedResult<AuditHistoryItem>> SearchAsync(AuditSearch search, CancellationToken ct);
}
