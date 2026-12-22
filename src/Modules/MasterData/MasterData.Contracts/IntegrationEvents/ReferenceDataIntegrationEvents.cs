using ERP.SharedKernel.Integration;

namespace MasterData.Contracts.IntegrationEvents;

public sealed record ItemCategoryChanged(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid CategoryId, RecordChange Change, IReadOnlyList<string> ChangedProperties) : IIntegrationEvent;

public sealed record UnitOfMeasureChanged(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid UomClassId, Guid UnitId, RecordChange Change) : IIntegrationEvent;

public sealed record UomConversionChanged(Guid EventId, DateTimeOffset OccurredAt, Guid? ActorId, Guid ConversionId, Guid FromUomId, Guid ToUomId, RecordChange Change) : IIntegrationEvent;
