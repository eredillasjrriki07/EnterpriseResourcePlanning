using MasterData.Domain.Categories;

namespace MasterData.Application.Abstractions;

public interface IAttributeDefinitionRepository : IRepository<AttributeDefinition>
{
    Task<bool> CodeExistsAsync(string code, CancellationToken ct);
    Task<IReadOnlyList<AttributeDefinition>> GetAllAsync(CancellationToken ct); // inactive ones too
}
