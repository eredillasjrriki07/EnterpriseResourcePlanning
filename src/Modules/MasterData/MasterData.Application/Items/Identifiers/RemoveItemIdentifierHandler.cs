using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.Items.Identifiers;

public sealed class RemoveItemIdentifierHandler(IItemRepository items, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid itemId, Guid identifierId, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(itemId, ct)
            ?? throw ApplicationErrors.ItemNotFound();

        item.RemoveIdentifier(identifierId, clock);

        await uow.SaveChangesAsync(ct);
    }
}
