using Identity.Application.Abstractions;
using Identity.Application.Audit;
using Identity.Contracts;
using Identity.Infrastructure.Persistence;

namespace Identity.Infrastructure.Audit;

public sealed class AuditWriter(
    IdentityDbContext db,
    IRequestContext request,
    ICurrentActor actor
) : IAuditWriter
{
    public void Add(AuditEntry entry)
    {
        // Events like SessionRevoked don't say who caused them. Use the person making this request.
        if (entry.ActorId is null && actor.IsAuthenticated)
            entry.ActorId = actor.Id;

        entry.IpAddress = Truncate(request.IpAddress, 45);
        entry.UserAgent = Truncate(request.UserAgent, 512);
        entry.CorrelationId = Truncate(request.CorrelationId, 100);

        // No SaveChanges here: the entry is saved in the same transaction as the change it describes.
        // The actor's email snapshot is added by IdentityDbContext just before saving.
        db.AuditEntries.Add(entry);
    }

    // The columns have a maximum length. A very long header must not make the whole save fail.
    private static string? Truncate(string? value, int maxLength) =>
        value is { Length: > 0 } && value.Length > maxLength ? value[..maxLength] : value;
}