using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.Items.Identifiers;

public sealed class AddItemIdentifierHandler(IItemRepository items, ItemBuilder builder, IUnitOfWork uow)
{
    public async Task<CreatedResponse> HandleAsync(Guid itemId, ItemIdentifierInput input, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(itemId, ct)
            ?? throw ApplicationErrors.ItemNotFound();

        var identifierId = await builder.AddIdentifierAsync(item, input, ct);

        await uow.SaveChangesAsync(ct);

        return new CreatedResponse(identifierId);
    }
}
