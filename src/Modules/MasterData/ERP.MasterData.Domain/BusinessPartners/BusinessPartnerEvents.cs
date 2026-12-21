using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.BusinessPartners;

public sealed record BusinessPartnerCreated(Guid EventId, DateTimeOffset OccurredAt, Guid BusinessPartnerId, string PartnerCode, PartyType PartyType)
    : DomainEvent(EventId, OccurredAt);

public sealed record BusinessPartnerUpdated(Guid EventId, DateTimeOffset OccurredAt, Guid BusinessPartnerId, IReadOnlyList<string> ChangedProperties)
    : DomainEvent(EventId, OccurredAt);

public sealed record BusinessPartnerDeactivated(Guid EventId, DateTimeOffset OccurredAt, Guid BusinessPartnerId)
    : DomainEvent(EventId, OccurredAt);

public sealed record BusinessPartnerReactivated(Guid EventId, DateTimeOffset OccurredAt, Guid BusinessPartnerId)
    : DomainEvent(EventId, OccurredAt);

public sealed record BusinessPartnerRoleAdded(Guid EventId, DateTimeOffset OccurredAt, Guid BusinessPartnerId, RoleType RoleType)
    : DomainEvent(EventId, OccurredAt);

public sealed record BusinessPartnerRoleRemoved(Guid EventId, DateTimeOffset OccurredAt, Guid BusinessPartnerId, RoleType RoleType)
    : DomainEvent(EventId, OccurredAt);

public sealed record PartyAddressChanged(Guid EventId, DateTimeOffset OccurredAt, Guid BusinessPartnerId, Guid AddressId, ChangeKind Change)
    : DomainEvent(EventId, OccurredAt);

public sealed record PartyContactChanged(Guid EventId, DateTimeOffset OccurredAt, Guid BusinessPartnerId, Guid ContactPointId, ChangeKind Change)
    : DomainEvent(EventId, OccurredAt);

public sealed record PartyIdentifierChanged(Guid EventId, DateTimeOffset OccurredAt, Guid BusinessPartnerId, Guid IdentifierId, ChangeKind Change)
    : DomainEvent(EventId, OccurredAt);

public sealed record PartyRelationshipChanged(Guid EventId, DateTimeOffset OccurredAt, Guid RelationshipId, Guid FromPartyId, Guid ToPartyId, RelationshipType RelationshipType, ChangeKind Change)
    : DomainEvent(EventId, OccurredAt);