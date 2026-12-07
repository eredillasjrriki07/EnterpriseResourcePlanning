using Microsoft.AspNetCore.Authorization;

namespace Identity.Api.Authorization;

// [HasPermission("identity.users.deactivate")] becomes the policy "perm:identity.users.deactivate".
// The policy provider turns that policy name into a permission check.
public sealed class HasPermissionAttribute(string permission) : AuthorizeAttribute(PolicyPrefix + permission)
{
    public const string PolicyPrefix = "perm:";
}