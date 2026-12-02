using ERP.SharedKernel.Results;
using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Domain.Users;

namespace Identity.Application.Auth;

public sealed class AcceptInvitationHandler(
    IOneTimeTokenService links,
    IUserRepository users,
    ICredentialService credentials,
    IPasswordPolicy passwordPolicy,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<Result> HandleAsync(AcceptInvitationRequest input, CancellationToken ct)
    {
        var userId = await links.ConsumeAsync(input.Token ?? string.Empty, LinkPurpose.Invitation, ct);
        if (userId is null)
            return Result.Failure(AuthErrors.InvalidLink);

        var user = await users.GetByIdAsync(userId.Value, ct);
        if (user is null || user.Status != UserStatus.Invited)
            return Result.Failure(AuthErrors.InvalidLink);

        var password = input.Password ?? string.Empty;

        var problems = passwordPolicy.Validate(password, user.Email.Value);
        if (problems.Count > 0)
            throw ValidationException.ForField("password", problems.ToArray());
        // Nothing has been saved yet, so the link still works after a weak-password response.

        await credentials.SetPasswordAsync(user.Id, password, ct);
        user.AcceptInvitation(clock.UtcNow);

        await uow.SaveChangesAsync(ct);   // password, status, and "link used" are saved together
        return Result.Success();
    }
}