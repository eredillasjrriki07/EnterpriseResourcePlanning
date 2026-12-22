using MasterData.Domain.Common;

namespace MasterData.Application.Attachments;

public sealed record UploadAttachmentRequest(
    AttachmentOwnerType OwnerType,
    Guid OwnerId,
    string FileName,
    string ContentType,
    Stream Content,
    string? Description
);

public sealed record UpdateAttachmentRequest(string? Description, string Version);

public sealed record AttachmentDetails(
    Guid Id,
    string FileName,
    string ContentType,
    long SizeBytes,
    string? Description,
    DateTimeOffset UploadedAt,
    Guid? UploadedBy,
    string Version
);

// The caller disposes Content
public sealed record AttachmentDownload(string FileName, string ContentType, Stream Content);
