using MasterData.Application.Common;
using MasterData.Application.Items;

namespace MasterData.Application.Abstractions;

public interface IItemQueries
{
    Task<PagedResult<ItemListItem>> SearchAsync(ItemSearch search, CancellationToken ct);
    Task<ItemDetails?> GetAsync(Guid id, CancellationToken ct); // every section, plus the version
}
