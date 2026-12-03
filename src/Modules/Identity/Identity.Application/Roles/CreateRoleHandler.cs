using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Contracts;
using Identity.Domain.Exceptions;
using Identity.Domain.Roles;

namespace Identity.Application.Roles;

public sealed class CreateRoleHandler(
    IRoleRepository roles,
    PermissionCodeParser permissionParser,
    PrivilegeGuard privilegeGuard,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<CreateRoleResponse> HandleAsync(CreateRoleRequest input, CancellationToken ct)
    {
        var name = input.Name?.Trim() ?? string.Empty;

        if (name.Length > 0 && await roles.NameExistsAsync(name, null, ct))
            throw IdentityErrors.RoleNameTaken();

        var permissions = await permissionParser.ParseAsync(input.Permissions, ct);

        privilegeGuard.EnsureCanGrant(permissions); // you can only put on a role what you hold

        var role = Role.Create(name, input.Description, permissions, actor.Id, clock.UtcNow);

        roles.Add(role);
        await uow.SaveChangesAsync(ct);

        return new CreateRoleResponse(role.Id);
    }
}