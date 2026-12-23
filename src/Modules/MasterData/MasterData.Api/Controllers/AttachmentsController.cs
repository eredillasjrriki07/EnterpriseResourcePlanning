using MasterData.Api.Authorization;
using MasterData.Application.Attachments;
using MasterData.Contracts.Permissions;
using MasterData.Domain.Common;
using MasterData.Domain.Support;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MasterData.Api.Controllers;

// The handlers also check that the caller may see the item or partner the file belongs to
public sealed class AttachmentsController : BaseApiController
{
    // The file itself, plus room for the other form fields
    private const long MaxRequestBytes = Attachment.MaxSizeBytes + 1024 * 1024;

    // GET /api/v1/master-data/attachments?ownerType=&ownerId=
    [HttpGet]
    [HasPermission(MasterDataPermissions.AttachmentsView)]
    public async Task<IActionResult> GetAll(
        [FromQuery, BindRequired] AttachmentOwnerType ownerType,
        [FromQuery, BindRequired] Guid ownerId,
        [FromServices] GetAttachmentsHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(ownerType, ownerId, ct));

    // POST /api/v1/master-data/attachments   (multipart/form-data)
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
    [HasPermission(MasterDataPermissions.AttachmentsManage)]
    public async Task<IActionResult> Upload(
        [FromForm] UploadAttachmentForm form,
        [FromServices] UploadAttachmentHandler handler,
        CancellationToken ct)
    {
        await using var content = form.File.OpenReadStream();

        var request = new UploadAttachmentRequest(
            form.OwnerType, form.OwnerId, form.File.FileName, form.File.ContentType, content, form.Description);

        return CreatedPart(await handler.HandleAsync(request, ct));
    }

    // GET /api/v1/master-data/attachments/{id}/content
    [HttpGet("{id:guid}/content")]
    [HasPermission(MasterDataPermissions.AttachmentsView)]
    public async Task<IActionResult> GetContent(
        Guid id,
        [FromServices] DownloadAttachmentHandler handler,
        CancellationToken ct)
    {
        var file = await handler.HandleAsync(id, ct);

        // The uploader chose the content type, so the browser must save the file and never guess what it is
        Response.Headers.XContentTypeOptions = "nosniff";

        return File(file.Content, file.ContentType, file.FileName);   // also disposes the stream
    }

    // PUT /api/v1/master-data/attachments/{id}   (the description. The file itself never changes.)
    [HttpPut("{id:guid}")]
    [HasPermission(MasterDataPermissions.AttachmentsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateAttachmentRequest request,
        [FromServices] UpdateAttachmentHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // DELETE /api/v1/master-data/attachments/{id}
    [HttpDelete("{id:guid}")]
    [HasPermission(MasterDataPermissions.AttachmentsManage)]
    public async Task<IActionResult> Remove(
        Guid id,
        [FromServices] RemoveAttachmentHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
