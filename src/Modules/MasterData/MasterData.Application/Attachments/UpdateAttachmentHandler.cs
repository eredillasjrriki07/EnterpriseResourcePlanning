using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;

namespace MasterData.Application.Attachments;

public sealed class UpdateAttachmentHandler(
    IAttachmentRepository attachments,
    AttachmentAccess access,
    AuditTrail audit,
    IClock clock,
    IUnitOfWork uow
)
{
    // Only the description. To replace the file, upload a new one and remove this one.
    public async Task HandleAsync(Guid attachmentId, UpdateAttachmentRequest input, CancellationToken ct)
    {
        var attachment = await attachments.GetByIdAsync(attachmentId, ct)
            ?? throw ApplicationErrors.AttachmentNotFound();

        access.EnsureCanSeeOwner(attachment.OwnerType);
        attachments.SetExpectedVersion(attachment, input.Version);

        var before = attachment.Description;
        attachment.UpdateDescription(input.Description, clock);

        audit.Record("AttachmentUpdated", AuditSubjects.Attachment, attachment.Id,
            new { description = new { before, after = attachment.Description } });

        await uow.SaveChangesAsync(ct);
    }
}
