using ERP.SharedKernel.Integration;

namespace MasterData.Contracts.IntegrationEvents;

public sealed record ItemCreated(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid ItemId) : IIntegrationEvent;

public sealed record ItemUpdated(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid ItemId, IReadOnlyList<string> ChangedProperties) : IIntegrationEvent;

public sealed record ItemDeactivated(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid ItemId) : IIntegrationEvent;

public sealed record ItemReactivated(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid ItemId) : IIntegrationEvent;
