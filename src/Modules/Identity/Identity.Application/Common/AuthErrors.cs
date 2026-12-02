using ERP.SharedKernel.Results;

namespace Identity.Application.Common;

public static class AuthErrors
{
    // One generic failure for unknown email, wrong password, deactivated, invited, or locked.
    public static readonly Error InvalidCredentials = new("auth.invalid_credentials", "Invalid email or password.");

    public static readonly Error InvalidRefreshToken = new("auth.invalid_refresh_token", "The refresh token is invalid or expired.");

    public static readonly Error InvalidLink = new("auth.invalid_link", "This link is invalid or has expired.");
}