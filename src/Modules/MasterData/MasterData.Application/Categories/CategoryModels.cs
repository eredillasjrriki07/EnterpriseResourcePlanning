using MasterData.Domain.Common;

namespace MasterData.Application.Categories;

// ---------- Requests ----------

public sealed record CreateCategoryRequest(
    string? CategoryCode,        // empty = generated (CAT-0001)
    string Name,
    string? Description,
    Guid? ParentCategoryId,
    int SortOrder
);

public sealed record CreateCategoryResponse(Guid CategoryId, string CategoryCode);
public sealed record UpdateCategoryRequest(string Name, string? Description, int SortOrder, string Version);
public sealed record MoveCategoryRequest(Guid? NewParentCategoryId, string Version); // null = move to the root

public sealed record CreateAttributeRequest(
    string Code,
    string Label,
    AttributeDataType DataType,
    bool IsRequired,
    IReadOnlyList<Guid>? ApplicableCategoryIds,   // empty = every category
    IReadOnlyList<AllowedValueInput>? AllowedValues // lookup attributes only
);

public sealed record UpdateAttributeRequest(
    string Label,
    bool IsRequired,
    IReadOnlyList<Guid>? ApplicableCategoryIds,
    string Version
);

public sealed record AllowedValueInput(string Code, string Label, int SortOrder);
public sealed record AddAllowedValueRequest(string Code, string Label, int SortOrder);
public sealed record UpdateAllowedValueRequest(string Label, int SortOrder, bool IsActive, string Version);

// ---------- Results ----------

public sealed record CategoryListItem(
    Guid Id,
    string CategoryCode,
    string Name,
    Guid? ParentCategoryId,
    int SortOrder,
    ActiveStatus Status
);

public sealed record CategoryNode(
    Guid Id,
    string CategoryCode,
    string Name,
    int SortOrder,
    ActiveStatus Status,
    IReadOnlyList<CategoryNode> Children
);

public sealed record CategoryDetails(
    Guid Id,
    string CategoryCode,
    string Name,
    string? Description,
    Guid? ParentCategoryId,
    int SortOrder,
    ActiveStatus Status,
    int ActiveItemCount,
    string Version
);

public sealed record AttributeDetails(
    Guid Id,
    string Code,
    string Label,
    AttributeDataType DataType,
    bool IsRequired,
    ActiveStatus Status,
    IReadOnlyList<Guid> ApplicableCategoryIds,
    IReadOnlyList<AllowedValueDetails> AllowedValues,
    string Version
);

public sealed record AllowedValueDetails(string Code, string Label, int SortOrder, bool IsActive);
