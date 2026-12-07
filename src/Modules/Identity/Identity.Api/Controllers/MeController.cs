using Identity.Api.Authorization;
using Identity.Application.Me;
using Identity.Application.Sessions;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Controllers;

// Every action here needs a signed-in user (the fallback policy) and nothing more
public sealed class MeController : BaseApiController
{
    // GET /api/v1/me   (profile, roles, permissions, and the "must change password" flag)
    [HttpGet]
    [AllowWhenPasswordChangeRequired]
    public async Task<IActionResult> Get(
        [FromServices] GetMeHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(ct));

    // GET /api/v1/me/sessions
    [HttpGet("sessions")]
    public async Task<IActionResult> GetSessions(
        [FromServices] GetMySessionsHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(ct));

    // DELETE /api/v1/me/sessions/{id}
    [HttpDelete("sessions/{id:guid}")]
    public async Task<IActionResult> RevokeSession(
        Guid id,
        [FromServices] RevokeMySessionHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}