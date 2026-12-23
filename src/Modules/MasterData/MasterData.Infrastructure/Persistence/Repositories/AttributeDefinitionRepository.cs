using MasterData.Application.Abstractions;
using MasterData.Domain.Categories;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Repositories;

public sealed class AttributeDefinitionRepository(MasterDataDbContext db)
    : Repository<AttributeDefinition>(db), IAttributeDefinitionRepository
{
    protected override IQueryable<AttributeDefinition> Aggregates =>
        Db.AttributeDefinitions.Include(a => a.AllowedValues);

    public Task<bool> CodeExistsAsync(string code, CancellationToken ct) =>
        Db.AttributeDefinitions.AnyAsync(a => a.Code == code, ct);

    public async Task<IReadOnlyList<AttributeDefinition>> GetAllAsync(CancellationToken ct) =>
        await Aggregates.OrderBy(a => a.Code).ToListAsync(ct);
}
