using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;
using Identity.Domain.Exceptions;

namespace Identity.Application.Users;

public sealed class UpdateUserHandler(
    IUserRepository users,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow)
{
    public async Task HandleAsync(Guid userId, UpdateUserRequest input, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw IdentityErrors.UserNotFound();

        users.SetExpectedVersion(user, input.Version); // 409 if someone else changed it meanwhile

        user.UpdateProfile(input.DisplayName, actor.Id, clock.UtcNow);

        await uow.SaveChangesAsync(ct);
    }
}