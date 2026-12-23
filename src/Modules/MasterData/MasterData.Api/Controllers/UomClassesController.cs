using MasterData.Api.Authorization;
using MasterData.Application.UnitsOfMeasure;
using MasterData.Application.UnitsOfMeasure.Classes;
using MasterData.Application.UnitsOfMeasure.Units;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

public sealed class UomClassesController : BaseApiController
{
    // GET /api/v1/master-data/uom-classes
    // Every class with its units, not paged.
    [HttpGet]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureView)]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool includeInactive,
        [FromServices] GetUomClassesHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(includeInactive, ct));

    // GET /api/v1/master-data/uom-classes/{id}
    [HttpGet("{id:guid}")]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureView)]
    public async Task<IActionResult> Get(
        Guid id,
        [FromServices] GetUomClassHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(id, ct));

    // POST /api/v1/master-data/uom-classes
    // Also creates the class's reference unit.
    [HttpPost]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureCreate)]
    public async Task<IActionResult> Create(
        CreateUomClassRequest request,
        [FromServices] CreateUomClassHandler handler,
        CancellationToken ct)
    {
        var response = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
    }

    // PUT /api/v1/master-data/uom-classes/{id}
    // The body carries the version from GET.
    [HttpPut("{id:guid}")]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureUpdate)]
    public async Task<IActionResult> Rename(
        Guid id,
        RenameUomClassRequest request,
        [FromServices] RenameUomClassHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/uom-classes/{id}/deactivate
    [HttpPost("{id:guid}/deactivate")]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureDeactivate)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        [FromServices] DeactivateUomClassHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/uom-classes/{id}/reactivate
    [HttpPost("{id:guid}/reactivate")]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureReactivate)]
    public async Task<IActionResult> Reactivate(
        Guid id,
        [FromServices] ReactivateUomClassHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/uom-classes/{id}/units
    [HttpPost("{id:guid}/units")]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureCreate)]
    public async Task<IActionResult> AddUnit(
        Guid id,
        AddUnitRequest request,
        [FromServices] AddUnitHandler handler,
        CancellationToken ct) =>
        CreatedPart(await handler.HandleAsync(id, request, ct));
}
