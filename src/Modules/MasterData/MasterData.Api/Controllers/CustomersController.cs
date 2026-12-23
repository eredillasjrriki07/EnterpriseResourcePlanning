using MasterData.Api.Authorization;
using MasterData.Application.BusinessPartners;
using MasterData.Contracts.Permissions;
using MasterData.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

// Read only: the business partners whose Customer role is enabled
public sealed class CustomersController : BaseApiController
{
    // GET /api/v1/master-data/customers
    [HttpGet]
    [HasPermission(MasterDataPermissions.CustomersView)]
    public async Task<IActionResult> Search(
        [FromQuery] PartnerSearchQuery query,
        [FromServices] SearchBusinessPartnersHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(query.ToRequest(RoleType.Customer), ct));
}
