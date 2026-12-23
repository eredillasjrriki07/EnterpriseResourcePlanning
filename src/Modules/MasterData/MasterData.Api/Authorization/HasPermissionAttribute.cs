using Microsoft.AspNetCore.Authorization;

namespace MasterData.Api.Authorization;

// The same policy name as Identity's attribute. Identity's policy provider turns "perm:<code>" into a
// permission check for every module, so this project doesn't have to reference Identity.Api.
public sealed class HasPermissionAttribute(string permission) : AuthorizeAttribute(PolicyPrefix + permission)
{
    public const string PolicyPrefix = "perm:";
}
