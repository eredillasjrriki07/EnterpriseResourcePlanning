namespace ERP.Messaging.Outbox;

// Each module's DbContext maps this to its own schema's outbox table.
public sealed class OutboxMessage
{
    public Guid Id { get; init; }
    public string Type { get; init; } = default!;        // "Namespace.Type, Assembly" (no version)
    public string Payload { get; init; } = default!;     // JSON, ids only, never secrets
    public DateTimeOffset OccurredAt { get; init; }
    public DateTimeOffset? ProcessedAt { get; set; }
    public int RetryCount { get; set; }
    public DateTimeOffset? NextAttemptAt { get; set; }   // after a failure: the earliest time to try again
    public string? Error { get; set; }
}