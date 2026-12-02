namespace Identity.Application.Auth;

public sealed record LoginRequest(string Email, string Password);
public sealed record AcceptInvitationRequest(string Token, string Password);
public sealed record ForgotPasswordRequest(string Email);
public sealed record ResetPasswordRequest(string Token, string NewPassword);
public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);

// Returned by login and refresh. The controller puts RefreshToken in the HttpOnly cookie
// (browsers) or in the response body (non-browser clients).
public sealed record AuthTokens(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt,
    bool MustChangePassword
);