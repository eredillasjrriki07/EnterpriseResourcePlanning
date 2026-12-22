using MasterData.Application.Abstractions;

namespace MasterData.Application.UnitsOfMeasure.Classes;

public sealed class GetUomClassesHandler(IUomQueries queries)
{
    public Task<IReadOnlyList<UomClassDetails>> HandleAsync(bool includeInactive, CancellationToken ct) =>
        queries.GetClassesAsync(includeInactive, ct);
}
