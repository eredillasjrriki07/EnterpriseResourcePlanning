using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Common;

namespace MasterData.Application.Attachments;

public sealed class GetAttachmentsHandler(IAttachmentQueries queries, AttachmentAccess access)
{
    public Task<IReadOnlyList<AttachmentDetails>> HandleAsync(AttachmentOwnerType ownerType, Guid ownerId, CancellationToken ct)
    {
        access.EnsureCanSeeOwner(RequestGuard.Defined(ownerType, "ownerType"));
        return queries.GetForOwnerAsync(ownerType, ownerId, ct);
    }
}
