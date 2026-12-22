using MasterData.Application.Abstractions;

namespace MasterData.Application.UnitsOfMeasure.Conversions;

public sealed class GetConversionsHandler(IUomQueries queries)
{
    // Both filters are optional: one unit, and the conversions in effect on a date
    public Task<IReadOnlyList<UomConversionDetails>> HandleAsync(Guid? uomId, DateOnly? effectiveOn, CancellationToken ct) =>
        queries.GetConversionsAsync(uomId, effectiveOn, ct);
}
