using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Contracts;
using Identity.Domain.Exceptions;
using Identity.Domain.Scopes;

namespace Identity.Application.RoleAssignments;

public sealed class AssignRoleHandler(
    IUserRepository users,
    IRoleRepository roles,
    PrivilegeGuard privilegeGuard,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    // Returns the new assignment id
    public async Task<Guid> HandleAsync(Guid userId, AssignRoleRequest input, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw IdentityErrors.UserNotFound();

        var role = await roles.GetByIdAsync(input.RoleId, ct)
            ?? throw IdentityErrors.RoleNotFound();

        privilegeGuard.EnsureCanAssign(role);   // a User Admin can't hand out Super Admin

        var assignment = user.AssignRole(role.Id, Scope.Global, actor.Id, clock.UtcNow);

        await uow.SaveChangesAsync(ct);
        return assignment.Id;
    }
}