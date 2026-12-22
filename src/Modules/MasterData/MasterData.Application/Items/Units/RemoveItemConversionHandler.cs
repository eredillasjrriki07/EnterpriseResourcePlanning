using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Errors;

namespace MasterData.Application.Items.Units;

public sealed class RemoveItemConversionHandler(
    IItemRepository items,
    UomCompatibilityLoader compatibilityLoader,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid itemId, Guid conversionId, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(itemId, ct)
            ?? throw ApplicationErrors.ItemNotFound();

        item.RemoveUomConversion(conversionId, clock); // protects the sales and purchase units

        // The other allowed units must still reach the base unit too
        if (item.UnitProfile is { } profile)
        {
            var compatibility = await compatibilityLoader.LoadAsync(profile.AllowedUomIds, ct);
            var today = DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);

            if (profile.AllowedUomIds.Any(uomId => !item.CanConvertToBase(uomId, compatibility, today)))
                throw MasterDataErrors.ItemUomConversionInUse();
        }

        await uow.SaveChangesAsync(ct);
    }
}
