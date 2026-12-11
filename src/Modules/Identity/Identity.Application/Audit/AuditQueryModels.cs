using Identity.Application.Common;

namespace Identity.Application.Audit;

public sealed record AuditSearch(
    Guid? ActorId,
    Guid? SubjectId,
    string? Action,
    string? Outcome,
    string? Text,
    DateTimeOffset? From,
    DateTimeOffset? To,
    bool Descending,
    PageRequest Page
);

public sealed record AuditLogItem(
    Guid Id,
    DateTimeOffset OccurredAt,
    Guid? ActorId,
    string? ActorEmail,    // the address at the time of the action
    string? ActorName,     // the current name of the actor, when the actor is a user
    string Action,
    Guid? SubjectId,
    string? SubjectName,   // the current name of the user or role the action was about
    string Outcome,
    string? IpAddress,
    string? UserAgent,
    string? CorrelationId,
    string? DetailsJson
);