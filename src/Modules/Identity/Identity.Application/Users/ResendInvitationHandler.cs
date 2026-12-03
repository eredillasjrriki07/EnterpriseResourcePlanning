using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;
using Identity.Domain.Exceptions;

namespace Identity.Application.Users;

public sealed class ResendInvitationHandler(
    IUserRepository users,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid userId, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw IdentityErrors.UserNotFound();

        user.ResendInvitation(actor.Id, clock.UtcNow); // only for Invited users

        await uow.SaveChangesAsync(ct); // the email handler creates a new link, which invalidates the old one
    }
}