using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.UsageChecks;
using MasterData.Domain.Errors;
using MasterData.Domain.UoM;

namespace MasterData.Application.UnitsOfMeasure.Conversions;

// Ends a conversion, and optionally starts its replacement the next day, in one transaction.
// They go together because the replacement would overlap the old one if it were created first.
public sealed class RetireConversionHandler(
    IUomConversionRepository conversions,
    IUomClassRepository classes,
    IItemRepository items,
    UomCompatibilityLoader compatibilityLoader,
    UsageGuard usage,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<RetireConversionResponse> HandleAsync(
        Guid conversionId, RetireConversionRequest input, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);

        if (input.EndDate < today || input.EndDate == DateOnly.MaxValue)
            throw ValidationException.ForField("endDate", "The end date must be today or later.");

        var conversion = await conversions.GetByIdAsync(conversionId, ct)
            ?? throw ApplicationErrors.UomConversionNotFound();

        conversions.SetExpectedVersion(conversion, input.Version);

        conversion.Retire(input.EndDate, clock);
        var nextDay = conversion.EffectiveTo!.Value.AddDays(1); // Retire may have kept an earlier end date

        UomConversion? replacement = null;

        if (input.Replacement is { } next)
        {
            replacement = UomConversion.Create(
                await GetUnitAsync(conversion.FromUomId, ct),
                await GetUnitAsync(conversion.ToUomId, ct),
                next.Numerator,
                next.Denominator,
                nextDay,
                next.EffectiveTo,
                await conversions.GetBetweenAsync(conversion.FromUomId, conversion.ToUomId, ct),
                clock
            );
            conversions.Add(replacement);
        }
        else
        {
            await usage.EnsureNoOpenReferencesAsync(MasterDataRecordType.UomConversion, conversion.Id, ct);
        }

        await EnsureItemsStillConvertAsync(conversion, replacement, nextDay, ct);

        await uow.SaveChangesAsync(ct);

        return new RetireConversionResponse(replacement?.Id);
    }

    // No active item may lose its only way back to the base unit
    private async Task EnsureItemsStillConvertAsync(
        UomConversion retired, UomConversion? replacement, DateOnly asOf, CancellationToken ct)
    {
        var affected = await items.GetActiveUsingBothUnitsAsync(retired.FromUomId, retired.ToUomId, ct);
        if (affected.Count == 0)
            return;

        // The repository returns the tracked conversion, so its new end date is already taken into account
        var loaded = await compatibilityLoader.LoadAsync([retired.FromUomId, retired.ToUomId], ct);
        var compatibility = replacement is null ? loaded : loaded.With(replacement);

        foreach (var item in affected)
        {
            // Only items whose base unit is one side of this conversion can depend on it
            var baseId = item.UnitProfile!.BaseUomId;
            Guid? otherId =
                baseId == retired.FromUomId ? retired.ToUomId :
                baseId == retired.ToUomId ? retired.FromUomId :
                null;

            if (otherId is { } uomId && !item.CanConvertToBase(uomId, compatibility, asOf))
                throw ApplicationErrors.ConversionUsedByItems();
        }
    }

    private async Task<UnitOfMeasure> GetUnitAsync(Guid unitId, CancellationToken ct)
    {
        var uomClass = await classes.GetByUnitIdAsync(unitId, ct)
            ?? throw MasterDataErrors.UnitNotFound();

        return uomClass.Units.Single(unit => unit.Id == unitId);
    }
}
