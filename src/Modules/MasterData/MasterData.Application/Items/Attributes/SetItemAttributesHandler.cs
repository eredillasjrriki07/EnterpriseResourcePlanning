using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.Items.Attributes;

public sealed class SetItemAttributesHandler(IItemRepository items, ItemAttributeApplier attributeApplier, IUnitOfWork uow)
{
    // Only the attributes in the request change. The others keep their values.
    public async Task HandleAsync(Guid itemId, SetItemAttributesRequest input, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(itemId, ct)
            ?? throw ApplicationErrors.ItemNotFound();

        items.SetExpectedVersion(item, input.Version);

        await attributeApplier.ApplyAsync(item, input.Attributes, ct);

        await uow.SaveChangesAsync(ct);
    }
}
