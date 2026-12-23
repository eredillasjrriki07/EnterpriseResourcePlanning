using MasterData.Contracts.Directories;
using MasterData.Domain.Common;
using MasterData.Domain.Items;
using MasterData.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Directories;

public sealed class ItemDirectory(MasterDataDbContext db) : IItemDirectory
{
    public async Task<ItemSummary?> GetAsync(Guid itemId, CancellationToken ct) =>
        (await GetManyAsync([itemId], ct)).GetValueOrDefault(itemId);

    public async Task<IReadOnlyDictionary<Guid, ItemSummary>> GetManyAsync(IEnumerable<Guid> itemIds, CancellationToken ct)
    {
        var ids = itemIds.Distinct().ToList();

        if (ids.Count == 0)
            return new Dictionary<Guid, ItemSummary>();

        var items = await db.Items.AsNoTracking().Where(i => ids.Contains(i.Id)).ToListAsync(ct);
        return items.ToDictionary(item => item.Id, ToSummary);
    }

    public async Task<ItemSummary?> FindByCodeAsync(string itemCode, CancellationToken ct)
    {
        var code = itemCode.Trim().ToUpperInvariant();
        var item = await db.Items.AsNoTracking().FirstOrDefaultAsync(i => i.ItemCode.Value == code, ct);

        return item is null ? null : ToSummary(item);
    }

    public async Task<ItemSummary?> FindByBarcodeAsync(string barcode, CancellationToken ct)
    {
        var value = barcode.Trim().ToUpperInvariant();

        var matches = await db.Set<ItemIdentifier>()
            .AsNoTracking()
            .Where(i => i.Value == value && (i.Type == ItemIdentifierType.Gtin || i.Type == ItemIdentifierType.Barcode))
            .Select(i => new { i.ItemId, i.Type, i.Scope })
            .ToListAsync(ct);

        // A GTIN is worldwide, a barcode without a scope is ours, and one with a scope belongs to someone else.
        // When the best match is still two different items, find nothing: a wrong item is worse than none.
        var best = matches
            .GroupBy(m => m.Type == ItemIdentifierType.Gtin ? 0 : m.Scope.Length == 0 ? 1 : 2)
            .OrderBy(group => group.Key)
            .FirstOrDefault()?
            .Select(m => m.ItemId)
            .Distinct()
            .ToList();

        return best is [var itemId] ? await GetAsync(itemId, ct) : null;
    }

    private static ItemSummary ToSummary(Item item) => new(
        item.Id,
        item.ItemCode.Value,
        item.Name,
        item.ItemType switch
        {
            ItemType.Stocked => ItemKind.Stocked,
            ItemType.NonStock => ItemKind.NonStock,
            ItemType.Service => ItemKind.Service,
            _ => throw new ArgumentOutOfRangeException(nameof(item), item.ItemType, null)
        },
        item.Status == ItemStatus.Active,
        item.PrimaryCategoryId,
        item.IsSellable,
        item.IsPurchasable,
        item.IsStockTracked,
        item.UnitProfile is { } units
            ? new ItemUnits(units.BaseUomId, units.SalesUomId, units.PurchaseUomId, units.AllowedUomIds)
            : null);
}
