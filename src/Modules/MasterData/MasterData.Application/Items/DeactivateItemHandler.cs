using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.UsageChecks;

namespace MasterData.Application.Items;

public sealed class DeactivateItemHandler(IItemRepository items, UsageGuard usage, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid itemId, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(itemId, ct)
            ?? throw ApplicationErrors.ItemNotFound();

        await usage.EnsureNoOpenReferencesAsync(MasterDataRecordType.Item, itemId, ct);

        item.Deactivate(clock);

        await uow.SaveChangesAsync(ct);
    }
}
