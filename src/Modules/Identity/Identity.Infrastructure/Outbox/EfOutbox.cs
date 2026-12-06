using ERP.Messaging.Outbox;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Integration;
using Identity.Infrastructure.Persistence;
using System.Text.Json;

namespace Identity.Infrastructure.Outbox;

public sealed class EfOutbox(IdentityDbContext db) : IOutbox
{
    // Adds to the current unit of work, so the message is saved in the same transaction as the change.
    public void Add(IIntegrationEvent integrationEvent)
    {
        var type = integrationEvent.GetType();

        db.OutboxMessages.Add(new OutboxMessage
        {
            Id = GuidV7.New(),
            Type = OutboxSerialization.TypeName(type),
            Payload = JsonSerializer.Serialize(integrationEvent, type, OutboxSerialization.Json),
            OccurredAt = integrationEvent.OccurredAt
        });
    }
}