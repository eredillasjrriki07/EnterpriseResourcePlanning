using MasterData.Api.Authorization;
using MasterData.Application.UnitsOfMeasure;
using MasterData.Application.UnitsOfMeasure.Units;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

// A unit belongs to a class: list and add units with /uom-classes
public sealed class UnitsOfMeasureController : BaseApiController
{
    // PUT /api/v1/master-data/units-of-measure/{id}
    // The body carries the version of the unit's class.
    [HttpPut("{id:guid}")]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureUpdate)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateUnitRequest request,
        [FromServices] UpdateUnitHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/units-of-measure/{id}/deactivate
    [HttpPost("{id:guid}/deactivate")]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureDeactivate)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        [FromServices] DeactivateUnitHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/units-of-measure/{id}/reactivate
    [HttpPost("{id:guid}/reactivate")]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureReactivate)]
    public async Task<IActionResult> Reactivate(
        Guid id,
        [FromServices] ReactivateUnitHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
