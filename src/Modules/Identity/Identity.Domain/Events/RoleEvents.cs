using ERP.SharedKernel.Primitives;

namespace Identity.Domain.Events;

public sealed record RoleCreated(Guid EventId, DateTimeOffset OccurredAt, Guid RoleId, Guid ActorId) : DomainEvent(EventId, OccurredAt);

public sealed record RoleUpdated(Guid EventId, DateTimeOffset OccurredAt, Guid RoleId, Guid ActorId, string OldName, string NewName, string OldDescription, string NewDescription) : DomainEvent(EventId, OccurredAt);

public sealed record RoleDeleted(Guid EventId, DateTimeOffset OccurredAt, Guid RoleId, Guid ActorId) : DomainEvent(EventId, OccurredAt);

// ActorId is null when the system changes it (catalog sync at startup).
public sealed record RolePermissionsChanged(Guid EventId, DateTimeOffset OccurredAt, Guid RoleId, Guid? ActorId, IReadOnlyCollection<string> Added, IReadOnlyCollection<string> Removed) : DomainEvent(EventId, OccurredAt);