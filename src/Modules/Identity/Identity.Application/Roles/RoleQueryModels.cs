using Identity.Application.Common;

namespace Identity.Application.Roles;

public enum RoleSortField { Name, PermissionCount }

public sealed record RoleSearch(
    string? Text,
    RoleSortField SortBy,
    bool Descending,
    PageRequest Page
);

public sealed record RoleListItem(
    Guid Id,
    string Name,
    string Description,
    bool IsSystem,
    int PermissionCount
);

public sealed record RoleDetails(
    Guid Id,
    string Name,
    string Description,
    bool IsSystem,
    IReadOnlyList<string> Permissions,
    string Version // send this back in PUT /roles/{id} and PUT /roles/{id}/permissions
);   