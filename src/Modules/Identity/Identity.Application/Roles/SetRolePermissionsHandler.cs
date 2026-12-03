using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Contracts;
using Identity.Domain.Exceptions;

namespace Identity.Application.Roles;

public sealed class SetRolePermissionsHandler(
    IRoleRepository roles,
    PermissionCodeParser permissionParser,
    PrivilegeGuard privilegeGuard,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid roleId, SetRolePermissionsRequest input, CancellationToken ct)
    {
        var role = await roles.GetByIdAsync(roleId, ct)
            ?? throw IdentityErrors.RoleNotFound();

        roles.SetExpectedVersion(role, input.Version);

        var permissions = await permissionParser.ParseAsync(input.Permissions, ct);

        // Only the permissions being added need to be held by the caller.
        // Keeping or removing ones they don't hold is not an escalation.
        var added = permissions.Except(role.Permissions);
        privilegeGuard.EnsureCanGrant(added);

        role.SetPermissions(permissions, actor.Id, clock.UtcNow); // throws for Super Admin

        await uow.SaveChangesAsync(ct);
    }
}