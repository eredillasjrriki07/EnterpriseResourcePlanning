using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using MasterData.Contracts.UsageChecks;
using MasterData.Domain.Common;

namespace MasterData.Application.UnitsOfMeasure.Classes;

public sealed class DeactivateUomClassHandler(
    IUomClassRepository classes,
    IItemRepository items,
    UsageGuard usage,
    AuditTrail audit,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid classId, CancellationToken ct)
    {
        var uomClass = await classes.GetByIdAsync(classId, ct)
            ?? throw ApplicationErrors.UomClassNotFound();

        if (uomClass.Status == ActiveStatus.Inactive)
            return;

        // An inactive class makes all of its units unusable, so every unit must be free
        var unitIds = uomClass.Units.Select(unit => unit.Id).ToList();

        if (await items.AnyActiveUsingUnitsAsync(unitIds, ct))
            throw ApplicationErrors.UnitUsedByItems();

        foreach (var unitId in unitIds)
            await usage.EnsureNoOpenReferencesAsync(MasterDataRecordType.UnitOfMeasure, unitId, ct);

        uomClass.Deactivate(clock);
        audit.Record("UomClassDeactivated", AuditSubjects.UomClass, uomClass.Id);

        await uow.SaveChangesAsync(ct);
    }
}
