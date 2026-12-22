using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Common;
using MasterData.Domain.Items;

namespace MasterData.Application.Items;

// Builds a complete, checked item without saving it. Shared by CreateItemHandler and the import.
public sealed class ItemBuilder(
    IItemRepository items,
    IItemCategoryRepository categories,
    UomCompatibilityLoader compatibilityLoader,
    ItemAttributeApplier attributeApplier,
    IClock clock
)
{
    public async Task<Item> BuildAsync(CreateItemRequest input, ItemCode code, CancellationToken ct)
    {
        var category = await GetCategoryRefAsync(input.CategoryId, ct);
        var profile = input.Units?.ToProfile();
        var conversions = input.Conversions ?? [];

        var unitIds = UnitIds(profile, conversions);
        var compatibility = await compatibilityLoader.LoadAsync(unitIds, ct);
        compatibility.EnsureActive(unitIds);

        // The item's own conversions (1 CASE = 12 EA) must exist before its units are checked against
        // them. So the item starts with only its base unit, and gets the full profile at the end.
        var baseOnly = profile is null ? null : ItemUnitProfile.Create(profile.BaseUomId, null, null, null);

        var item = Item.Create(
            code,
            input.Name,
            input.Description,
            RequestGuard.Defined(input.ItemType, "itemType"),
            category,
            input.IsSellable,
            input.IsPurchasable,
            baseOnly,
            compatibility,
            clock
        );

        foreach (var c in conversions)
            item.AddUomConversion(c.FromUomId, c.ToUomId, c.Numerator, c.Denominator, c.Label, clock);

        if (profile is not null)
            item.SetUnitProfile(profile, compatibility, clock);

        foreach (var identifier in input.Identifiers ?? [])
            await AddIdentifierAsync(item, identifier, ct);

        await attributeApplier.ApplyAsync(item, input.Attributes, ct);

        return item;
    }

    public async Task<Guid> AddIdentifierAsync(Item item, ItemIdentifierInput input, CancellationToken ct)
    {
        var id = item.AddIdentifier(input.ToData(), clock);

        // Checked after adding, because the Domain normalizes the value and the scope
        var added = item.Identifiers.Single(identifier => identifier.Id == id);

        if (await items.IdentifierExistsAsync(added.Type, added.Value, added.Scope, item.Id, ct))
            throw ApplicationErrors.ItemIdentifierTaken();

        return id;
    }

    public async Task<ItemCategoryRef?> GetCategoryRefAsync(Guid? categoryId, CancellationToken ct)
    {
        if (categoryId is not { } id)
            return null;

        var category = await categories.GetByIdAsync(id, ct)
            ?? throw ApplicationErrors.CategoryNotFound();

        return new ItemCategoryRef(category.Id, category.Status == ActiveStatus.Active);
    }

    private static IReadOnlyCollection<Guid> UnitIds(ItemUnitProfile? profile, IReadOnlyList<ItemConversionInput> conversions) =>
        (profile?.AllowedUomIds ?? [])
            .Concat(conversions.SelectMany(c => new[] { c.FromUomId, c.ToUomId }))
            .Distinct()
            .ToList();
}
