using MasterData.Application.Attachments;
using MasterData.Domain.Common;

namespace MasterData.Application.Abstractions;

public interface IAttachmentQueries
{
    Task<IReadOnlyList<AttachmentDetails>> GetForOwnerAsync(AttachmentOwnerType ownerType, Guid ownerId, CancellationToken ct);
}
