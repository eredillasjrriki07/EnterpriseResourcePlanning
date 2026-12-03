using Identity.Domain.Users;

namespace Identity.Application.Users;

public sealed record InviteUserRequest(string Email, string DisplayName, IReadOnlyList<Guid>? RoleIds);
public sealed record InviteUserResponse(Guid UserId);
public sealed record UpdateUserRequest(string DisplayName, string Version);
public sealed record SearchUsersRequest(
    string? Text,
    UserStatus? Status,
    Guid? RoleId,
    string? SortBy,
    bool Descending,
    int? Page,
    int? Size
);