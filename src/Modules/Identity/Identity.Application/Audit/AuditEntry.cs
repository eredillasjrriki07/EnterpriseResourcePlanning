using ERP.SharedKernel.Ids;

namespace Identity.Application.Audit;

public sealed class AuditEntry
{
    public Guid Id { get; init; } = GuidV7.New();
    public DateTimeOffset OccurredAt { get; init; }
    public Guid? ActorId { get; init; }
    public string? ActorEmail { get; set; } // snapshot, filled by the writer
    public string Action { get; init; } = default!;
    public Guid? SubjectId { get; init; }
    public string Outcome { get; init; } = default!;
    public string? IpAddress { get; set; } // filled by the writer
    public string? UserAgent { get; set; } // filled by the writer
    public string? CorrelationId { get; set; } // filled by the writer
    public string? DetailsJson { get; init; }  // before/after diff, or extra details. Never secrets.
}
