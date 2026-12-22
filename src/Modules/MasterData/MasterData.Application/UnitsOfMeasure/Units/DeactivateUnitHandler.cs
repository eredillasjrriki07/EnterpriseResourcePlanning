using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.UsageChecks;
using MasterData.Domain.Errors;

namespace MasterData.Application.UnitsOfMeasure.Units;

public sealed class DeactivateUnitHandler(
    IUomClassRepository classes,
    IItemRepository items,
    UsageGuard usage,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid unitId, CancellationToken ct)
    {
        var uomClass = await classes.GetByUnitIdAsync(unitId, ct)
            ?? throw MasterDataErrors.UnitNotFound();

        if (await items.AnyActiveUsingUnitsAsync([unitId], ct))
            throw ApplicationErrors.UnitUsedByItems();

        await usage.EnsureNoOpenReferencesAsync(MasterDataRecordType.UnitOfMeasure, unitId, ct);

        uomClass.DeactivateUnit(unitId, clock);

        await uow.SaveChangesAsync(ct);
    }
}
