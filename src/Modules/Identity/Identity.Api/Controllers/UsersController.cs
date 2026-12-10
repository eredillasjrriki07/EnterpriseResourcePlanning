using Identity.Api.Authorization;
using Identity.Application.RoleAssignments;
using Identity.Application.Sessions;
using Identity.Application.Users;
using Identity.Contracts.Permissions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Controllers;

public sealed class UsersController : BaseApiController
{
    // GET /api/v1/users?text=&status=&roleId=&sortBy=&descending=&page=&size=
    [HttpGet]
    [HasPermission(IdentityPermissions.UsersView)]
    public async Task<IActionResult> Search(
        [FromQuery] UserSearchQuery query,
        [FromServices] SearchUsersHandler handler,
        CancellationToken ct)
    {
        var request = new SearchUsersRequest(
            query.Text, query.Status, query.RoleId, query.SortBy, query.Descending, query.Page, query.Size);

        return Ok(await handler.HandleAsync(request, ct));
    }

    // GET /api/v1/users/{id}   (includes the role assignments and the version)
    [HttpGet("{id:guid}")]
    [HasPermission(IdentityPermissions.UsersView)]
    public async Task<IActionResult> Get(
        Guid id,
        [FromServices] GetUserHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(id, ct));

    // POST /api/v1/users   (invites a user)
    [HttpPost]
    [HasPermission(IdentityPermissions.UsersInvite)]
    public async Task<IActionResult> Invite(
        InviteUserRequest request,
        [FromServices] InviteUserHandler handler,
        CancellationToken ct)
    {
        var response = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = response.UserId }, response);
    }

    // POST /api/v1/users/{id}/resend-invitation
    [HttpPost("{id:guid}/resend-invitation")]
    [HasPermission(IdentityPermissions.UsersInvite)]
    public async Task<IActionResult> ResendInvitation(
        Guid id,
        [FromServices] ResendInvitationHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    // PUT /api/v1/users/{id}   (display name. The body carries the version from GET.)
    [HttpPut("{id:guid}")]
    [HasPermission(IdentityPermissions.UsersEdit)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateUserRequest request,
        [FromServices] UpdateUserHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    // POST /api/v1/users/{id}/deactivate
    [HttpPost("{id:guid}/deactivate")]
    [HasPermission(IdentityPermissions.UsersDeactivate)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        [FromServices] DeactivateUserHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    // POST /api/v1/users/{id}/reactivate
    [HttpPost("{id:guid}/reactivate")]
    [HasPermission(IdentityPermissions.UsersDeactivate)]
    public async Task<IActionResult> Reactivate(
        Guid id,
        [FromServices] ReactivateUserHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    // POST /api/v1/users/{id}/unlock
    [HttpPost("{id:guid}/unlock")]
    [HasPermission(IdentityPermissions.UsersUnlock)]
    public async Task<IActionResult> Unlock(
        Guid id,
        [FromServices] UnlockUserHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    // POST /api/v1/users/{id}/role-assignments
    [HttpPost("{id:guid}/role-assignments")]
    [HasPermission(IdentityPermissions.RoleAssignmentsManage)]
    public async Task<IActionResult> AssignRole(
        Guid id,
        AssignRoleRequest request,
        [FromServices] AssignRoleHandler handler,
        CancellationToken ct)
    {
        var assignmentId = await handler.HandleAsync(id, request, ct);
        return StatusCode(StatusCodes.Status201Created, new { assignmentId });
    }

    // DELETE /api/v1/users/{id}/role-assignments/{assignmentId}
    [HttpDelete("{id:guid}/role-assignments/{assignmentId:guid}")]
    [HasPermission(IdentityPermissions.RoleAssignmentsManage)]
    public async Task<IActionResult> RevokeAssignment(
        Guid id,
        Guid assignmentId,
        [FromServices] RevokeRoleAssignmentHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, assignmentId, ct);
        return NoContent();
    }

    // GET /api/v1/users/{id}/sessions   (the active sessions of another user)
    [HttpGet("{id:guid}/sessions")]
    [HasPermission(IdentityPermissions.SessionsRevoke)]
    public async Task<IActionResult> GetSessions(
        Guid id,
        [FromServices] GetUserSessionsHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(id, ct));

    // DELETE /api/v1/users/{id}/sessions   (forces the user to sign in again, on every device)
    [HttpDelete("{id:guid}/sessions")]
    [HasPermission(IdentityPermissions.SessionsRevoke)]
    public async Task<IActionResult> RevokeSessions(
        Guid id,
        [FromServices] RevokeUserSessionsHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    // DELETE /api/v1/users/{id}/sessions/{sessionId}   (signs out one device)
    [HttpDelete("{id:guid}/sessions/{sessionId:guid}")]
    [HasPermission(IdentityPermissions.SessionsRevoke)]
    public async Task<IActionResult> RevokeSession(
        Guid id,
        Guid sessionId,
        [FromServices] RevokeUserSessionByIdHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, sessionId, ct);
        return NoContent();
    }
}