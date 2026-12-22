using ERP.SharedKernel.Integration;

namespace MasterData.Contracts.IntegrationEvents;

public sealed record PartyAddressChanged(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid BusinessPartnerId, Guid AddressId, RecordChange Change) : IIntegrationEvent;

public sealed record PartyContactChanged(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid BusinessPartnerId, Guid ContactPointId, RecordChange Change) : IIntegrationEvent;

public sealed record PartyIdentifierChanged(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid BusinessPartnerId, Guid IdentifierId, RecordChange Change) : IIntegrationEvent;

public sealed record PartyRelationshipChanged(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid RelationshipId, Guid FromPartyId, Guid ToPartyId, RecordChange Change) : IIntegrationEvent;
