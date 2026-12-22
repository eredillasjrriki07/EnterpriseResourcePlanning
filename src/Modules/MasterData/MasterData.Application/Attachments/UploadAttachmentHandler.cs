using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using MasterData.Application.Options;
using MasterData.Domain.Common;
using MasterData.Domain.Support;
using Microsoft.Extensions.Options;

namespace MasterData.Application.Attachments;

public sealed class UploadAttachmentHandler(
    IAttachmentRepository attachments,
    IBusinessPartnerRepository partners,
    IItemRepository items,
    IFileStorage storage,
    AttachmentAccess access,
    IOptions<AttachmentOptions> options,
    AuditTrail audit,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<CreatedResponse> HandleAsync(UploadAttachmentRequest input, CancellationToken ct)
    {
        var ownerType = RequestGuard.Defined(input.OwnerType, "ownerType");
        access.EnsureCanSeeOwner(ownerType);

        var contentType = input.ContentType?.Trim() ?? string.Empty;
        if (!options.Value.EffectiveContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase))
            throw ValidationException.ForField("contentType", "This type of file is not allowed.");

        await EnsureOwnerExistsAsync(ownerType, input.OwnerId, ct);

        // The key never contains the user's file name
        var key = $"attachments/{GuidV7.New():N}";
        var file = await storage.SaveAsync(key, input.Content, Attachment.MaxSizeBytes, ct);

        try
        {
            var attachment = Attachment.Create(
                ownerType, input.OwnerId, input.FileName, contentType,
                file.SizeBytes, key, file.Checksum, input.Description, clock);

            attachments.Add(attachment);
            audit.Record("AttachmentUploaded", AuditSubjects.Attachment, attachment.Id,
                new { attachment.OwnerType, attachment.OwnerId, attachment.FileName, attachment.SizeBytes, attachment.Checksum });

            await uow.SaveChangesAsync(ct);

            return new CreatedResponse(attachment.Id);
        }
        catch
        {
            // Not saved, so don't leave the file behind. Runs even when the request was cancelled.
            await storage.DeleteAsync(key, CancellationToken.None);
            throw;
        }
    }

    private async Task EnsureOwnerExistsAsync(AttachmentOwnerType ownerType, Guid ownerId, CancellationToken ct)
    {
        if (ownerType == AttachmentOwnerType.Item)
            _ = await items.GetByIdAsync(ownerId, ct) ?? throw ApplicationErrors.ItemNotFound();
        else
            _ = await partners.GetByIdAsync(ownerId, ct) ?? throw ApplicationErrors.PartnerNotFound();
    }
}
