using ERP.Messaging;
using ERP.Messaging.Outbox;
using ERP.SharedKernel.Ids;
using Identity.Application.Emails;
using Identity.Domain.Events;

namespace Identity.Application.EventHandlers;

public sealed class EmailQueueingHandler(IOutbox outbox) :
    IDomainEventHandler<UserInvited>,
    IDomainEventHandler<InvitationResent>,
    IDomainEventHandler<PasswordResetRequested>,
    IDomainEventHandler<PasswordChanged>,
    IDomainEventHandler<AccountLocked>
{
    public Task HandleAsync(UserInvited e, CancellationToken ct) =>
        Queue(EmailKind.Invitation, e.OccurredAt, e.UserId);

    public Task HandleAsync(InvitationResent e, CancellationToken ct) =>
        Queue(EmailKind.Invitation, e.OccurredAt, e.UserId);

    public Task HandleAsync(PasswordResetRequested e, CancellationToken ct) =>
        Queue(EmailKind.PasswordReset, e.OccurredAt, e.UserId);

    public Task HandleAsync(PasswordChanged e, CancellationToken ct) =>
        Queue(EmailKind.PasswordChanged, e.OccurredAt, e.UserId);

    public Task HandleAsync(AccountLocked e, CancellationToken ct) =>
        Queue(EmailKind.AccountLocked, e.OccurredAt, e.UserId);

    private Task Queue(EmailKind kind, DateTimeOffset occurredAt, Guid userId)
    {
        outbox.Add(new SendEmailRequested(GuidV7.New(), occurredAt, kind, userId));
        return Task.CompletedTask;
    }
}