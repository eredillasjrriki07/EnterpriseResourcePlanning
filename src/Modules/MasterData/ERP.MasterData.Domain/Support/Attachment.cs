using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Time;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Domain.Support;

/// <summary>Metadata only. The file lives in secure storage behind StorageKey (spec 4.8).</summary>
public sealed class Attachment : MasterDataAggregateRoot
{
    public const long MaxSizeBytes = 25 * 1024 * 1024;
    public AttachmentOwnerType OwnerType { get; private set; }
    public Guid OwnerId { get; private set; }
    public string FileName { get; private set; } = null!;
    public string ContentType { get; private set; } = null!;
    public long SizeBytes { get; private set; }
    public string StorageKey { get; private set; } = null!;
    public string Checksum { get; private set; } = null!;
    public string? Description { get; private set; }

    private Attachment() { }

    private Attachment(AttachmentOwnerType ownerType, Guid ownerId, string fileName, string contentType, long sizeBytes, string storageKey, string checksum, string? description, DateTimeOffset now)
        : base(GuidV7.New(), now)
    {
        OwnerType = ownerType;
        OwnerId = ownerId;
        FileName = fileName;
        ContentType = contentType;
        SizeBytes = sizeBytes;
        StorageKey = storageKey;
        Checksum = checksum;
        Description = description;
    }

    public static Attachment Create(AttachmentOwnerType ownerType, Guid ownerId, string fileName, string contentType, long sizeBytes, string storageKey, string checksum, string? description, IClock clock)
    {
        if (sizeBytes is <= 0 or > MaxSizeBytes) throw MasterDataErrors.InvalidAttachmentSize(MaxSizeBytes);

        return new Attachment(
            ownerType, 
            ownerId,
            Guard.Text(Path.GetFileName(fileName), "File name", 255),
            Guard.Text(contentType, "Content type", 100).ToLowerInvariant(),
            sizeBytes,
            Guard.Text(storageKey, "Storage key", 500),
            Guard.Text(checksum, "Checksum", 128).ToLowerInvariant(),
            Guard.OptionalText(description, "Description", 500),
            clock.UtcNow
        );
    }

    public void UpdateDescription(string? description, IClock clock)
    {
        Description = Guard.OptionalText(description, "Description", 500);
        Touch(clock.UtcNow);
    }
}