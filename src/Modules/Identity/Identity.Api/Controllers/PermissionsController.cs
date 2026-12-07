using Identity.Api.Authorization;
using Identity.Application.Permissions;
using Identity.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Controllers;

public sealed class PermissionsController : BaseApiController
{
    // GET /api/v1/permissions   (the permission catalog, for the role editor)
    [HttpGet]
    [HasPermission(IdentityPermissions.PermissionsView)]
    public async Task<IActionResult> Get(
        [FromServices] GetPermissionsHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(ct));
}