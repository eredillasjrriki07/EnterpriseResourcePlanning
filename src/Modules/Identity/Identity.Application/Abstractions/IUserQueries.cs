using Identity.Application.Common;
using Identity.Application.Users;

namespace Identity.Application.Abstractions;

public interface IUserQueries
{
    Task<PagedResult<UserListItem>> SearchAsync(UserSearch search, CancellationToken ct);
    Task<UserDetails?> GetAsync(Guid id, CancellationToken ct);   // includes role assignments and the version
}