using Identity.Application.Common;

namespace Identity.Application.Audit;

public sealed record AuditSearch(
    Guid? ActorId,
    Guid? SubjectId,
    string? Action,
    string? Outcome,
    DateTimeOffset? From,
    DateTimeOffset? To,
    bool Descending,       // sorted by time; newest first by default
    PageRequest Page
);

public sealed record AuditLogItem(
    Guid Id,
    DateTimeOffset OccurredAt,
    Guid? ActorId,
    string? ActorEmail,
    string Action,
    Guid? SubjectId,
    string Outcome,
    string? IpAddress,
    string? UserAgent,
    string? CorrelationId,
    string? DetailsJson
);