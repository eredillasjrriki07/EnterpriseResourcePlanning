using ERP.SharedKernel.Primitives;
using MasterData.Domain.Common;

namespace MasterData.Domain.Support;

public sealed record MasterDataImportCompleted(Guid EventId, DateTimeOffset OccurredAt, Guid BatchId, ImportEntityKind EntityKind, int CreatedCount, int UpdatedCount, int SkippedCount, int FailedCount)
    : DomainEvent(EventId, OccurredAt);
