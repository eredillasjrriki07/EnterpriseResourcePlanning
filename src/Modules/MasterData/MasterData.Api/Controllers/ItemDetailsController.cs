using MasterData.Api.Authorization;
using MasterData.Application.Items;
using MasterData.Application.Items.Attributes;
using MasterData.Application.Items.Identifiers;
using MasterData.Application.Items.SupplierReferences;
using MasterData.Application.Items.Units;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

// GET /items/{id} returns all of these
[Route("api/v1/master-data/items/{itemId:guid}")]
public sealed class ItemDetailsController : BaseApiController
{
    // PUT /api/v1/master-data/items/{itemId}/attributes
    [HttpPut("attributes")]
    [HasPermission(MasterDataPermissions.ItemsUpdate)]
    public async Task<IActionResult> SetAttributes(
        Guid itemId,
        SetItemAttributesRequest request,
        [FromServices] SetItemAttributesHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(itemId, request, ct);
        return NoContent();
    }

    // PUT /api/v1/master-data/items/{itemId}/unit-profile
    [HttpPut("unit-profile")]
    [HasPermission(MasterDataPermissions.ItemsUpdate)]
    public async Task<IActionResult> SetUnitProfile(
        Guid itemId,
        SetUnitProfileRequest request,
        [FromServices] SetUnitProfileHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(itemId, request, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/items/{itemId}/conversions
    // Packaging, for example 1 box = 12 pieces.
    [HttpPost("conversions")]
    [HasPermission(MasterDataPermissions.ItemsUpdate)]
    public async Task<IActionResult> AddConversion(
        Guid itemId,
        ItemConversionInput request,
        [FromServices] AddItemConversionHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(itemId, request, ct);
        return NoContent();
    }

    // DELETE /api/v1/master-data/items/{itemId}/conversions/{conversionId}
    [HttpDelete("conversions/{conversionId:guid}")]
    [HasPermission(MasterDataPermissions.ItemsUpdate)]
    public async Task<IActionResult> RemoveConversion(
        Guid itemId,
        Guid conversionId,
        [FromServices] RemoveItemConversionHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(itemId, conversionId, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/items/{itemId}/identifiers
    [HttpPost("identifiers")]
    [HasPermission(MasterDataPermissions.ItemsUpdate)]
    public async Task<IActionResult> AddIdentifier(
        Guid itemId,
        ItemIdentifierInput request,
        [FromServices] AddItemIdentifierHandler handler,
        CancellationToken ct) =>
        CreatedPart(await handler.HandleAsync(itemId, request, ct));

    // DELETE /api/v1/master-data/items/{itemId}/identifiers/{identifierId}
    [HttpDelete("identifiers/{identifierId:guid}")]
    [HasPermission(MasterDataPermissions.ItemsUpdate)]
    public async Task<IActionResult> RemoveIdentifier(
        Guid itemId,
        Guid identifierId,
        [FromServices] RemoveItemIdentifierHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(itemId, identifierId, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/items/{itemId}/supplier-references
    [HttpPost("supplier-references")]
    [HasPermission(MasterDataPermissions.SuppliersUpdate)]
    public async Task<IActionResult> AddSupplierReference(
        Guid itemId,
        CreateSupplierReferenceRequest request,
        [FromServices] CreateSupplierReferenceHandler handler,
        CancellationToken ct) =>
        CreatedPart(await handler.HandleAsync(itemId, request, ct));

    // PUT /api/v1/master-data/items/{itemId}/supplier-references/{referenceId}
    // The body carries the reference's own version.
    [HttpPut("supplier-references/{referenceId:guid}")]
    [HasPermission(MasterDataPermissions.SuppliersUpdate)]
    public async Task<IActionResult> UpdateSupplierReference(
        Guid itemId,
        Guid referenceId,
        UpdateSupplierReferenceRequest request,
        [FromServices] UpdateSupplierReferenceHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(itemId, referenceId, request, ct);
        return NoContent();
    }

    // DELETE /api/v1/master-data/items/{itemId}/supplier-references/{referenceId}
    [HttpDelete("supplier-references/{referenceId:guid}")]
    [HasPermission(MasterDataPermissions.SuppliersUpdate)]
    public async Task<IActionResult> RemoveSupplierReference(
        Guid itemId,
        Guid referenceId,
        [FromServices] RemoveSupplierReferenceHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(itemId, referenceId, ct);
        return NoContent();
    }
}
