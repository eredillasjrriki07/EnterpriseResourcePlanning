using ERP.MasterData.Domain.Categories;
using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Time;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Domain.Categories;

public sealed class ItemCategory : MasterDataAggregateRoot
{
    public CategoryCode CategoryCode { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public Guid? ParentCategoryId { get; private set; }
    public int SortOrder { get; private set; }
    public ActiveStatus Status { get; private set; }

    private ItemCategory() { }

    private ItemCategory(CategoryCode code, string name, string? description, Guid? parentId, int sortOrder, DateTimeOffset now)
        : base(GuidV7.New(), now)
    {
        CategoryCode = code;
        Name = name;
        Description = description;
        ParentCategoryId = parentId;
        SortOrder = sortOrder;
        Status = ActiveStatus.Active;
    }

    /// <param name="parent">The parent category, or null for a root. It must be active.</param>
    public static ItemCategory Create(CategoryCode code, string name, string? description, ItemCategory? parent, int sortOrder, IClock clock)
    {
        if (parent is not null && parent.Status != ActiveStatus.Active) throw MasterDataErrors.CategoryInactive();

        var now = clock.UtcNow;
        var category = new ItemCategory(
            code, 
            Guard.Text(name, "Category name", 150),
            Guard.OptionalText(description, "Description", 1000),
            parent?.Id, 
            sortOrder, 
            now
        );

        category.Raise(new ItemCategoryChanged(GuidV7.New(), now, category.Id, code.Value, ChangeKind.Created, []));
        return category;
    }

    public void Update(string name, string? description, int sortOrder, IClock clock)
    {
        EnsureActive();
        var newName = Guard.Text(name, "Category name", 150);
        var newDescription = Guard.OptionalText(description, "Description", 1000);

        var changed = new List<string>();
        if (Name != newName) changed.Add(nameof(Name));
        if (Description != newDescription) changed.Add(nameof(Description));
        if (SortOrder != sortOrder) changed.Add(nameof(SortOrder));
        if (changed.Count == 0) return;

        Name = newName;
        Description = newDescription;
        SortOrder = sortOrder;
        Touch(clock.UtcNow);
        Raise(new ItemCategoryChanged(GuidV7.New(), clock.UtcNow, Id, CategoryCode.Value, ChangeKind.Updated, changed));
    }

    /// <param name="newParent">Null moves the category to the root.</param>
    /// <param name="ancestorIdsOfNewParent">Ids of the new parent's ancestors, loaded by the handler.</param>
    public void MoveTo(ItemCategory? newParent, IReadOnlyCollection<Guid> ancestorIdsOfNewParent, IClock clock)
    {
        EnsureActive();
        if (newParent is not null)
        {
            if (newParent.Status != ActiveStatus.Active) throw MasterDataErrors.CategoryInactive();
            if (newParent.Id == Id || ancestorIdsOfNewParent.Contains(Id)) throw MasterDataErrors.CategoryCycle();
        }
        if (ParentCategoryId == newParent?.Id) return;

        ParentCategoryId = newParent?.Id;
        Touch(clock.UtcNow);
        Raise(new ItemCategoryChanged(GuidV7.New(), clock.UtcNow, Id, CategoryCode.Value, ChangeKind.Updated, [nameof(ParentCategoryId)]));
    }

    /// <summary>Counts come from the handler. Deactivation is blocked while children or items are still active.</summary>
    public void Deactivate(int activeChildCount, int activeItemCount, IClock clock)
    {
        if (Status == ActiveStatus.Inactive) throw MasterDataErrors.CategoryAlreadyInactive();
        if (activeChildCount > 0) throw MasterDataErrors.CategoryHasActiveChildren();
        if (activeItemCount > 0) throw MasterDataErrors.CategoryHasActiveItems();

        Status = ActiveStatus.Inactive;
        Touch(clock.UtcNow);
        Raise(new ItemCategoryChanged(GuidV7.New(), clock.UtcNow, Id, CategoryCode.Value, ChangeKind.Updated, [nameof(Status)]));
    }

    public void Reactivate(bool parentIsActive, IClock clock)
    {
        if (Status == ActiveStatus.Active) throw MasterDataErrors.CategoryAlreadyActive();
        if (ParentCategoryId.HasValue && !parentIsActive) throw MasterDataErrors.CategoryInactive();

        Status = ActiveStatus.Active;
        Touch(clock.UtcNow);
        Raise(new ItemCategoryChanged(GuidV7.New(), clock.UtcNow, Id, CategoryCode.Value, ChangeKind.Updated, [nameof(Status)]));
    }

    private void EnsureActive()
    {
        if (Status != ActiveStatus.Active) throw MasterDataErrors.CategoryInactive();
    }
}