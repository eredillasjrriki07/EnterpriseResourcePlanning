using MasterData.Application.Abstractions;
using MasterData.Domain.Common;
using MasterData.Domain.Items;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Repositories;

public sealed class ItemRepository(MasterDataDbContext db) : Repository<Item>(db), IItemRepository
{
    protected override IQueryable<Item> Aggregates => Db.Items
        .Include(i => i.Identifiers)
        .Include(i => i.AttributeValues)
        .Include(i => i.UomConversions)
        .AsSplitQuery();

    public Task<bool> CodeExistsAsync(string code, CancellationToken ct) =>
        Db.Items.AnyAsync(i => i.ItemCode.Value == code, ct);

    public Task<bool> IdentifierExistsAsync(
        ItemIdentifierType type, string value, string scope, Guid excludingItemId, CancellationToken ct) =>
        Db.Set<ItemIdentifier>().AnyAsync(
            i => i.Type == type && i.Value == value && i.Scope == scope && i.ItemId != excludingItemId, ct);

    public Task<int> CountActiveInCategoryAsync(Guid categoryId, CancellationToken ct) =>
        Db.Items.CountAsync(i => i.PrimaryCategoryId == categoryId && i.Status == ItemStatus.Active, ct);

    public Task<bool> AnyActiveUsingUnitsAsync(IReadOnlyCollection<Guid> uomIds, CancellationToken ct) =>
        Db.Items.AnyAsync(
            i => i.Status == ItemStatus.Active &&
                 i.UnitProfile != null &&
                 i.UnitProfile.AllowedUomIds.Any(id => uomIds.Contains(id)),
            ct);

    // The unit profile, the packaging conversions, and the unit a supplier sells in
    public async Task<bool> AnyUsingUnitAsync(Guid uomId, CancellationToken ct) =>
        await Db.Items.AnyAsync(i => i.UnitProfile != null && i.UnitProfile.AllowedUomIds.Contains(uomId), ct) ||
        await Db.Set<ItemUomConversion>().AnyAsync(c => c.FromUomId == uomId || c.ToUomId == uomId, ct) ||
        await Db.SupplierItemReferences.AnyAsync(r => r.DefaultPurchaseUomId == uomId, ct);

    public async Task<IReadOnlyList<Item>> GetActiveUsingBothUnitsAsync(
        Guid firstUomId, Guid secondUomId, CancellationToken ct) =>
        await Db.Items
            .Include(i => i.UomConversions)
            .Where(i => i.Status == ItemStatus.Active &&
                        i.UnitProfile != null &&
                        i.UnitProfile.AllowedUomIds.Contains(firstUomId) &&
                        i.UnitProfile.AllowedUomIds.Contains(secondUomId))
            .ToListAsync(ct);
}
