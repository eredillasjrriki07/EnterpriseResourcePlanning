using ERP.SharedKernel.Primitives;
using ERP.SharedKernel.Time;
using Identity.Contracts;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using System.Text.Json;

namespace MasterData.Application.Audit;

// Domain events are audited by AuditEventHandler. Handlers call Record themselves only for
// changes that raise no domain event (attributes, supplier references, attachments, exports...).
public sealed class AuditTrail(IAuditWriter writer, ICurrentActor actor, IClock clock)
{
    public void Record(string action, string subjectType, Guid? subjectId, object? details = null, IDomainEvent? source = null) =>
        writer.Add(new AuditEntry
        {
            OccurredAt = source?.OccurredAt ?? clock.UtcNow,
            ActorId = actor.IdOrNull(),
            Action = action,
            SubjectType = subjectType,
            SubjectId = subjectId,
            Outcome = AuditOutcome.Success,
            EventId = source?.EventId,
            DetailsJson = details is null ? null : JsonSerializer.Serialize(details)
        });
}
