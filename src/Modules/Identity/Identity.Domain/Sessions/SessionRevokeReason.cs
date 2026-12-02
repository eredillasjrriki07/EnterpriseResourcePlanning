namespace Identity.Domain.Sessions;

public enum SessionRevokeReason
{
    Logout,
    LogoutAll,
    PasswordChanged,
    PasswordReset,
    UserDeactivated,
    AdminRevoked,
    RefreshTokenReuseDetected
}
