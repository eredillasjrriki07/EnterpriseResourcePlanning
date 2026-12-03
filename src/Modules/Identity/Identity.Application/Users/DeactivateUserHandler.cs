using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;
using Identity.Domain.Exceptions;

namespace Identity.Application.Users;

public sealed class DeactivateUserHandler(
    IUserRepository users,
    SuperAdminGuard superAdminGuard,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid userId, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw IdentityErrors.UserNotFound();

        await superAdminGuard.EnsureCanDeactivateAsync(user, ct);   // the database-based rule

        user.Deactivate(actor.Id, clock.UtcNow);                    // the domain rules

        await uow.SaveChangesAsync(ct);
    }
}