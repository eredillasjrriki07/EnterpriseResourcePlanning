using MasterData.Domain.UoM;

namespace MasterData.Application.Abstractions;

public interface IUomClassRepository : IRepository<UomClass>
{
    Task<UomClass?> GetByUnitIdAsync(Guid unitId, CancellationToken ct);
    Task<bool> ClassCodeExistsAsync(string classCode, CancellationToken ct);
    Task<bool> UnitCodeExistsAsync(string unitCode, CancellationToken ct); // unique across all classes
}
