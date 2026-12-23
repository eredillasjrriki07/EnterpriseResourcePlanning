using MasterData.Api.Authorization;
using MasterData.Application.UnitsOfMeasure;
using MasterData.Application.UnitsOfMeasure.Conversions;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

public sealed class UomConversionsController : BaseApiController
{
    // GET /api/v1/master-data/uom-conversions
    // effectiveOn is a date, for example 2026-12-31.
    [HttpGet]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureView)]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? uomId,
        [FromQuery] DateOnly? effectiveOn,
        [FromServices] GetConversionsHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(uomId, effectiveOn, ct));

    // POST /api/v1/master-data/uom-conversions
    [HttpPost]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureCreate)]
    public async Task<IActionResult> Create(
        CreateConversionRequest request,
        [FromServices] CreateConversionHandler handler,
        CancellationToken ct) =>
        CreatedPart(await handler.HandleAsync(request, ct));

    // POST /api/v1/master-data/uom-conversions/{id}/retire
    // Ends the conversion and, if the body has one, starts its replacement the next day.
    [HttpPost("{id:guid}/retire")]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureUpdate)]
    public async Task<IActionResult> Retire(
        Guid id,
        RetireConversionRequest request,
        [FromServices] RetireConversionHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(id, request, ct));
}
