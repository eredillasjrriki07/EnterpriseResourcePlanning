using Identity.Application.Common;
using Identity.Domain.Users;

namespace Identity.Application.Users;

public enum UserSortField { DisplayName, Email, Status, CreatedAt, LastLoginAt }

public sealed record UserSearch(
    string? Text,
    UserStatus? Status,
    Guid? RoleId,
    UserSortField SortBy,
    bool Descending,
    PageRequest Page
);

public sealed record UserListItem(
    Guid Id,
    string Email,
    string DisplayName,
    UserStatus Status,
    DateTimeOffset? LastLoginAt
);

public sealed record RoleAssignmentView(
    Guid AssignmentId,
    Guid RoleId,
    string RoleName,
    string ScopeType,
    Guid? ScopeId
);

public sealed record UserDetails(
    Guid Id,
    string Email,
    string DisplayName,
    UserStatus Status,
    bool MustChangePassword,
    DateTimeOffset CreatedAt,
    DateTimeOffset? LastLoginAt,
    IReadOnlyList<RoleAssignmentView> RoleAssignments,
    string Version // send this back in PUT /users/{id}
);   