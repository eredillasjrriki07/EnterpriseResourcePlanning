using MasterData.Api.Authorization;
using MasterData.Application.Items;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MasterData.Api.Controllers;

public sealed class ItemsController : BaseApiController
{
    // GET /api/v1/master-data/items
    [HttpGet]
    [HasPermission(MasterDataPermissions.ItemsView)]
    public async Task<IActionResult> Search(
        [FromQuery] ItemSearchQuery query,
        [FromServices] SearchItemsHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(query.ToRequest(), ct));

    // GET /api/v1/master-data/items/{id}
    // Includes the version.
    [HttpGet("{id:guid}")]
    [HasPermission(MasterDataPermissions.ItemsView)]
    public async Task<IActionResult> Get(
        Guid id,
        [FromServices] GetItemHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(id, ct));

    // POST /api/v1/master-data/items
    [HttpPost]
    [HasPermission(MasterDataPermissions.ItemsCreate)]
    public async Task<IActionResult> Create(
        CreateItemRequest request,
        [FromServices] CreateItemHandler handler,
        CancellationToken ct)
    {
        var response = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = response.ItemId }, response);
    }

    // PUT /api/v1/master-data/items/{id}
    // The body carries the version from GET.
    [HttpPut("{id:guid}")]
    [HasPermission(MasterDataPermissions.ItemsUpdate)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateItemRequest request,
        [FromServices] UpdateItemHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/items/{id}/deactivate
    [HttpPost("{id:guid}/deactivate")]
    [HasPermission(MasterDataPermissions.ItemsDeactivate)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        [FromServices] DeactivateItemHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/items/{id}/reactivate
    // The body is optional: fixes for what stopped being valid while the item was inactive.
    [HttpPost("{id:guid}/reactivate")]
    [HasPermission(MasterDataPermissions.ItemsReactivate)]
    public async Task<IActionResult> Reactivate(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ReactivateItemRequest? request,
        [FromServices] ReactivateItemHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request ?? new ReactivateItemRequest(null, null, null), ct);
        return NoContent();
    }
}
