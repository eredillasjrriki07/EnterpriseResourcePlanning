using MasterData.Domain.UoM;

namespace MasterData.Application.Abstractions;

// Both reads return every status and date, tracked. The callers check the dates.
public interface IUomConversionRepository : IRepository<UomConversion>
{
    Task<IReadOnlyList<UomConversion>> GetBetweenAsync(Guid uomId, Guid otherUomId, CancellationToken ct); // either direction
    Task<IReadOnlyList<UomConversion>> GetAmongAsync(IReadOnlyCollection<Guid> uomIds, CancellationToken ct);
}
