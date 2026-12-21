using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.Support;

public sealed record MasterDataImportCompleted(Guid EventId, DateTimeOffset OccurredAt, Guid BatchId, ImportEntityKind EntityKind, int CreatedCount, int UpdatedCount, int SkippedCount, int FailedCount)
    : DomainEvent(EventId, OccurredAt);
