using ERP.Messaging;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Contracts;
using Identity.Domain.Events;
using Identity.Domain.Exceptions;
using Identity.Domain.Sessions;

namespace Identity.Application.Auth;

public sealed class ChangePasswordHandler(
    IUserRepository users,
    ISessionRepository sessions,
    ICredentialService credentials,
    IOneTimeTokenService links,
    IPasswordPolicy passwordPolicy,
    IDomainEventDispatcher dispatcher,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(ChangePasswordRequest input, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(actor.Id, ct)
            ?? throw IdentityErrors.UserNotFound();

        var now = clock.UtcNow;

        var check = await credentials.CheckPasswordAsync(user.Id, input.CurrentPassword ?? string.Empty, ct);

        if (check == PasswordCheck.NowLockedOut)
            await dispatcher.DispatchAsync([new AccountLocked(GuidV7.New(), now, user.Id)], ct);

        if (check != PasswordCheck.Success)
        {
            // Save first, so the failed-attempt counter isn't lost when we throw
            await uow.SaveChangesAsync(ct);
            throw ValidationException.ForField("currentPassword", "The current password is incorrect.");
        }

        var newPassword = input.NewPassword ?? string.Empty;

        var problems = passwordPolicy.Validate(newPassword, user.Email.Value);
        if (problems.Count > 0)
            throw ValidationException.ForField("newPassword", problems.ToArray());

        await credentials.SetPasswordAsync(user.Id, newPassword, ct);
        user.RecordPasswordChanged(now); // clears MustChangePassword
        await links.InvalidateAllAsync(user.Id, ct);

        // Sign out everywhere except the session making this request
        foreach (var session in await sessions.GetActiveByUserAsync(user.Id, now, ct))
        {
            if (session.Id != actor.SessionId)
                session.Revoke(SessionRevokeReason.PasswordChanged, now);
        }

        await uow.SaveChangesAsync(ct);
    }
}