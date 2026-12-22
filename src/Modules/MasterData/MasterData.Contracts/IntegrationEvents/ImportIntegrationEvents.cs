using ERP.SharedKernel.Integration;

namespace MasterData.Contracts.IntegrationEvents;

public enum ImportedRecordType { BusinessPartner, Item }

public sealed record MasterDataImportCompleted(
    Guid EventId,
    DateTimeOffset OccurredAt,
    Guid? ActorId,
    Guid BatchId,
    ImportedRecordType RecordType,
    int CreatedCount,
    int UpdatedCount,
    int SkippedCount,
    int FailedCount
) : IIntegrationEvent;
