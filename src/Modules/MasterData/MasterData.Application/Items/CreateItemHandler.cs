using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Items;

namespace MasterData.Application.Items;

public sealed class CreateItemHandler(
    IItemRepository items,
    ItemBuilder builder,
    CodeGenerator codes,
    IUnitOfWork uow
)
{
    public async Task<CreateItemResponse> HandleAsync(CreateItemRequest input, CancellationToken ct)
    {
        var code = await ResolveCodeAsync(input.ItemCode, ct);
        var item = await builder.BuildAsync(input, code, ct);

        items.Add(item);
        await uow.SaveChangesAsync(ct);

        return new CreateItemResponse(item.Id, code.Value);
    }

    private async Task<ItemCode> ResolveCodeAsync(string? requested, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(requested))
            return ItemCode.Create(await codes.NextItemCodeAsync(value => items.CodeExistsAsync(value, ct), ct));

        var code = ItemCode.Create(requested);

        return await items.CodeExistsAsync(code.Value, ct)
            ? throw ApplicationErrors.ItemCodeTaken()
            : code;
    }
}
