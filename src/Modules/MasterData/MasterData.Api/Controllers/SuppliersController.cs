using MasterData.Api.Authorization;
using MasterData.Application.BusinessPartners;
using MasterData.Contracts.Permissions;
using MasterData.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

// Read only: the business partners whose Supplier role is enabled
public sealed class SuppliersController : BaseApiController
{
    // GET /api/v1/master-data/suppliers
    [HttpGet]
    [HasPermission(MasterDataPermissions.SuppliersView)]
    public async Task<IActionResult> Search(
        [FromQuery] PartnerSearchQuery query,
        [FromServices] SearchBusinessPartnersHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(query.ToRequest(RoleType.Supplier), ct));
}
