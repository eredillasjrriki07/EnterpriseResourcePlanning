namespace MasterData.Infrastructure.Outbox;

public sealed class OutboxOptions
{
    public const string SectionName = "MasterData:Outbox";

    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(2);
    public int BatchSize { get; set; } = 20;
    public int MaxRetries { get; set; } = 8;   // after this the message stays in the table with its error
}
