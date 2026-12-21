using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.Items;

public sealed record ItemCreated(Guid EventId, DateTimeOffset OccurredAt, Guid ItemId, string ItemCode, ItemType ItemType)
    : DomainEvent(EventId, OccurredAt);

public sealed record ItemUpdated(Guid EventId, DateTimeOffset OccurredAt, Guid ItemId, IReadOnlyList<string> ChangedProperties)
    : DomainEvent(EventId, OccurredAt);

public sealed record ItemDeactivated(Guid EventId, DateTimeOffset OccurredAt, Guid ItemId)
    : DomainEvent(EventId, OccurredAt);

public sealed record ItemReactivated(Guid EventId, DateTimeOffset OccurredAt, Guid ItemId)
    : DomainEvent(EventId, OccurredAt);