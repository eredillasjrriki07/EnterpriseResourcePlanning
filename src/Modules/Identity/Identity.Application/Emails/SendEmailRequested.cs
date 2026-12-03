using ERP.SharedKernel.Integration;

namespace Identity.Application.Emails;

public enum EmailKind { Invitation, PasswordReset, PasswordChanged, AccountLocked }

// Carries ids only. The link token is created at send time, so nothing sensitive sits in the outbox.
public sealed record SendEmailRequested(
    Guid EventId,
    DateTimeOffset OccurredAt,
    EmailKind Kind,
    Guid UserId
) : IIntegrationEvent;