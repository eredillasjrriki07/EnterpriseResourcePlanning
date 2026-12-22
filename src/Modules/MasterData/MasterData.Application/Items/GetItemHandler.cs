using Identity.Contracts;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.Permissions;

namespace MasterData.Application.Items;

public sealed class GetItemHandler(IItemQueries queries, ICurrentActor actor)
{
    public async Task<ItemDetails> HandleAsync(Guid id, CancellationToken ct)
    {
        var item = await queries.GetAsync(id, ct) ?? throw ApplicationErrors.ItemNotFound();

        // Supplier data has its own permission
        return actor.Has(MasterDataPermissions.SuppliersView)
            ? item
            : item with { SupplierReferences = [] };
    }
}
