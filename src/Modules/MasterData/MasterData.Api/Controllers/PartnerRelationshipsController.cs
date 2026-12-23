using MasterData.Api.Authorization;
using MasterData.Application.BusinessPartners;
using MasterData.Application.BusinessPartners.Relationships;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

// A relationship belongs to two partners, so it is not nested under one of them
public sealed class PartnerRelationshipsController : BaseApiController
{
    // POST /api/v1/master-data/partner-relationships
    [HttpPost]
    [HasPermission(MasterDataPermissions.BusinessPartnersUpdate)]
    public async Task<IActionResult> Create(
        CreateRelationshipRequest request,
        [FromServices] CreateRelationshipHandler handler,
        CancellationToken ct) =>
        CreatedPart(await handler.HandleAsync(request, ct));

    // PUT /api/v1/master-data/partner-relationships/{id}/validity
    // The body carries the relationship's own version.
    [HttpPut("{id:guid}/validity")]
    [HasPermission(MasterDataPermissions.BusinessPartnersUpdate)]
    public async Task<IActionResult> ChangeValidity(
        Guid id,
        ChangeRelationshipValidityRequest request,
        [FromServices] ChangeRelationshipValidityHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // DELETE /api/v1/master-data/partner-relationships/{id}
    [HttpDelete("{id:guid}")]
    [HasPermission(MasterDataPermissions.BusinessPartnersUpdate)]
    public async Task<IActionResult> Remove(
        Guid id,
        [FromServices] RemoveRelationshipHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
