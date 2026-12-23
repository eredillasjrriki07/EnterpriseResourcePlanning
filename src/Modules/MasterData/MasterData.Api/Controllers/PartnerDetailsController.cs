using MasterData.Api.Authorization;
using MasterData.Application.BusinessPartners;
using MasterData.Application.BusinessPartners.Addresses;
using MasterData.Application.BusinessPartners.ContactPoints;
using MasterData.Application.BusinessPartners.Identifiers;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

// GET /business-partners/{id} returns all of these. The version in an update is the partner's version.
[Route("api/v1/master-data/business-partners/{partnerId:guid}")]
public sealed class PartnerDetailsController : BaseApiController
{
    // POST /api/v1/master-data/business-partners/{partnerId}/addresses
    [HttpPost("addresses")]
    [HasPermission(MasterDataPermissions.AddressesCreate)]
    public async Task<IActionResult> AddAddress(
        Guid partnerId,
        AddressInput request,
        [FromServices] AddAddressHandler handler,
        CancellationToken ct) =>
        CreatedPart(await handler.HandleAsync(partnerId, request, ct));

    // PUT /api/v1/master-data/business-partners/{partnerId}/addresses/{addressId}
    [HttpPut("addresses/{addressId:guid}")]
    [HasPermission(MasterDataPermissions.AddressesUpdate)]
    public async Task<IActionResult> UpdateAddress(
        Guid partnerId,
        Guid addressId,
        UpdateAddressRequest request,
        [FromServices] UpdateAddressHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, addressId, request, ct);
        return NoContent();
    }

    // DELETE /api/v1/master-data/business-partners/{partnerId}/addresses/{addressId}
    [HttpDelete("addresses/{addressId:guid}")]
    [HasPermission(MasterDataPermissions.AddressesDeactivate)]
    public async Task<IActionResult> RemoveAddress(
        Guid partnerId,
        Guid addressId,
        [FromServices] RemoveAddressHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, addressId, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/business-partners/{partnerId}/contacts
    [HttpPost("contacts")]
    [HasPermission(MasterDataPermissions.ContactsCreate)]
    public async Task<IActionResult> AddContactPoint(
        Guid partnerId,
        ContactPointInput request,
        [FromServices] AddContactPointHandler handler,
        CancellationToken ct) =>
        CreatedPart(await handler.HandleAsync(partnerId, request, ct));

    // PUT /api/v1/master-data/business-partners/{partnerId}/contacts/{contactId}
    [HttpPut("contacts/{contactId:guid}")]
    [HasPermission(MasterDataPermissions.ContactsUpdate)]
    public async Task<IActionResult> UpdateContactPoint(
        Guid partnerId,
        Guid contactId,
        UpdateContactPointRequest request,
        [FromServices] UpdateContactPointHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, contactId, request, ct);
        return NoContent();
    }

    // DELETE /api/v1/master-data/business-partners/{partnerId}/contacts/{contactId}
    [HttpDelete("contacts/{contactId:guid}")]
    [HasPermission(MasterDataPermissions.ContactsDeactivate)]
    public async Task<IActionResult> RemoveContactPoint(
        Guid partnerId,
        Guid contactId,
        [FromServices] RemoveContactPointHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, contactId, ct);
        return NoContent();
    }

    // POST /api/v1/master-data/business-partners/{partnerId}/identifiers
    [HttpPost("identifiers")]
    [HasPermission(MasterDataPermissions.BusinessPartnersUpdate)]
    public async Task<IActionResult> AddIdentifier(
        Guid partnerId,
        IdentifierInput request,
        [FromServices] AddIdentifierHandler handler,
        CancellationToken ct) =>
        CreatedPart(await handler.HandleAsync(partnerId, request, ct));

    // PUT /api/v1/master-data/business-partners/{partnerId}/identifiers/{identifierId}
    [HttpPut("identifiers/{identifierId:guid}")]
    [HasPermission(MasterDataPermissions.BusinessPartnersUpdate)]
    public async Task<IActionResult> UpdateIdentifier(
        Guid partnerId,
        Guid identifierId,
        UpdateIdentifierRequest request,
        [FromServices] UpdateIdentifierHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, identifierId, request, ct);
        return NoContent();
    }

    // DELETE /api/v1/master-data/business-partners/{partnerId}/identifiers/{identifierId}
    [HttpDelete("identifiers/{identifierId:guid}")]
    [HasPermission(MasterDataPermissions.BusinessPartnersUpdate)]
    public async Task<IActionResult> RemoveIdentifier(
        Guid partnerId,
        Guid identifierId,
        [FromServices] RemoveIdentifierHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(partnerId, identifierId, ct);
        return NoContent();
    }
}
