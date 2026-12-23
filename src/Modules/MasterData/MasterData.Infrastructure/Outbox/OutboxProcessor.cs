using ERP.Messaging;
using ERP.Messaging.Outbox;
using ERP.SharedKernel.Integration;
using ERP.SharedKernel.Time;
using MasterData.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace MasterData.Infrastructure.Outbox;

// Reads only Master Data's outbox table. Identity has its own processor for its own table.
// Runs in the background for as long as the application runs. It delivers saved outbox messages
// after the transaction that created them has been committed.
public sealed class OutboxProcessor(
    IServiceScopeFactory scopeFactory,
    IOptions<OutboxOptions> options,
    IClock clock,
    ILogger<OutboxProcessor> logger
) : BackgroundService
{
    // How long to wait after the 1st, 2nd, 3rd... failure. The last value is used for any later failure.
    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromSeconds(10),
        TimeSpan.FromSeconds(30),
        TimeSpan.FromMinutes(2),
        TimeSpan.FromMinutes(10),
        TimeSpan.FromHours(1),
        TimeSpan.FromHours(6)
    ];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;

        while (!stoppingToken.IsCancellationRequested)
        {
            var processed = 0;

            try
            {
                processed = await ProcessBatchAsync(settings, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                // For example, the database is down. Try again at the next round.
                logger.LogError(ex, "The Master Data outbox processor failed to read its messages.");
            }

            // A full batch means there may be more waiting, so go again right away
            if (processed >= settings.BatchSize)
                continue;

            try
            {
                await Task.Delay(settings.PollInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task<int> ProcessBatchAsync(OutboxOptions settings, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MasterDataDbContext>();

        var now = clock.UtcNow;

        var batch = await db.OutboxMessages
            .AsNoTracking()
            .Where(m => m.ProcessedAt == null &&
                        m.RetryCount < settings.MaxRetries &&
                        (m.NextAttemptAt == null || m.NextAttemptAt <= now))
            .OrderBy(m => m.OccurredAt)
            .Take(settings.BatchSize)
            .ToListAsync(ct);

        foreach (var message in batch)
            await ProcessMessageAsync(db, message, ct);

        return batch.Count;
    }

    private async Task ProcessMessageAsync(MasterDataDbContext db, OutboxMessage message, CancellationToken ct)
    {
        try
        {
            var integrationEvent = Deserialize(message);

            // A scope of its own per message: the handlers get a fresh DbContext, and a failed
            // handler can't leave half-finished changes that would be saved with the next message.
            using (var handlerScope = scopeFactory.CreateScope())
            {
                var bus = handlerScope.ServiceProvider.GetRequiredService<IEventBus>();
                await bus.PublishAsync(integrationEvent, ct);
            }

            await db.OutboxMessages
                .Where(m => m.Id == message.Id)
                .ExecuteUpdateAsync(
                    set => set
                        .SetProperty(m => m.ProcessedAt, clock.UtcNow)
                        .SetProperty(m => m.Error, (string?)null),
                    ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;   // the application is stopping. The message stays pending for the next start.
        }
        catch (Exception ex)
        {
            var retries = message.RetryCount + 1;
            var delay = RetryDelays[Math.Min(retries, RetryDelays.Length) - 1];
            var nextAttempt = clock.UtcNow + delay;
            var error = ex.Message.Length > 2000 ? ex.Message[..2000] : ex.Message;

            logger.LogWarning(ex,
                "Master Data outbox message {MessageId} ({Type}) failed, attempt {Attempt}. Next try at {NextAttempt}.",
                message.Id,
                message.Type,
                retries,
                nextAttempt
            );

            await db.OutboxMessages
                .Where(m => m.Id == message.Id)
                .ExecuteUpdateAsync(
                    set => set
                        .SetProperty(m => m.RetryCount, retries)
                        .SetProperty(m => m.NextAttemptAt, nextAttempt)
                        .SetProperty(m => m.Error, error),
                    ct);
        }
    }

    private static IIntegrationEvent Deserialize(OutboxMessage message)
    {
        var type = Type.GetType(message.Type, throwOnError: false)
            ?? throw new InvalidOperationException($"Unknown outbox message type '{message.Type}'.");

        return (IIntegrationEvent)JsonSerializer.Deserialize(message.Payload, type, OutboxSerialization.Json)!;
    }
}
