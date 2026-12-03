using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Application.Options;
using Microsoft.Extensions.Options;

namespace Identity.Application.Users;

public sealed class SearchUsersHandler(IUserQueries queries, IOptions<PagingOptions> paging)
{
    public Task<PagedResult<UserListItem>> HandleAsync(SearchUsersRequest input, CancellationToken ct)
    {
        var search = new UserSearch(
            input.Text?.Trim(),
            input.Status,
            input.RoleId,
            QueryParsing.ParseSort(input.SortBy, UserSortField.DisplayName),
            input.Descending,
            PageRequest.Create(input.Page, input.Size, paging.Value));

        return queries.SearchAsync(search, ct);
    }
}