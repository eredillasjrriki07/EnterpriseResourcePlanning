using MasterData.Application.Common;

namespace MasterData.Application.Audit;

public sealed record SearchAuditHistoryRequest(
    string? SubjectType,
    Guid? SubjectId,
    Guid? ActorId,
    string? Action,
    DateTimeOffset? From,
    DateTimeOffset? To,
    bool Descending = true,
    int? Page = null,
    int? Size = null
);

public sealed record AuditSearch(
    string? SubjectType,
    Guid? SubjectId,
    Guid? ActorId,
    string? Action,
    DateTimeOffset? From,
    DateTimeOffset? To,
    bool Descending,
    PageRequest Page
);

public sealed record AuditHistoryItem(
    Guid Id,
    DateTimeOffset OccurredAt,
    Guid? ActorId,
    string? ActorName,
    string Action,
    string SubjectType,
    Guid? SubjectId,
    string Outcome,
    string? CorrelationId,
    string? DetailsJson
);
