using MasterData.Application.Abstractions;
using MasterData.Application.Attachments;
using MasterData.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Queries;

public sealed class AttachmentQueries(MasterDataDbContext db) : IAttachmentQueries
{
    public async Task<IReadOnlyList<AttachmentDetails>> GetForOwnerAsync(
        AttachmentOwnerType ownerType, Guid ownerId, CancellationToken ct) =>
        await db.Attachments
            .AsNoTracking()
            .Where(a => a.OwnerType == ownerType && a.OwnerId == ownerId)
            .OrderByDescending(a => a.CreatedAt)
            .ThenBy(a => a.Id)
            .Select(a => new AttachmentDetails(
                a.Id,
                a.FileName,
                a.ContentType,
                a.SizeBytes,
                a.Description,
                a.CreatedAt,
                a.CreatedBy,
                EF.Property<uint>(a, "xmin").ToString()))
            .ToListAsync(ct);
}
