using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Errors;
using MasterData.Domain.UoM;

namespace MasterData.Application.UnitsOfMeasure.Conversions;

public sealed class CreateConversionHandler(
    IUomClassRepository classes,
    IUomConversionRepository conversions,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<CreatedResponse> HandleAsync(CreateConversionRequest input, CancellationToken ct)
    {
        var from = await GetUnitAsync(input.FromUomId, ct);
        var to = await GetUnitAsync(input.ToUomId, ct);
        var existing = await conversions.GetBetweenAsync(from.Id, to.Id, ct);

        var conversion = UomConversion.Create(
            from, to, input.Numerator, input.Denominator, input.EffectiveFrom, input.EffectiveTo, existing, clock);

        conversions.Add(conversion);
        await uow.SaveChangesAsync(ct);

        return new CreatedResponse(conversion.Id);
    }

    private async Task<UnitOfMeasure> GetUnitAsync(Guid unitId, CancellationToken ct)
    {
        var uomClass = await classes.GetByUnitIdAsync(unitId, ct)
            ?? throw MasterDataErrors.UnitNotFound();

        return uomClass.Units.Single(unit => unit.Id == unitId);
    }
}
