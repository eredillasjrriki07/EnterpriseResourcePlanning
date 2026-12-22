using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.UsageChecks;
using MasterData.Domain.Items;

namespace MasterData.Application.Items;

public sealed class UpdateItemHandler(
    IItemRepository items,
    ItemBuilder builder,
    ItemAttributeApplier attributeApplier,
    UsageGuard usage,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid itemId, UpdateItemRequest input, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(itemId, ct)
            ?? throw ApplicationErrors.ItemNotFound();

        items.SetExpectedVersion(item, input.Version); // 409 if someone else changed it meanwhile

        await ChangeCodeAsync(item, input.ItemCode, ct);

        var categoryChanges = item.PrimaryCategoryId != input.CategoryId;

        item.UpdateDetails(
            input.Name,
            input.Description,
            await builder.GetCategoryRefAsync(input.CategoryId, ct),
            input.IsSellable,
            input.IsPurchasable,
            clock
        );

        // Not checked on every edit: a newly required attribute must not block a simple rename
        if (categoryChanges || input.Attributes is { Count: > 0 })
            await attributeApplier.ApplyAsync(item, input.Attributes, ct);

        await uow.SaveChangesAsync(ct);
    }

    private async Task ChangeCodeAsync(Item item, string? requested, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(requested))
            return;

        var code = ItemCode.Create(requested);
        if (code == item.ItemCode)
            return;

        if (await items.CodeExistsAsync(code.Value, ct))
            throw ApplicationErrors.ItemCodeTaken();

        item.ChangeCode(code, await usage.HasAnyReferencesAsync(MasterDataRecordType.Item, item.Id, ct), clock);
    }
}
