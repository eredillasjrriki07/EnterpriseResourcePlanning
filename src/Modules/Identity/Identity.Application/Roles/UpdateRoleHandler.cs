using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;
using Identity.Domain.Exceptions;

namespace Identity.Application.Roles;

public sealed class UpdateRoleHandler(
    IRoleRepository roles,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid roleId, UpdateRoleRequest input, CancellationToken ct)
    {
        var role = await roles.GetByIdAsync(roleId, ct)
            ?? throw IdentityErrors.RoleNotFound();

        roles.SetExpectedVersion(role, input.Version);

        var name = input.Name?.Trim() ?? string.Empty;

        if (name.Length > 0 && await roles.NameExistsAsync(name, role.Id, ct))
            throw IdentityErrors.RoleNameTaken();

        role.UpdateDetails(name, input.Description, actor.Id, clock.UtcNow);   // system roles can't be renamed

        await uow.SaveChangesAsync(ct);
    }
}