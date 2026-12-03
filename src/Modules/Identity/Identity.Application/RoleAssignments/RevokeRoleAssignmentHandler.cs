using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Users;
using Identity.Contracts;
using Identity.Domain.Exceptions;

namespace Identity.Application.RoleAssignments;

public sealed class RevokeRoleAssignmentHandler(
    IUserRepository users,
    SuperAdminGuard superAdminGuard,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid userId, Guid assignmentId, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw IdentityErrors.UserNotFound();

        var assignment = user.RoleAssignments.FirstOrDefault(a => a.Id == assignmentId)
            ?? throw IdentityErrors.AssignmentNotFound();

        await superAdminGuard.EnsureCanRemoveRoleAsync(user, assignment.RoleId, ct);

        user.RevokeAssignment(assignmentId, actor.Id, clock.UtcNow);

        await uow.SaveChangesAsync(ct);
    }
}