using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.UoM;

namespace MasterData.Application.UnitsOfMeasure.Units;

public sealed class AddUnitHandler(IUomClassRepository classes, IClock clock, IUnitOfWork uow)
{
    public async Task<CreatedResponse> HandleAsync(Guid classId, AddUnitRequest input, CancellationToken ct)
    {
        var uomClass = await classes.GetByIdAsync(classId, ct)
            ?? throw ApplicationErrors.UomClassNotFound();

        // The class checks its own units. Codes must also be unique across the other classes.
        var code = UomCode.Create(input.Code);
        if (uomClass.Units.All(unit => unit.Code != code) && await classes.UnitCodeExistsAsync(code.Value, ct))
            throw ApplicationErrors.UomCodeTaken();

        var unitId = uomClass.AddUnit(
            code.Value, input.Name, input.Symbol, input.ReferenceFactor, input.DecimalPrecision, input.IsStandard, clock);

        await uow.SaveChangesAsync(ct);

        return new CreatedResponse(unitId);
    }
}
