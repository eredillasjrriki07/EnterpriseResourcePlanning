using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.UsageChecks;
using MasterData.Domain.Errors;

namespace MasterData.Application.UnitsOfMeasure.Units;

public sealed class UpdateUnitHandler(
    IUomClassRepository classes,
    IItemRepository items,
    UsageGuard usage,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid unitId, UpdateUnitRequest input, CancellationToken ct)
    {
        var uomClass = await classes.GetByUnitIdAsync(unitId, ct)
            ?? throw MasterDataErrors.UnitNotFound();

        classes.SetExpectedVersion(uomClass, input.Version);

        // A used unit can't be redefined in place (spec 4.6). The reference unit's factor is always 1.
        var unit = uomClass.Units.Single(u => u.Id == unitId);
        var factorChanges = !unit.IsReferenceUnit && unit.ReferenceFactor != input.ReferenceFactor;

        if (factorChanges &&
            (await items.AnyUsingUnitAsync(unitId, ct) ||
             await usage.HasAnyReferencesAsync(MasterDataRecordType.UnitOfMeasure, unitId, ct)))
            throw ApplicationErrors.UnitFactorLocked();

        uomClass.UpdateUnit(unitId, input.Name, input.Symbol, input.ReferenceFactor, input.DecimalPrecision, clock);

        await uow.SaveChangesAsync(ct);
    }
}
