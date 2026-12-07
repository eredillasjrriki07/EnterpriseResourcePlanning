using Identity.Api.Authorization;
using Identity.Application.Roles;
using Identity.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Controllers;

public sealed class RolesController : BaseApiController
{
    // GET /api/v1/roles?text=&sortBy=&descending=&page=&size=
    [HttpGet]
    [HasPermission(IdentityPermissions.RolesView)]
    public async Task<IActionResult> Search(
        [FromQuery] RoleSearchQuery query,
        [FromServices] SearchRolesHandler handler,
        CancellationToken ct)
    {
        var request = new SearchRolesRequest(
            query.Text, query.SortBy, query.Descending, query.Page, query.Size);

        return Ok(await handler.HandleAsync(request, ct));
    }

    // GET /api/v1/roles/{id}   (includes the permissions and the version)
    [HttpGet("{id:guid}")]
    [HasPermission(IdentityPermissions.RolesView)]
    public async Task<IActionResult> Get(
        Guid id,
        [FromServices] GetRoleHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(id, ct));

    // POST /api/v1/roles
    [HttpPost]
    [HasPermission(IdentityPermissions.RolesManage)]
    public async Task<IActionResult> Create(
        CreateRoleRequest request,
        [FromServices] CreateRoleHandler handler,
        CancellationToken ct)
    {
        var response = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = response.RoleId }, response);
    }

    // PUT /api/v1/roles/{id}   (name and description. The body carries the version from GET.)
    [HttpPut("{id:guid}")]
    [HasPermission(IdentityPermissions.RolesManage)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateRoleRequest request,
        [FromServices] UpdateRoleHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // PUT /api/v1/roles/{id}/permissions   (replaces the whole permission set)
    [HttpPut("{id:guid}/permissions")]
    [HasPermission(IdentityPermissions.RolesManage)]
    public async Task<IActionResult> SetPermissions(
        Guid id,
        SetRolePermissionsRequest request,
        [FromServices] SetRolePermissionsHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // DELETE /api/v1/roles/{id}
    [HttpDelete("{id:guid}")]
    [HasPermission(IdentityPermissions.RolesManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        [FromServices] DeleteRoleHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}