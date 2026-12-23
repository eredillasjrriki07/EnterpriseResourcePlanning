using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Infrastructure.Persistence;

namespace MasterData.Infrastructure.Audit;

public sealed class AuditWriter(MasterDataDbContext db, IRequestContext request) : IAuditWriter
{
    public void Add(AuditEntry entry)
    {
        entry.IpAddress = Truncate(request.IpAddress, 45);
        entry.UserAgent = Truncate(request.UserAgent, 512);
        entry.CorrelationId = Truncate(request.CorrelationId, 100);

        // No SaveChanges here: the entry is saved in the same transaction as the change it describes.
        // The actor's name is added by the UnitOfWork just before saving.
        db.AuditEntries.Add(entry);
    }

    // The columns have a maximum length. A very long header must not make the whole save fail.
    private static string? Truncate(string? value, int maxLength) =>
        value is { Length: > 0 } && value.Length > maxLength ? value[..maxLength] : value;
}
