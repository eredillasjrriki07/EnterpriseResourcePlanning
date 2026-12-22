using MasterData.Application.Abstractions;

namespace MasterData.Application.Categories.Attributes;

public sealed class GetAttributesHandler(ICategoryQueries queries)
{
    public Task<IReadOnlyList<AttributeDetails>> HandleAsync(bool includeInactive, CancellationToken ct) =>
        queries.GetAttributesAsync(includeInactive, ct);
}
