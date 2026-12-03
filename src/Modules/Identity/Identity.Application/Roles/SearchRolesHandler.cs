using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Application.Options;
using Microsoft.Extensions.Options;

namespace Identity.Application.Roles;

public sealed class SearchRolesHandler(IRoleQueries queries, IOptions<PagingOptions> paging)
{
    public Task<PagedResult<RoleListItem>> HandleAsync(SearchRolesRequest input, CancellationToken ct)
    {
        var search = new RoleSearch(
            input.Text?.Trim(),
            QueryParsing.ParseSort(input.SortBy, RoleSortField.Name),
            input.Descending,
            PageRequest.Create(input.Page, input.Size, paging.Value)
        );

        return queries.SearchAsync(search, ct);
    }
}