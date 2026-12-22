namespace MasterData.Application.Options;

// The size limit is a Domain rule: Attachment.MaxSizeBytes
public sealed class AttachmentOptions
{
    public const string SectionName = "MasterData:Attachments";

    // Empty means the default list. (The configuration binder adds to a list, it never replaces it.)
    public List<string> AllowedContentTypes { get; set; } = [];

    private static readonly string[] Defaults =
    [
        "application/pdf",
        "image/jpeg",
        "image/png",
        "image/webp",
        "text/plain",
        "text/csv",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    ];

    public IReadOnlyCollection<string> EffectiveContentTypes =>
        AllowedContentTypes.Count > 0 ? AllowedContentTypes : Defaults;
}
