using ERP.SharedKernel.Results;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Domain.Users;

namespace Identity.Application.Auth;

// purpose: "invitation" or "password-reset"
public sealed record CheckLinkRequest(string? Purpose, string? Token);

// Answers "does this link still work?" with the same rules as AcceptInvitationHandler and
// ResetPasswordHandler, but uses nothing up.
public sealed class CheckLinkHandler(IOneTimeTokenService links, IUserRepository users)
{
    public async Task<Result> HandleAsync(CheckLinkRequest input, CancellationToken ct)
    {
        if (!TryParsePurpose(input.Purpose, out var purpose))
            throw ValidationException.ForField("purpose", "The purpose must be 'invitation' or 'password-reset'.");

        var userId = await links.PeekAsync(input.Token ?? string.Empty, purpose, ct);

        if (userId is null)
            return Result.Failure(AuthErrors.InvalidLink);

        // An invitation only works for a user who is still Invited, a reset only for an Active one
        var user = await users.GetByIdAsync(userId.Value, ct);
        var expected = purpose == LinkPurpose.Invitation ? UserStatus.Invited : UserStatus.Active;

        return user is not null && user.Status == expected
            ? Result.Success()
            : Result.Failure(AuthErrors.InvalidLink);
    }

    private static bool TryParsePurpose(string? value, out LinkPurpose purpose)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "invitation":
                purpose = LinkPurpose.Invitation;
                return true;
            case "password-reset":
                purpose = LinkPurpose.PasswordReset;
                return true;
            default:
                purpose = default;
                return false;
        }
    }
}