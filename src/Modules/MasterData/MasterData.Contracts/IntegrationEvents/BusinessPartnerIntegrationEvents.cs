using ERP.SharedKernel.Integration;
using MasterData.Contracts.Directories;

namespace MasterData.Contracts.IntegrationEvents;

// Every event carries ids only. Handlers read the current data through the directories, and must
// be idempotent: skip an EventId already handled, or an OccurredAt older than the last one applied.

public enum RecordChange { Created, Updated, Deleted }

public sealed record BusinessPartnerCreated(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid BusinessPartnerId) : IIntegrationEvent;

public sealed record BusinessPartnerUpdated(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid BusinessPartnerId, IReadOnlyList<string> ChangedProperties) : IIntegrationEvent;

public sealed record BusinessPartnerDeactivated(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid BusinessPartnerId) : IIntegrationEvent;

public sealed record BusinessPartnerReactivated(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid BusinessPartnerId) : IIntegrationEvent;

public sealed record BusinessPartnerRoleAdded(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid BusinessPartnerId, PartnerRoleKind Role) : IIntegrationEvent;

public sealed record BusinessPartnerRoleRemoved(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid BusinessPartnerId, PartnerRoleKind Role) : IIntegrationEvent;
