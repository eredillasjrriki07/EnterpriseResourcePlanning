using ERP.SharedKernel.Primitives;

namespace Identity.Domain.Events;

public sealed record UserInvited(Guid EventId, DateTimeOffset OccurredAt, Guid UserId, Guid ActorId) : DomainEvent(EventId, OccurredAt);

public sealed record InvitationResent(Guid EventId, DateTimeOffset OccurredAt, Guid UserId, Guid ActorId) : DomainEvent(EventId, OccurredAt);

public sealed record UserActivated(Guid EventId, DateTimeOffset OccurredAt, Guid UserId) : DomainEvent(EventId, OccurredAt);

// Old and new names are kept so the audit entry can show a before/after diff.
public sealed record UserProfileUpdated(Guid EventId, DateTimeOffset OccurredAt, Guid UserId, Guid ActorId, string OldDisplayName, string NewDisplayName) : DomainEvent(EventId, OccurredAt);

public sealed record UserDeactivated(Guid EventId, DateTimeOffset OccurredAt, Guid UserId, Guid ActorId) : DomainEvent(EventId, OccurredAt);

public sealed record UserReactivated(Guid EventId, DateTimeOffset OccurredAt, Guid UserId, Guid ActorId) : DomainEvent(EventId, OccurredAt);

public sealed record UserUnlocked(Guid EventId, DateTimeOffset OccurredAt, Guid UserId, Guid ActorId) : DomainEvent(EventId, OccurredAt);

public sealed record RoleAssigned(Guid EventId, DateTimeOffset OccurredAt, Guid UserId, Guid AssignmentId, Guid RoleId, string ScopeType, Guid? ScopeId, Guid ActorId) : DomainEvent(EventId, OccurredAt);

public sealed record RoleRevoked(Guid EventId, DateTimeOffset OccurredAt, Guid UserId, Guid AssignmentId, Guid RoleId, string ScopeType, Guid? ScopeId, Guid ActorId) : DomainEvent(EventId, OccurredAt);
