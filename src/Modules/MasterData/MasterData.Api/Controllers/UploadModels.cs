using MasterData.Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MasterData.Api.Controllers;

// multipart/form-data. BindRequired, because a missing enum or Guid would silently become 0.

public sealed class UploadAttachmentForm
{
    [BindRequired] public AttachmentOwnerType OwnerType { get; set; }
    [BindRequired] public Guid OwnerId { get; set; }
    public string? Description { get; set; }
    public IFormFile File { get; set; } = null!;
}

public sealed class PreviewImportForm
{
    [BindRequired] public ImportEntityKind EntityKind { get; set; }
    public IFormFile File { get; set; } = null!;
}
