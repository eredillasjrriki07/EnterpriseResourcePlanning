using ERP.SharedKernel.Results;
using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Domain.Sessions;
using Identity.Domain.Users;

namespace Identity.Application.Auth;

public sealed class ResetPasswordHandler(
    IOneTimeTokenService links,
    IUserRepository users,
    ISessionRepository sessions,
    ICredentialService credentials,
    IPasswordPolicy passwordPolicy,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<Result> HandleAsync(ResetPasswordRequest input, CancellationToken ct)
    {
        var userId = await links.ConsumeAsync(input.Token ?? string.Empty, LinkPurpose.PasswordReset, ct);
        if (userId is null)
            return Result.Failure(AuthErrors.InvalidLink);

        var user = await users.GetByIdAsync(userId.Value, ct);
        if (user is null || user.Status != UserStatus.Active)
            return Result.Failure(AuthErrors.InvalidLink);

        var newPassword = input.NewPassword ?? string.Empty;

        var problems = passwordPolicy.Validate(newPassword, user.Email.Value);
        if (problems.Count > 0)
            throw ValidationException.ForField("newPassword", problems.ToArray());

        var now = clock.UtcNow;

        await credentials.SetPasswordAsync(user.Id, newPassword, ct);   // also clears any lockout
        user.RecordPasswordChanged(now);                                // the "password changed" notice is sent from this event
        await links.InvalidateAllAsync(user.Id, ct);                    // any older links stop working

        // A reset signs the user out everywhere
        foreach (var session in await sessions.GetActiveByUserAsync(user.Id, now, ct))
            session.Revoke(SessionRevokeReason.PasswordReset, now);

        await uow.SaveChangesAsync(ct);
        return Result.Success();
    }
}