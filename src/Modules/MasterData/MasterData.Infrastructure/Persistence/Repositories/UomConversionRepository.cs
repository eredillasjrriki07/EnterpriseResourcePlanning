using MasterData.Application.Abstractions;
using MasterData.Domain.UoM;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Repositories;

public sealed class UomConversionRepository(MasterDataDbContext db)
    : Repository<UomConversion>(db), IUomConversionRepository
{
    public async Task<IReadOnlyList<UomConversion>> GetBetweenAsync(Guid uomId, Guid otherUomId, CancellationToken ct) =>
        await Db.UomConversions
            .Where(c => c.FromUomId == uomId && c.ToUomId == otherUomId ||
                        c.FromUomId == otherUomId && c.ToUomId == uomId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<UomConversion>> GetAmongAsync(IReadOnlyCollection<Guid> uomIds, CancellationToken ct) =>
        await Db.UomConversions
            .Where(c => uomIds.Contains(c.FromUomId) && uomIds.Contains(c.ToUomId))
            .ToListAsync(ct);
}
