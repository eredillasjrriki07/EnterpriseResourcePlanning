using ERP.Messaging;
using Identity.Application.Abstractions;
using Identity.Application.Audit;
using Identity.Application.Common;
using Identity.Domain.Events;
using System.Text.Json;

namespace Identity.Application.EventHandlers;

public sealed class AuditEventHandler(IAuditWriter audit) :
    IDomainEventHandler<UserInvited>,
    IDomainEventHandler<InvitationResent>,
    IDomainEventHandler<UserActivated>,
    IDomainEventHandler<UserProfileUpdated>,
    IDomainEventHandler<UserDeactivated>,
    IDomainEventHandler<UserReactivated>,
    IDomainEventHandler<UserUnlocked>,
    IDomainEventHandler<RoleAssigned>,
    IDomainEventHandler<RoleRevoked>,
    IDomainEventHandler<RoleCreated>,
    IDomainEventHandler<RoleUpdated>,
    IDomainEventHandler<RoleDeleted>,
    IDomainEventHandler<RolePermissionsChanged>,
    IDomainEventHandler<PasswordChanged>,
    IDomainEventHandler<PasswordResetRequested>,
    IDomainEventHandler<LoginSucceeded>,
    IDomainEventHandler<LoginFailed>,
    IDomainEventHandler<AccountLocked>,
    IDomainEventHandler<SessionRevoked>,
    IDomainEventHandler<RefreshTokenReuseDetected>
{
    // ---------- Users ----------

    public Task HandleAsync(UserInvited e, CancellationToken ct) =>
        Write("UserInvited", e.OccurredAt, e.ActorId, e.UserId);

    public Task HandleAsync(InvitationResent e, CancellationToken ct) =>
        Write("InvitationResent", e.OccurredAt, e.ActorId, e.UserId);

    public Task HandleAsync(UserActivated e, CancellationToken ct) =>
        Write("UserActivated", e.OccurredAt, e.UserId, e.UserId);

    public Task HandleAsync(UserProfileUpdated e, CancellationToken ct) =>
        Write("UserProfileUpdated", e.OccurredAt, e.ActorId, e.UserId,
            details: new { displayName = new { before = e.OldDisplayName, after = e.NewDisplayName } });

    public Task HandleAsync(UserDeactivated e, CancellationToken ct) =>
        Write("UserDeactivated", e.OccurredAt, e.ActorId, e.UserId);

    public Task HandleAsync(UserReactivated e, CancellationToken ct) =>
        Write("UserReactivated", e.OccurredAt, e.ActorId, e.UserId);

    public Task HandleAsync(UserUnlocked e, CancellationToken ct) =>
        Write("UserUnlocked", e.OccurredAt, e.ActorId, e.UserId);

    // ---------- Role assignments ----------

    public Task HandleAsync(RoleAssigned e, CancellationToken ct) =>
        Write("RoleAssigned", e.OccurredAt, e.ActorId, e.UserId,
            details: new { e.AssignmentId, e.RoleId, e.ScopeType, e.ScopeId });

    public Task HandleAsync(RoleRevoked e, CancellationToken ct) =>
        Write("RoleRevoked", e.OccurredAt, e.ActorId, e.UserId,
            details: new { e.AssignmentId, e.RoleId, e.ScopeType, e.ScopeId });

    // ---------- Roles ----------

    public Task HandleAsync(RoleCreated e, CancellationToken ct) =>
        Write("RoleCreated", e.OccurredAt, e.ActorId, e.RoleId);

    public Task HandleAsync(RoleUpdated e, CancellationToken ct) =>
        Write("RoleUpdated", e.OccurredAt, e.ActorId, e.RoleId,
            details: new
            {
                name = new { before = e.OldName, after = e.NewName },
                description = new { before = e.OldDescription, after = e.NewDescription }
            });

    public Task HandleAsync(RoleDeleted e, CancellationToken ct) =>
        Write("RoleDeleted", e.OccurredAt, e.ActorId, e.RoleId);

    public Task HandleAsync(RolePermissionsChanged e, CancellationToken ct) =>
        Write("RolePermissionsChanged", e.OccurredAt, e.ActorId ?? SystemActor.Id, e.RoleId,
            details: new { e.Added, e.Removed });

    // ---------- Credentials ----------

    public Task HandleAsync(PasswordChanged e, CancellationToken ct) =>
        Write("PasswordChanged", e.OccurredAt, e.UserId, e.UserId);

    public Task HandleAsync(PasswordResetRequested e, CancellationToken ct) =>
        Write("PasswordResetRequested", e.OccurredAt, e.UserId, e.UserId);

    // ---------- Sign-in and sessions ----------

    public Task HandleAsync(LoginSucceeded e, CancellationToken ct) =>
        Write("LoginSucceeded", e.OccurredAt, e.UserId, e.UserId,
            details: new { e.SessionId });

    public Task HandleAsync(LoginFailed e, CancellationToken ct) =>
        Write("LoginFailed", e.OccurredAt, e.UserId, e.UserId, AuditOutcome.Failure);

    public Task HandleAsync(AccountLocked e, CancellationToken ct) =>
        Write("AccountLocked", e.OccurredAt, SystemActor.Id, e.UserId);

    public Task HandleAsync(SessionRevoked e, CancellationToken ct) =>
        Write("SessionRevoked", e.OccurredAt, null, e.UserId,
            details: new { e.SessionId, e.Reason });

    public Task HandleAsync(RefreshTokenReuseDetected e, CancellationToken ct) =>
        Write("RefreshTokenReuseDetected", e.OccurredAt, null, e.UserId, AuditOutcome.Failure, new { e.SessionId });

    // ---------- Helper ----------

    private Task Write(
        string action,
        DateTimeOffset occurredAt,
        Guid? actorId,
        Guid? subjectId,
        string outcome = AuditOutcome.Success,
        object? details = null)
    {
        audit.Add(new AuditEntry
        {
            OccurredAt = occurredAt,
            ActorId = actorId,
            Action = action,
            SubjectId = subjectId,
            Outcome = outcome,
            DetailsJson = details is null ? null : JsonSerializer.Serialize(details)
        });

        return Task.CompletedTask;
    }
}