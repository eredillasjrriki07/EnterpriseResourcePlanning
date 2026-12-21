using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.UoM;

public sealed record UnitOfMeasureChanged(Guid EventId, DateTimeOffset OccurredAt, Guid UomClassId, Guid UnitId, string UnitCode, ChangeKind Change)
    : DomainEvent(EventId, OccurredAt);

public sealed record UomConversionChanged(Guid EventId, DateTimeOffset OccurredAt, Guid ConversionId, Guid FromUomId, Guid ToUomId, ChangeKind Change)
    : DomainEvent(EventId, OccurredAt);
