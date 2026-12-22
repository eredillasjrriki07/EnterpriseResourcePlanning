using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Application.Items.Units;
using MasterData.Domain.Errors;

namespace MasterData.Application.Items;

public sealed class ReactivateItemHandler(
    IItemRepository items,
    ItemBuilder builder,
    ItemAttributeApplier attributeApplier,
    UomCompatibilityLoader compatibilityLoader,
    BaseUnitGuard baseUnitGuard,
    IClock clock,
    IUnitOfWork uow
)
{
    // Everything is checked again, because categories, units and attributes may have changed meanwhile
    public async Task HandleAsync(Guid itemId, ReactivateItemRequest input, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(itemId, ct)
            ?? throw ApplicationErrors.ItemNotFound();

        var category = await builder.GetCategoryRefAsync(input.NewCategoryId ?? item.PrimaryCategoryId, ct);
        item.Reactivate(category, clock);

        if (input.NewCategoryId is not null)
            item.UpdateDetails(item.Name, item.Description, category, item.IsSellable, item.IsPurchasable, clock);

        await CheckUnitsAsync(item, input.Units, ct);
        await attributeApplier.ApplyAsync(item, input.Attributes, ct);

        await uow.SaveChangesAsync(ct);
    }

    private async Task CheckUnitsAsync(Domain.Items.Item item, UnitProfileInput? requested, CancellationToken ct)
    {
        var profile = requested?.ToProfile() ?? item.UnitProfile;
        if (profile is null)
            return;

        await baseUnitGuard.EnsureCanSetAsync(item, profile, ct);

        var compatibility = await compatibilityLoader.LoadAsync(profile.AllowedUomIds, ct);
        compatibility.EnsureActive(profile.AllowedUomIds);

        item.SetUnitProfile(profile, compatibility, clock);

        // SetUnitProfile skips an unchanged profile, but its conversions may have been retired
        var today = DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);

        foreach (var uomId in profile.AllowedUomIds)
            if (!item.CanConvertToBase(uomId, compatibility, today))
                throw MasterDataErrors.UomCannotConvert(uomId);
    }
}
