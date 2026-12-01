namespace ERP.Messaging.Outbox;

public sealed class OutboxMessage
{
    public Guid Id { get; init; }
    public string Type { get; init; } = default!;        // assembly-qualified or registered type name
    public string Payload { get; init; } = default!;     // JSON, ids only, never secrets
    public DateTimeOffset OccurredAt { get; init; }
    public DateTimeOffset? ProcessedAt { get; set; }
    public int RetryCount { get; set; }
    public string? Error { get; set; }
}
