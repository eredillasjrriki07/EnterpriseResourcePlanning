using Identity.Application.Users;
using Identity.Domain.Users;

namespace Identity.Application.Me;

public sealed record MeResponse(
    Guid Id,
    string Email,
    string DisplayName,
    UserStatus Status,
    bool MustChangePassword,   // the frontend sends the user to "change password" when true
    DateTimeOffset? LastLoginAt,
    IReadOnlyList<RoleAssignmentView> Roles,
    IReadOnlyList<string> Permissions
);