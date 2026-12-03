namespace Identity.Application.Roles;

public sealed record CreateRoleRequest(string Name, string? Description, IReadOnlyList<string>? Permissions);
public sealed record CreateRoleResponse(Guid RoleId);
public sealed record UpdateRoleRequest(string Name, string? Description, string Version);
public sealed record SetRolePermissionsRequest(IReadOnlyList<string>? Permissions, string Version);
public sealed record SearchRolesRequest(
    string? Text,
    string? SortBy,
    bool Descending,
    int? Page,
    int? Size
);