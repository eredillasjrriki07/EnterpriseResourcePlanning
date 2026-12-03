using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;
using Identity.Domain.Exceptions;

namespace Identity.Application.Roles;

public sealed class DeleteRoleHandler(
    IRoleRepository roles,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid roleId, CancellationToken ct)
    {
        var role = await roles.GetByIdAsync(roleId, ct)
            ?? throw IdentityErrors.RoleNotFound();

        if (await roles.IsInUseAsync(role.Id, ct))
            throw IdentityErrors.RoleInUse();

        role.MarkDeleted(actor.Id, clock.UtcNow);   // throws for system roles
        roles.Remove(role);

        await uow.SaveChangesAsync(ct);
    }
}