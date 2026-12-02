using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;
using Identity.Domain.Events;
using Identity.Domain.Exceptions;
using Identity.Domain.Scopes;

namespace Identity.Domain.Users;

public sealed class User : AggregateRoot<Guid>
{
    private readonly List<RoleAssignment> _roleAssignments = [];

    public Email Email { get; private set; } = default!;      // immutable in the MVP
    public string DisplayName { get; private set; } = default!;
    public UserStatus Status { get; private set; }
    public bool MustChangePassword { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? LastLoginAt { get; private set; }

    public IReadOnlyCollection<RoleAssignment> RoleAssignments => _roleAssignments.AsReadOnly();

    private User() { }   // EF Core

    // ---------- Creation ----------
    // An admin invites someone. Status = Invited.
    public static User Invite(Email email, string displayName, Guid actorId, DateTimeOffset now)
    {
        var user = new User
        {
            Id = GuidV7.New(),
            Email = email,
            DisplayName = NormalizeDisplayName(displayName),
            Status = UserStatus.Invited,
            CreatedAt = now
        };

        user.Raise(new UserInvited(GuidV7.New(), now, user.Id, actorId));
        return user;
    }

    // First startup: seed the Super Admin from configuration. Active straight away.
    public static User CreateBootstrapAdmin(Email email, string displayName, DateTimeOffset now)
    {
        var user = new User
        {
            Id = GuidV7.New(),
            Email = email,
            DisplayName = NormalizeDisplayName(displayName),
            Status = UserStatus.Active,
            MustChangePassword = true,
            CreatedAt = now
        };

        user.Raise(new UserActivated(GuidV7.New(), now, user.Id));
        return user;
    }

    // ---------- Invitation ----------

    public void ResendInvitation(Guid actorId, DateTimeOffset now)
    {
        EnsureStatus(UserStatus.Invited, "resend an invitation to");
        Raise(new InvitationResent(GuidV7.New(), now, Id, actorId));
    }

    // The password itself is set by ICredentialService; this only changes the state.
    public void AcceptInvitation(DateTimeOffset now)
    {
        EnsureStatus(UserStatus.Invited, "activate");
        Status = UserStatus.Active;
        MustChangePassword = false;
        Raise(new UserActivated(GuidV7.New(), now, Id));
    }

    // ---------- Profile ----------

    public void UpdateProfile(string displayName, Guid actorId, DateTimeOffset now)
    {
        var newName = NormalizeDisplayName(displayName);
        if (newName == DisplayName) return;

        var oldName = DisplayName;
        DisplayName = newName;
        Raise(new UserProfileUpdated(GuidV7.New(), now, Id, actorId, oldName, newName));
    }

    // ---------- Status ----------

    public void Deactivate(Guid actorId, DateTimeOffset now)
    {
        if (Id == actorId)
            throw IdentityErrors.SelfDeactivation();

        if (Status == UserStatus.Deactivated) return;   // already done

        EnsureStatus(UserStatus.Active, "deactivate");
        Status = UserStatus.Deactivated;
        Raise(new UserDeactivated(GuidV7.New(), now, Id, actorId));
    }

    public void Reactivate(Guid actorId, DateTimeOffset now)
    {
        if (Status == UserStatus.Active) return;

        EnsureStatus(UserStatus.Deactivated, "reactivate");
        Status = UserStatus.Active;
        Raise(new UserReactivated(GuidV7.New(), now, Id, actorId));
    }

    // Lockout counters live in the credential record (Infrastructure), so this only
    // records the event. The Application layer also asks ICredentialService to reset the counters.
    public void Unlock(Guid actorId, DateTimeOffset now)
    {
        EnsureStatus(UserStatus.Active, "unlock");
        Raise(new UserUnlocked(GuidV7.New(), now, Id, actorId));
    }

    // ---------- Sign-in and password ----------

    public bool CanSignIn => Status == UserStatus.Active;

    public void RecordLogin(Guid sessionId, DateTimeOffset now)
    {
        if (!CanSignIn)
            throw IdentityErrors.InvalidUserState("sign in", Status);

        LastLoginAt = now;
        Raise(new LoginSucceeded(GuidV7.New(), now, Id, sessionId));
    }

    public void RequirePasswordChange() => MustChangePassword = true;

    public void RecordPasswordChanged(DateTimeOffset now)
    {
        MustChangePassword = false;
        Raise(new PasswordChanged(GuidV7.New(), now, Id));
    }

    // The handler creates the link token at send time, so the event carries only ids.
    public void RequestPasswordReset(DateTimeOffset now)
    {
        if (Status != UserStatus.Active) return;   // the API answers the same either way
        Raise(new PasswordResetRequested(GuidV7.New(), now, Id));
    }

    // ---------- Role assignments ----------

    public RoleAssignment AssignRole(Guid roleId, Scope scope, Guid actorId, DateTimeOffset now)
    {
        if (_roleAssignments.Any(a => a.RoleId == roleId && a.Scope == scope))
            throw IdentityErrors.DuplicateAssignment();

        var assignment = new RoleAssignment(GuidV7.New(), roleId, scope);
        _roleAssignments.Add(assignment);

        Raise(new RoleAssigned(GuidV7.New(), now, Id, assignment.Id, roleId,
            scope.Type, scope.Id, actorId));
        return assignment;
    }

    public void RevokeAssignment(Guid assignmentId, Guid actorId, DateTimeOffset now)
    {
        var assignment = _roleAssignments.FirstOrDefault(a => a.Id == assignmentId)
            ?? throw IdentityErrors.AssignmentNotFound();

        _roleAssignments.Remove(assignment);

        Raise(new RoleRevoked(GuidV7.New(), now, Id, assignment.Id, assignment.RoleId,
            assignment.Scope.Type, assignment.Scope.Id, actorId));
    }

    public bool HasRole(Guid roleId) => _roleAssignments.Any(a => a.RoleId == roleId);

    // ---------- Helpers ----------

    private void EnsureStatus(UserStatus expected, string action)
    {
        if (Status != expected)
            throw IdentityErrors.InvalidUserState(action, Status);
    }

    private static string NormalizeDisplayName(string? value)
    {
        var name = value?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 100)
            throw IdentityErrors.InvalidDisplayName();
        return name;
    }
}
