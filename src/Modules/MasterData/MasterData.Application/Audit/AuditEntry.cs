using ERP.SharedKernel.Ids;

namespace MasterData.Application.Audit;

public sealed class AuditEntry
{
    public Guid Id { get; init; } = GuidV7.New();
    public DateTimeOffset OccurredAt { get; init; }
    public Guid? ActorId { get; init; }
    public string? ActorName { get; set; }     // snapshot, filled by the writer (IUserDirectory)
    public string Action { get; init; } = default!;
    public string SubjectType { get; init; } = default!; // see AuditSubjects
    public Guid? SubjectId { get; init; }
    public string Outcome { get; init; } = default!;
    public Guid? EventId { get; init; }        // links the entry to its outbox event
    public string? IpAddress { get; set; }     // filled by the writer
    public string? UserAgent { get; set; }     // filled by the writer
    public string? CorrelationId { get; set; } // filled by the writer
    public string? DetailsJson { get; init; }  // never full tax ids, file contents or secrets
}
