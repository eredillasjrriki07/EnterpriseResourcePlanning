using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Application.Options;
using Microsoft.Extensions.Options;

namespace MasterData.Application.Items;

public sealed class SearchItemsHandler(IItemQueries queries, IOptions<PagingOptions> paging)
{
    public Task<PagedResult<ItemListItem>> HandleAsync(SearchItemsRequest input, CancellationToken ct) =>
        queries.SearchAsync(ToSearch(input, PageRequest.Create(input.Page, input.Size, paging.Value)), ct);

    // The export uses the same filters with its own page size
    internal static ItemSearch ToSearch(SearchItemsRequest input, PageRequest page) => new(
        QueryParsing.TrimToNull(input.Text),
        input.Status,
        input.ItemType,
        input.CategoryId,
        input.UomId,
        input.IsSellable,
        input.IsPurchasable,
        input.IsStockTracked,
        input.UpdatedFrom,
        input.UpdatedTo,
        QueryParsing.ParseSort(input.SortBy, ItemSortField.ItemCode),
        input.Descending,
        page
    );
}
