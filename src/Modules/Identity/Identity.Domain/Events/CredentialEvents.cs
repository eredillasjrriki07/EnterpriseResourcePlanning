using ERP.SharedKernel.Primitives;

namespace Identity.Domain.Events;

public sealed record PasswordChanged(Guid EventId, DateTimeOffset OccurredAt, Guid UserId) : DomainEvent(EventId, OccurredAt);

public sealed record PasswordResetRequested(Guid EventId, DateTimeOffset OccurredAt, Guid UserId) : DomainEvent(EventId, OccurredAt);
