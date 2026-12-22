using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.Items.Units;

public sealed class SetUnitProfileHandler(
    IItemRepository items,
    UomCompatibilityLoader compatibilityLoader,
    BaseUnitGuard baseUnitGuard,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid itemId, SetUnitProfileRequest input, CancellationToken ct)
    {
        if (input.Units is null)
            throw ValidationException.ForField("units", "Units are required.");

        var item = await items.GetByIdAsync(itemId, ct)
            ?? throw ApplicationErrors.ItemNotFound();

        items.SetExpectedVersion(item, input.Version);

        var profile = input.Units.ToProfile();
        await baseUnitGuard.EnsureCanSetAsync(item, profile, ct);

        var compatibility = await compatibilityLoader.LoadAsync(profile.AllowedUomIds, ct);
        compatibility.EnsureActive(profile.AllowedUomIds);

        item.SetUnitProfile(profile, compatibility, clock);

        await uow.SaveChangesAsync(ct);
    }
}
