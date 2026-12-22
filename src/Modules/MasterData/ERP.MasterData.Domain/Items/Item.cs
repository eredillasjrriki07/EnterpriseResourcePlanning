using ERP.MasterData.Domain.Common;
using ERP.MasterData.Domain.Items;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Time;
using MasterData.Domain.Categories;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Domain.Items;

public sealed class Item : MasterDataAggregateRoot
{
    private readonly List<ItemIdentifier> _identifiers = [];
    private readonly List<ItemAttributeValue> _attributeValues = [];
    private readonly List<ItemUomConversion> _uomConversions = [];

    public ItemCode ItemCode { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    /// <summary>Fixed at creation. Changing type later would orphan stock and service semantics.</summary>
    public ItemType ItemType { get; private set; }

    public ItemStatus Status { get; private set; }
    public Guid? PrimaryCategoryId { get; private set; }
    public bool IsSellable { get; private set; }
    public bool IsPurchasable { get; private set; }

    /// <summary>Derived from ItemType: only Stocked items are tracked, so a service can never be.</summary>
    public bool IsStockTracked { get; private set; }

    public ItemUnitProfile? UnitProfile { get; private set; }

    public IReadOnlyCollection<ItemIdentifier> Identifiers => _identifiers.AsReadOnly();
    public IReadOnlyCollection<ItemAttributeValue> AttributeValues => _attributeValues.AsReadOnly();
    public IReadOnlyCollection<ItemUomConversion> UomConversions => _uomConversions.AsReadOnly();

    private Item() { }

    private Item(ItemCode code, string name, string? description, ItemType type, Guid? categoryId, bool isSellable, bool isPurchasable, DateTimeOffset now)
        : base(GuidV7.New(), now)
    {
        ItemCode = code;
        Name = name;
        Description = description;
        ItemType = type;
        PrimaryCategoryId = categoryId;
        IsSellable = isSellable;
        IsPurchasable = isPurchasable;
        IsStockTracked = type == ItemType.Stocked;
        Status = ItemStatus.Active;
    }

    // -------------------------------lifecycle--------------------------------- 

    public static Item Create(ItemCode code, string name, string? description, ItemType type, ItemCategoryRef? category, bool isSellable, bool isPurchasable, ItemUnitProfile? unitProfile, IUomCompatibility uomCompatibility, IClock clock)
    {
        if (category is { IsActive: false }) throw MasterDataErrors.CategoryInactive();
        if (type == ItemType.Stocked && unitProfile is null) throw MasterDataErrors.BaseUomRequired();

        var now = clock.UtcNow;
        var item = new Item(
            code,
            Guard.Text(name, "Item name", 250),
            Guard.OptionalText(description, "Description", 2000),
            type,
            category?.Id,
            isSellable,
            isPurchasable,
            now
        );

        if (unitProfile is not null) item.ApplyUnitProfile(unitProfile, uomCompatibility, DateOnly.FromDateTime(now.UtcDateTime));

        item.Raise(new ItemCreated(GuidV7.New(), now, item.Id, code.Value, type));
        return item;
    }

    public void UpdateDetails(string name, string? description, ItemCategoryRef? category, bool isSellable, bool isPurchasable, IClock clock)
    {
        EnsureActive();
        if (category is { IsActive: false }) throw MasterDataErrors.CategoryInactive();

        var newName = Guard.Text(name, "Item name", 250);
        var newDescription = Guard.OptionalText(description, "Description", 2000);

        var changed = new List<string>();
        if (Name != newName) changed.Add(nameof(Name));
        if (Description != newDescription) changed.Add(nameof(Description));
        if (PrimaryCategoryId != category?.Id) changed.Add(nameof(PrimaryCategoryId));
        if (IsSellable != isSellable) changed.Add(nameof(IsSellable));
        if (IsPurchasable != isPurchasable) changed.Add(nameof(IsPurchasable));
        if (changed.Count == 0) return;

        Name = newName;
        Description = newDescription;
        PrimaryCategoryId = category?.Id;
        IsSellable = isSellable;
        IsPurchasable = isPurchasable;

        // Attribute values that no longer apply to the new category are the handler's concern
        // (it holds the definitions), see PruneInapplicableAttributes below.
        Touch(clock.UtcNow);
        Raise(new ItemUpdated(GuidV7.New(), clock.UtcNow, Id, changed));
    }

    /// <param name="hasTransactionReferences">Answer from IMasterDataUsageCheck, resolved by the handler.</param>
    public void ChangeCode(ItemCode newCode, bool hasTransactionReferences, IClock clock)
    {
        EnsureActive();
        if (newCode == ItemCode) return;
        if (hasTransactionReferences) throw MasterDataErrors.ItemCodeImmutable();

        ItemCode = newCode;
        Touch(clock.UtcNow);
        Raise(new ItemUpdated(GuidV7.New(), clock.UtcNow, Id, [nameof(ItemCode)]));
    }

    public void Deactivate(IClock clock)
    {
        if (Status == ItemStatus.Inactive) throw MasterDataErrors.ItemAlreadyInactive();
        Status = ItemStatus.Inactive;
        Touch(clock.UtcNow);
        Raise(new ItemDeactivated(GuidV7.New(), clock.UtcNow, Id));
    }

    public void Reactivate(ItemCategoryRef? category, IClock clock)
    {
        if (Status == ItemStatus.Active) throw MasterDataErrors.ItemAlreadyActive();
        if (category is { IsActive: false }) throw MasterDataErrors.CategoryInactive();

        Status = ItemStatus.Active;
        Touch(clock.UtcNow);
        Raise(new ItemReactivated(GuidV7.New(), clock.UtcNow, Id));
    }

    // ------------------------------units---------------------------------- 

    public void SetUnitProfile(ItemUnitProfile profile, IUomCompatibility uomCompatibility, IClock clock)
    {
        EnsureActive();
        if (UnitProfile is not null && UnitProfile.Equals(profile)) return;

        ApplyUnitProfile(profile, uomCompatibility, DateOnly.FromDateTime(clock.UtcNow.UtcDateTime));
        Touch(clock.UtcNow);
        Raise(new ItemUpdated(GuidV7.New(), clock.UtcNow, Id, [nameof(UnitProfile)]));
    }

    public void AddUomConversion(Guid fromUomId, Guid toUomId, decimal numerator, decimal denominator, string? label, IClock clock)
    {
        EnsureActive();
        if (_uomConversions.Any(c => c.Connects(fromUomId, toUomId))) throw MasterDataErrors.ItemUomConversionDuplicate();

        _uomConversions.Add(ItemUomConversion.Create(Id, fromUomId, toUomId, numerator, denominator, label));
        Touch(clock.UtcNow);
        Raise(new ItemUpdated(GuidV7.New(), clock.UtcNow, Id, [nameof(UomConversions)]));
    }

    public void RemoveUomConversion(Guid conversionId, IClock clock)
    {
        EnsureActive();
        var conversion = _uomConversions.FirstOrDefault(c => c.Id == conversionId)
                         ?? throw MasterDataErrors.ItemUomConversionNotFound();

        // Sales/purchase units that only convert through this packaging would break.
        if (UnitProfile is not null &&
            (UnitProfile.SalesUomId is { } s && conversion.Connects(s, UnitProfile.BaseUomId) ||
             UnitProfile.PurchaseUomId is { } p && conversion.Connects(p, UnitProfile.BaseUomId)))
            throw MasterDataErrors.ItemUomConversionInUse();

        _uomConversions.Remove(conversion);
        Touch(clock.UtcNow);
        Raise(new ItemUpdated(GuidV7.New(), clock.UtcNow, Id, [nameof(UomConversions)]));
    }

    // --------------------------------identifiers-------------------------------- 

    public Guid AddIdentifier(ItemIdentifierData data, IClock clock)
    {
        EnsureActive();
        if (_identifiers.Any(i => i.Matches(data))) throw MasterDataErrors.ItemIdentifierDuplicate();

        var identifier = ItemIdentifier.Create(Id, data);
        if (identifier.IsPrimary)
            foreach (var other in _identifiers.Where(i => i.Type == identifier.Type)) other.IsPrimary = false;

        _identifiers.Add(identifier);
        Touch(clock.UtcNow);
        Raise(new ItemUpdated(GuidV7.New(), clock.UtcNow, Id, [nameof(Identifiers)]));
        return identifier.Id;
    }

    public void RemoveIdentifier(Guid identifierId, IClock clock)
    {
        EnsureActive();
        var identifier = _identifiers.FirstOrDefault(i => i.Id == identifierId) ?? throw MasterDataErrors.ItemIdentifierNotFound();

        _identifiers.Remove(identifier);
        Touch(clock.UtcNow);
        Raise(new ItemUpdated(GuidV7.New(), clock.UtcNow, Id, [nameof(Identifiers)]));
    }

    // -------------------------------attributes--------------------------------- 

    /// <param name="categoryPathIds">The item's primary category plus its ancestors, loaded by the handler.</param>
    public void SetAttributeValue(AttributeDefinition definition, string? rawValue, IReadOnlyCollection<Guid> categoryPathIds, IClock clock)
    {
        EnsureActive();
        if (!definition.AppliesTo(categoryPathIds)) throw MasterDataErrors.AttributeNotApplicable(definition.Code);

        var value = definition.Parse(rawValue);
        var existing = _attributeValues.FirstOrDefault(a => a.AttributeDefinitionId == definition.Id);

        if (existing is null) _attributeValues.Add(ItemAttributeValue.Create(Id, definition, value));
        else if (existing.Value.Equals(value)) return;
        else existing.Replace(value);

        Touch(clock.UtcNow);
        Raise(new ItemUpdated(GuidV7.New(), clock.UtcNow, Id, [$"Attribute:{definition.Code}"]));
    }

    public void ClearAttributeValue(AttributeDefinition definition, IClock clock)
    {
        EnsureActive();
        var existing = _attributeValues.FirstOrDefault(a => a.AttributeDefinitionId == definition.Id);
        if (existing is null) return;
        if (definition.IsRequired) throw MasterDataErrors.AttributeRequiredMissing(definition.Code);

        _attributeValues.Remove(existing);
        Touch(clock.UtcNow);
        Raise(new ItemUpdated(GuidV7.New(), clock.UtcNow, Id, [$"Attribute:{definition.Code}"]));
    }

    /// <summary>Called by the handler after a category change to drop values whose definition no longer applies.</summary>
    public void PruneInapplicableAttributes(IEnumerable<AttributeDefinition> definitions, IReadOnlyCollection<Guid> categoryPathIds, IClock clock)
    {
        var inapplicable = definitions
            .Where(d => !d.AppliesTo(categoryPathIds))
            .Select(d => d.Id)
            .ToHashSet();

        if (_attributeValues.RemoveAll(a => inapplicable.Contains(a.AttributeDefinitionId)) > 0)
            Touch(clock.UtcNow);
    }

    /// <summary>Throws for the first required attribute (applicable to this item) that has no value.</summary>
    public void EnsureRequiredAttributes(IEnumerable<AttributeDefinition> definitions, IReadOnlyCollection<Guid> categoryPathIds)
    {
        foreach (var d in definitions.Where(d => d is { IsRequired: true, Status: ActiveStatus.Active } && d.AppliesTo(categoryPathIds)))
        {
            if (_attributeValues.All(a => a.AttributeDefinitionId != d.Id))
                throw MasterDataErrors.AttributeRequiredMissing(d.Code);
        }
    }

    // ---------------------------------------------------------------- helpers

    /// <summary>Is there a way to express this unit in the item's base unit on the given date?</summary>
    public bool CanConvertToBase(Guid uomId, IUomCompatibility compat, DateOnly asOf)
    {
        if (UnitProfile is null) return false;
        var baseId = UnitProfile.BaseUomId;
        return uomId == baseId || _uomConversions.Any(c => c.Connects(uomId, baseId)) || compat.CanConvert(uomId, baseId, asOf);
    }

    private void ApplyUnitProfile(ItemUnitProfile profile, IUomCompatibility compat, DateOnly asOf)
    {
        var previous = UnitProfile;
        UnitProfile = profile;

        // Every allowed unit must reach the base unit, through an item packaging conversion or a general one.
        foreach (var uomId in profile.AllowedUomIds)
        {
            if (!CanConvertToBase(uomId, compat, asOf))
            {
                UnitProfile = previous;
                throw MasterDataErrors.UomCannotConvert(uomId);
            }
        }
    }

    private void EnsureActive()
    {
        if (Status != ItemStatus.Active) throw MasterDataErrors.ItemInactive();
    }
}

/// <summary>Minimal view of a category as seen by Item, so the aggregates stay decoupled.</summary>
public sealed record ItemCategoryRef(Guid Id, bool IsActive);