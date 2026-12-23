using MasterData.Api.Authorization;
using MasterData.Application.Categories;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

public sealed class ItemCategoriesController : BaseApiController
{
    // GET /api/v1/master-data/item-categories
    // The whole tree, not paged.
    [HttpGet]
    [HasPermission(MasterDataPermissions.ItemCategoriesView)]
    public async Task<IActionResult> GetTree(
        [FromQuery] bool includeInactive,
        [FromServices] GetCategoryTreeHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(includeInactive, ct));

    // GET /api/v1/master-data/item-categories/{id}
    [HttpGet("{id:guid}")]
    [HasPermission(MasterDataPermissions.ItemCategoriesView)]
    public async Task<IActionResult> Get(
        Guid id,
        [FromServices] GetCategoryHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(id, ct));

    // POST /api/v1/master-data/item-categories
    [HttpPost]
    [HasPermission(MasterDataPermissions.ItemCategoriesCreate)]
    public async Task<IActionResult> Create(
        CreateCategoryRequest request,
        [FromServices] CreateCategoryHandler handler,
        CancellationToken ct)
    {
        var response = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = response.CategoryId }, response);
    }

    // PUT /api/v1/master-data/item-categories/{id}
    // The body carries the version from GET.
    [HttpPut("{id:guid}")]
    [HasPermission(MasterDataPermissions.ItemCategoriesUpdate)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateCategoryRequest request,
        [FromServices] UpdateCategoryHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/item-categories/{id}/move
    [HttpPost("{id:guid}/move")]
    [HasPermission(MasterDataPermissions.ItemCategoriesUpdate)]
    public async Task<IActionResult> Move(
        Guid id,
        MoveCategoryRequest request,
        [FromServices] MoveCategoryHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/item-categories/{id}/deactivate
    [HttpPost("{id:guid}/deactivate")]
    [HasPermission(MasterDataPermissions.ItemCategoriesDeactivate)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        [FromServices] DeactivateCategoryHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/item-categories/{id}/reactivate
    [HttpPost("{id:guid}/reactivate")]
    [HasPermission(MasterDataPermissions.ItemCategoriesReactivate)]
    public async Task<IActionResult> Reactivate(
        Guid id,
        [FromServices] ReactivateCategoryHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
