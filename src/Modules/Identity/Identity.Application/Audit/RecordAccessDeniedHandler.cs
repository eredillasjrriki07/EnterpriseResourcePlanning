using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;
using System.Text.Json;

namespace Identity.Application.Audit;

public sealed class RecordAccessDeniedHandler(
    IAuditWriter audit,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    // The missing permission is audited here, and never returned to the client
    public async Task HandleAsync(string requiredPermission, string requestPath, CancellationToken ct)
    {
        audit.Add(new AuditEntry
        {
            OccurredAt = clock.UtcNow,
            ActorId = actor.IsAuthenticated ? actor.Id : null,
            Action = "AccessDenied",
            Outcome = AuditOutcome.Denied,
            DetailsJson = JsonSerializer.Serialize(new { permission = requiredPermission, path = requestPath })
        });

        await uow.SaveChangesAsync(ct);
    }
}