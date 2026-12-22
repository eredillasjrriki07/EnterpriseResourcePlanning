using MasterData.Application.UnitsOfMeasure;

namespace MasterData.Application.Abstractions;

public interface IUomQueries
{
    Task<IReadOnlyList<UomClassDetails>> GetClassesAsync(bool includeInactive, CancellationToken ct); // with their units
    Task<UomClassDetails?> GetClassAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<UomConversionDetails>> GetConversionsAsync(Guid? uomId, DateOnly? effectiveOn, CancellationToken ct);

    // IsActive is true only when the unit AND its class are active
    Task<IReadOnlyList<UomUnitInfo>> GetUnitsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task<Guid?> FindUnitIdByCodeAsync(string code, CancellationToken ct);
}
