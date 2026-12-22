using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.UoM;

namespace MasterData.Application.UnitsOfMeasure.Classes;

public sealed class CreateUomClassHandler(IUomClassRepository classes, IClock clock, IUnitOfWork uow)
{
    public async Task<CreatedResponse> HandleAsync(CreateUomClassRequest input, CancellationToken ct)
    {
        var uomClass = UomClass.Create(
            input.ClassCode,
            input.Name,
            RequestGuard.Defined(input.DimensionType, "dimensionType"),
            input.ReferenceUnitCode,
            input.ReferenceUnitName,
            input.ReferenceUnitSymbol,
            input.DecimalPrecision,
            input.IsStandard,
            clock
        );

        // Checked after Create, because Create normalizes the codes
        if (await classes.ClassCodeExistsAsync(uomClass.ClassCode, ct))
            throw ApplicationErrors.UomClassCodeTaken();

        if (await classes.UnitCodeExistsAsync(uomClass.ReferenceUnit.Code.Value, ct))
            throw ApplicationErrors.UomCodeTaken();

        classes.Add(uomClass);
        await uow.SaveChangesAsync(ct);

        return new CreatedResponse(uomClass.Id);
    }
}
