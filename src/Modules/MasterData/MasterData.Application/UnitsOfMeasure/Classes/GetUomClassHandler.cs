using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.UnitsOfMeasure.Classes;

public sealed class GetUomClassHandler(IUomQueries queries)
{
    public async Task<UomClassDetails> HandleAsync(Guid id, CancellationToken ct) =>
        await queries.GetClassAsync(id, ct) ?? throw ApplicationErrors.UomClassNotFound();
}
