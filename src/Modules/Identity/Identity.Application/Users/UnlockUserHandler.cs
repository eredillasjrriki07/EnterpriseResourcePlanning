using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;
using Identity.Domain.Exceptions;

namespace Identity.Application.Users;

public sealed class UnlockUserHandler(
    IUserRepository users,
    ICredentialService credentials,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid userId, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw IdentityErrors.UserNotFound();

        user.Unlock(actor.Id, clock.UtcNow);          // raises the event (Active users only)
        await credentials.UnlockAsync(user.Id, ct);   // clears the lockout counters

        await uow.SaveChangesAsync(ct);
    }
}