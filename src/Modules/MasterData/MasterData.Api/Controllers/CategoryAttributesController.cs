using MasterData.Api.Authorization;
using MasterData.Application.Categories;
using MasterData.Application.Categories.Attributes;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

public sealed class CategoryAttributesController : BaseApiController
{
    // GET /api/v1/master-data/category-attributes
    [HttpGet]
    [HasPermission(MasterDataPermissions.ItemCategoriesView)]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool includeInactive,
        [FromServices] GetAttributesHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(includeInactive, ct));

    // POST /api/v1/master-data/category-attributes
    [HttpPost]
    [HasPermission(MasterDataPermissions.ItemCategoriesCreate)]
    public async Task<IActionResult> Create(
        CreateAttributeRequest request,
        [FromServices] CreateAttributeHandler handler,
        CancellationToken ct) =>
        CreatedPart(await handler.HandleAsync(request, ct));

    // PUT /api/v1/master-data/category-attributes/{id}
    // The body carries the version from GET.
    [HttpPut("{id:guid}")]
    [HasPermission(MasterDataPermissions.ItemCategoriesUpdate)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateAttributeRequest request,
        [FromServices] UpdateAttributeHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/category-attributes/{id}/deactivate
    [HttpPost("{id:guid}/deactivate")]
    [HasPermission(MasterDataPermissions.ItemCategoriesDeactivate)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        [FromServices] SetAttributeStatusHandler handler,
        CancellationToken ct)
    {
        await handler.DeactivateAsync(id, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/category-attributes/{id}/reactivate
    [HttpPost("{id:guid}/reactivate")]
    [HasPermission(MasterDataPermissions.ItemCategoriesReactivate)]
    public async Task<IActionResult> Reactivate(
        Guid id,
        [FromServices] SetAttributeStatusHandler handler,
        CancellationToken ct)
    {
        await handler.ReactivateAsync(id, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/category-attributes/{id}/allowed-values
    [HttpPost("{id:guid}/allowed-values")]
    [HasPermission(MasterDataPermissions.ItemCategoriesUpdate)]
    public async Task<IActionResult> AddAllowedValue(
        Guid id,
        AddAllowedValueRequest request,
        [FromServices] ManageAllowedValuesHandler handler,
        CancellationToken ct)
    {
        await handler.AddAsync(id, request, ct);
        return NoContent();
    }

    // PUT /api/v1/master-data/category-attributes/{id}/allowed-values/{code}
    // Items store the code, so it never changes. Retire a value with isActive = false.
    [HttpPut("{id:guid}/allowed-values/{code}")]
    [HasPermission(MasterDataPermissions.ItemCategoriesUpdate)]
    public async Task<IActionResult> UpdateAllowedValue(
        Guid id,
        string code,
        UpdateAllowedValueRequest request,
        [FromServices] ManageAllowedValuesHandler handler,
        CancellationToken ct)
    {
        await handler.UpdateAsync(id, code, request, ct);
        return NoContent();
    }
}
