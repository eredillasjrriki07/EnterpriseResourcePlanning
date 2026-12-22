using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.Items.Units;

public sealed class AddItemConversionHandler(
    IItemRepository items,
    UomCompatibilityLoader compatibilityLoader,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid itemId, ItemConversionInput input, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(itemId, ct)
            ?? throw ApplicationErrors.ItemNotFound();

        Guid[] unitIds = [input.FromUomId, input.ToUomId];
        (await compatibilityLoader.LoadAsync(unitIds, ct)).EnsureActive(unitIds);

        item.AddUomConversion(input.FromUomId, input.ToUomId, input.Numerator, input.Denominator, input.Label, clock);

        await uow.SaveChangesAsync(ct);
    }
}
