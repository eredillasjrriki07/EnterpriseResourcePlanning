using ERP.SharedKernel.Primitives;

namespace Identity.Domain.Events;

public sealed record LoginSucceeded(Guid EventId, DateTimeOffset OccurredAt, Guid UserId, Guid SessionId) : DomainEvent(EventId, OccurredAt);

// UserId is null when the email doesn't exist. The email is NOT stored in the event.
// LoginFailed and AccountLocked are raised by the Application layer (see notes below).
public sealed record LoginFailed(Guid EventId, DateTimeOffset OccurredAt, Guid? UserId) : DomainEvent(EventId, OccurredAt);

public sealed record AccountLocked(Guid EventId, DateTimeOffset OccurredAt, Guid UserId) : DomainEvent(EventId, OccurredAt);

public sealed record SessionRevoked(Guid EventId, DateTimeOffset OccurredAt, Guid SessionId, Guid UserId, string Reason) : DomainEvent(EventId, OccurredAt);

public sealed record RefreshTokenReuseDetected(Guid EventId, DateTimeOffset OccurredAt, Guid SessionId, Guid UserId) : DomainEvent(EventId, OccurredAt);