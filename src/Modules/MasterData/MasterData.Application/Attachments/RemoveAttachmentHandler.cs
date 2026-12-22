using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;

namespace MasterData.Application.Attachments;

public sealed class RemoveAttachmentHandler(
    IAttachmentRepository attachments,
    IFileStorage storage,
    AttachmentAccess access,
    AuditTrail audit,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid attachmentId, CancellationToken ct)
    {
        var attachment = await attachments.GetByIdAsync(attachmentId, ct)
            ?? throw ApplicationErrors.AttachmentNotFound();

        access.EnsureCanSeeOwner(attachment.OwnerType);

        attachments.Remove(attachment);
        audit.Record("AttachmentRemoved", AuditSubjects.Attachment, attachment.Id,
            new { attachment.OwnerType, attachment.OwnerId, attachment.FileName, attachment.Checksum });

        await uow.SaveChangesAsync(ct);

        // After the commit: if this fails there is an unused file, but never a row without its file
        await storage.DeleteAsync(attachment.StorageKey, CancellationToken.None);
    }
}
