using ERP.Messaging.Outbox;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Integration;
using MasterData.Application.Abstractions;
using MasterData.Infrastructure.Persistence;
using System.Text.Json;

namespace MasterData.Infrastructure.Outbox;

public sealed class MasterDataOutbox(MasterDataDbContext db) : IMasterDataOutbox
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
