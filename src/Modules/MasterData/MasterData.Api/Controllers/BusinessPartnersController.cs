using MasterData.Api.Authorization;
using MasterData.Application.BusinessPartners;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

public sealed class BusinessPartnersController : BaseApiController
{
    // GET /api/v1/master-data/business-partners
    [HttpGet]
    [HasPermission(MasterDataPermissions.BusinessPartnersView)]
    public async Task<IActionResult> Search(
        [FromQuery] BusinessPartnerSearchQuery query,
        [FromServices] SearchBusinessPartnersHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(query.ToRequest(), ct));

    // GET /api/v1/master-data/business-partners/{id}
    // Parts the caller has no permission for are left out. Includes the version.
    [HttpGet("{id:guid}")]
    [HasPermission(MasterDataPermissions.BusinessPartnersView)]
    public async Task<IActionResult> Get(
        Guid id,
        [FromServices] GetBusinessPartnerHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(id, ct));

    // POST /api/v1/master-data/business-partners
    [HttpPost]
    [HasPermission(MasterDataPermissions.BusinessPartnersCreate)]
    public async Task<IActionResult> Create(
        CreateBusinessPartnerRequest request,
        [FromServices] CreateBusinessPartnerHandler handler,
        CancellationToken ct)
    {
        var response = await handler.HandleAsync(request, ct);

        // Possible duplicates were found, so nothing was saved: show them, then send a reason or give up
        if (response.PartnerId is null)
            return Ok(response);

        return CreatedAtAction(nameof(Get), new { id = response.PartnerId }, response);
    }

    // PUT /api/v1/master-data/business-partners/{id}
    // The body carries the version from GET.
    [HttpPut("{id:guid}")]
    [HasPermission(MasterDataPermissions.BusinessPartnersUpdate)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateBusinessPartnerRequest request,
        [FromServices] UpdateBusinessPartnerHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/business-partners/{id}/deactivate
    [HttpPost("{id:guid}/deactivate")]
    [HasPermission(MasterDataPermissions.BusinessPartnersDeactivate)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        [FromServices] DeactivateBusinessPartnerHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/business-partners/{id}/reactivate
    [HttpPost("{id:guid}/reactivate")]
    [HasPermission(MasterDataPermissions.BusinessPartnersReactivate)]
    public async Task<IActionResult> Reactivate(
        Guid id,
        [FromServices] ReactivateBusinessPartnerHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
