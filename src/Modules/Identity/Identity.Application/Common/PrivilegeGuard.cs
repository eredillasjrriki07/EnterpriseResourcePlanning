using Identity.Contracts;
using Identity.Domain.Exceptions;
using Identity.Domain.Roles;

namespace Identity.Application.Common;

public sealed class PrivilegeGuard(ICurrentActor actor)
{
    public void EnsureCanGrant(IEnumerable<PermissionCode> permissions)
    {
        foreach (var permission in permissions)
        {
            if (!actor.Has(permission.Value))
                throw IdentityErrors.PrivilegeEscalation();
        }
    }

    // Assigning a role grants everything the role holds
    public void EnsureCanAssign(Role role) => EnsureCanGrant(role.Permissions);
}
