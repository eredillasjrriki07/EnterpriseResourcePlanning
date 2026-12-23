using MasterData.Api.Authorization;
using MasterData.Application.BusinessPartners;
using MasterData.Application.BusinessPartners.Roles;
using MasterData.Contracts.Permissions;
using MasterData.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

// A customer or supplier is a role of a business partner, never a record of its own (spec 7.3)
[Route("api/v1/master-data/business-partners/{partnerId:guid}")]
public sealed class PartnerRolesController : BaseApiController
{
    // POST /api/v1/master-data/business-partners/{partnerId}/customer-role
    [HttpPost("customer-role")]
    [HasPermission(MasterDataPermissions.CustomersCreate)]
    public async Task<IActionResult> AddCustomerRole(
        Guid partnerId,
        [FromServices] AddPartnerRoleHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, RoleType.Customer, ct);
        return NoContent();
    }

    // PUT /api/v1/master-data/business-partners/{partnerId}/customer-profile
    [HttpPut("customer-profile")]
    [HasPermission(MasterDataPermissions.CustomersUpdate)]
    public async Task<IActionResult> UpdateCustomerProfile(
        Guid partnerId,
        UpdateCustomerProfileRequest request,
        [FromServices] UpdateCustomerProfileHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, request, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/business-partners/{partnerId}/customer-role/deactivate
    [HttpPost("customer-role/deactivate")]
    [HasPermission(MasterDataPermissions.CustomersDeactivate)]
    public async Task<IActionResult> DeactivateCustomerRole(
        Guid partnerId,
        [FromServices] DisablePartnerRoleHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, RoleType.Customer, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/business-partners/{partnerId}/customer-role/reactivate
    [HttpPost("customer-role/reactivate")]
    [HasPermission(MasterDataPermissions.CustomersReactivate)]
    public async Task<IActionResult> ReactivateCustomerRole(
        Guid partnerId,
        [FromServices] EnablePartnerRoleHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, RoleType.Customer, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/business-partners/{partnerId}/supplier-role
    [HttpPost("supplier-role")]
    [HasPermission(MasterDataPermissions.SuppliersCreate)]
    public async Task<IActionResult> AddSupplierRole(
        Guid partnerId,
        [FromServices] AddPartnerRoleHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, RoleType.Supplier, ct);
        return NoContent();
    }

    // PUT /api/v1/master-data/business-partners/{partnerId}/supplier-profile
    [HttpPut("supplier-profile")]
    [HasPermission(MasterDataPermissions.SuppliersUpdate)]
    public async Task<IActionResult> UpdateSupplierProfile(
        Guid partnerId,
        UpdateSupplierProfileRequest request,
        [FromServices] UpdateSupplierProfileHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, request, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/business-partners/{partnerId}/supplier-role/deactivate
    [HttpPost("supplier-role/deactivate")]
    [HasPermission(MasterDataPermissions.SuppliersDeactivate)]
    public async Task<IActionResult> DeactivateSupplierRole(
        Guid partnerId,
        [FromServices] DisablePartnerRoleHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, RoleType.Supplier, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/business-partners/{partnerId}/supplier-role/reactivate
    [HttpPost("supplier-role/reactivate")]
    [HasPermission(MasterDataPermissions.SuppliersReactivate)]
    public async Task<IActionResult> ReactivateSupplierRole(
        Guid partnerId,
        [FromServices] EnablePartnerRoleHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, RoleType.Supplier, ct);
        return NoContent();
    }
}
