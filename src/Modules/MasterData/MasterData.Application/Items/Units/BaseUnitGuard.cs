using MasterData.Application.Common;
using MasterData.Contracts.UsageChecks;
using MasterData.Domain.Items;

namespace MasterData.Application.Items.Units;

// Stock is counted in the base unit. Once the item is used, changing it is a migration (spec 6.5).
public sealed class BaseUnitGuard(UsageGuard usage)
{
    public async Task EnsureCanSetAsync(Item item, ItemUnitProfile profile, CancellationToken ct)
    {
        if (item.UnitProfile is { } current &&
            current.BaseUomId != profile.BaseUomId &&
            await usage.HasAnyReferencesAsync(MasterDataRecordType.Item, item.Id, ct))
            throw ApplicationErrors.BaseUnitLocked();
    }
}
