using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Domain.Errors;

namespace MasterData.Application.UnitsOfMeasure.Units;

public sealed class ReactivateUnitHandler(IUomClassRepository classes, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid unitId, CancellationToken ct)
    {
        var uomClass = await classes.GetByUnitIdAsync(unitId, ct)
            ?? throw MasterDataErrors.UnitNotFound();

        uomClass.ReactivateUnit(unitId, clock);

        await uow.SaveChangesAsync(ct);
    }
}
