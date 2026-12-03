using Identity.Application.Common;
using Identity.Application.Roles;

namespace Identity.Application.Abstractions;

public interface IRoleQueries
{
    Task<PagedResult<RoleListItem>> SearchAsync(RoleSearch search, CancellationToken ct);
    Task<RoleDetails?> GetAsync(Guid id, CancellationToken ct);   // includes permissions and the version
}