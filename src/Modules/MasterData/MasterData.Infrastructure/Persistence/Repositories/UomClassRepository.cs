using MasterData.Application.Abstractions;
using MasterData.Domain.UoM;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Repositories;

public sealed class UomClassRepository(MasterDataDbContext db) : Repository<UomClass>(db), IUomClassRepository
{
    protected override IQueryable<UomClass> Aggregates => Db.UomClasses.Include(c => c.Units);

    public Task<UomClass?> GetByUnitIdAsync(Guid unitId, CancellationToken ct) =>
        Aggregates.FirstOrDefaultAsync(c => c.Units.Any(u => u.Id == unitId), ct);

    public Task<bool> ClassCodeExistsAsync(string classCode, CancellationToken ct) =>
        Db.UomClasses.AnyAsync(c => c.ClassCode == classCode, ct);

    public Task<bool> UnitCodeExistsAsync(string unitCode, CancellationToken ct) =>
        Db.UnitsOfMeasure.AnyAsync(u => u.Code.Value == unitCode, ct);
}
