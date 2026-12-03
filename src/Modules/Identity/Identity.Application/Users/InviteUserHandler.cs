using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Contracts;
using Identity.Domain.Exceptions;
using Identity.Domain.Scopes;
using Identity.Domain.Users;

namespace Identity.Application.Users;

public sealed class InviteUserHandler(
    IUserRepository users,
    IRoleRepository roles,
    ICredentialService credentials,
    PrivilegeGuard privilegeGuard,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<InviteUserResponse> HandleAsync(InviteUserRequest input, CancellationToken ct)
    {
        var email = Email.Create(input.Email);

        if (await users.EmailExistsAsync(email, ct))
            throw IdentityErrors.EmailTaken();

        var roleIds = (input.RoleIds ?? []).Distinct().ToList();
        var foundRoles = await roles.GetByIdsAsync(roleIds, ct);

        if (foundRoles.Count != roleIds.Count)
            throw ValidationException.ForField("roleIds", "One or more roles don't exist.");

        foreach (var role in foundRoles)
            privilegeGuard.EnsureCanAssign(role); // no privilege escalation

        var now = clock.UtcNow;

        var user = User.Invite(email, input.DisplayName, actor.Id, now);

        foreach (var role in foundRoles)
            user.AssignRole(role.Id, Scope.Global, actor.Id, now);

        users.Add(user);
        await credentials.CreateAsync(user.Id, ct); // the credential row, same id

        await uow.SaveChangesAsync(ct);   // the invitation email is sent after the commit

        return new InviteUserResponse(user.Id);
    }
}
