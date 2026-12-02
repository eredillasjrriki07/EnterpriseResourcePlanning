namespace Identity.Domain.Users;

public enum UserStatus
{
    Invited = 0,
    Active = 1,
    Deactivated = 2
    // Phase 3 adds PendingVerification and PendingApproval
}
