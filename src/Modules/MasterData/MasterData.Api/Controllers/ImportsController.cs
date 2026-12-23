using MasterData.Api.Authorization;
using MasterData.Application.Imports;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

public sealed class ImportsController : BaseApiController
{
    // GET /api/v1/master-data/imports?entityKind=&status=&page=&size=
    [HttpGet]
    [HasPermission(MasterDataPermissions.ImportsView)]
    public async Task<IActionResult> Search(
        [FromQuery] ImportSearchQuery query,
        [FromServices] SearchImportsHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(
            new SearchImportsRequest(query.EntityKind, query.Status, query.Page, query.Size), ct));

    // GET /api/v1/master-data/imports/{id}   (includes the result of every row)
    [HttpGet("{id:guid}")]
    [HasPermission(MasterDataPermissions.ImportsView)]
    public async Task<IActionResult> Get(
        Guid id,
        [FromServices] GetImportHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(id, ct));

    // POST /api/v1/master-data/imports/preview   (multipart/form-data, with an Idempotency-Key header)
    // No [HasPermission]: the permission depends on what is imported, so the handler checks it.
    [HttpPost("preview")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Preview(
        [FromForm] PreviewImportForm form,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        [FromServices] PreviewImportHandler handler,
        CancellationToken ct)
    {
        await using var content = form.File.OpenReadStream();

        return Ok(await handler.HandleAsync(
            new PreviewImportRequest(form.EntityKind, form.File.FileName, idempotencyKey, content), ct));
    }

    // POST /api/v1/master-data/imports/{id}/commit   (also needs the import permission of the resource)
    [HttpPost("{id:guid}/commit")]
    [HasPermission(MasterDataPermissions.ImportsCommit)]
    public async Task<IActionResult> Commit(
        Guid id,
        CommitImportRequest request,
        [FromServices] CommitImportHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(id, request, ct));

    // POST /api/v1/master-data/imports/{id}/cancel
    // No [HasPermission]: like preview, the handler checks the import permission of the resource.
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromServices] CancelImportHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
