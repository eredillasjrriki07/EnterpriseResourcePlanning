using Identity.Api.Authorization;
using Identity.Application.Audit;
using Identity.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Controllers;

public sealed class AuditLogsController : BaseApiController
{
    // GET /api/v1/audit-logs?text=&actorId=&subjectId=&action=&outcome=&from=&to=&descending=&page=&size=
    // Dates are ISO 8601, for example from=2026-12-01T00:00:00Z
    [HttpGet]
    [HasPermission(IdentityPermissions.AuditView)]
    public async Task<IActionResult> Search(
        [FromQuery] AuditSearchQuery query,
        [FromServices] SearchAuditLogsHandler handler,
        CancellationToken ct)
    {
        var request = new SearchAuditLogsRequest(
            query.ActorId, query.SubjectId, query.Action, query.Outcome, query.Text,
            query.From, query.To, query.Descending, query.Page, query.Size);

        return Ok(await handler.HandleAsync(request, ct));
    }
}