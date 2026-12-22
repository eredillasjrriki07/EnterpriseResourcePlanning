using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;

namespace MasterData.Application.Attachments;

public sealed class DownloadAttachmentHandler(
    IAttachmentRepository attachments,
    IFileStorage storage,
    AttachmentAccess access,
    AuditTrail audit,
    IUnitOfWork uow
)
{
    public async Task<AttachmentDownload> HandleAsync(Guid attachmentId, CancellationToken ct)
    {
        var attachment = await attachments.GetByIdAsync(attachmentId, ct)
            ?? throw ApplicationErrors.AttachmentNotFound();

        access.EnsureCanSeeOwner(attachment.OwnerType);

        // Audited before the file is opened: no download without a trace
        audit.Record("AttachmentDownloaded", AuditSubjects.Attachment, attachment.Id,
            new { attachment.OwnerType, attachment.OwnerId, attachment.FileName });
        await uow.SaveChangesAsync(ct);

        return new AttachmentDownload(
            attachment.FileName, attachment.ContentType, await storage.OpenReadAsync(attachment.StorageKey, ct));
    }
}
