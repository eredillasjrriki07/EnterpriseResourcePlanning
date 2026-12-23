using MasterData.Api.Authorization;
using MasterData.Application.Audit;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

public sealed class AuditHistoryController : BaseApiController
{
    // The name in the URL -> the subject in the audit log
    private static readonly Dictionary<string, string> Subjects = new(StringComparer.OrdinalIgnoreCase)
    {
        ["business-partners"] = AuditSubjects.BusinessPartner,
        ["partner-relationships"] = AuditSubjects.Relationship,
        ["items"] = AuditSubjects.Item,
        ["supplier-references"] = AuditSubjects.SupplierItemReference,
        ["item-categories"] = AuditSubjects.ItemCategory,
        ["category-attributes"] = AuditSubjects.AttributeDefinition,
        ["uom-classes"] = AuditSubjects.UomClass,
        ["units-of-measure"] = AuditSubjects.UnitOfMeasure,
        ["uom-conversions"] = AuditSubjects.UomConversion,
        ["attachments"] = AuditSubjects.Attachment,
        ["imports"] = AuditSubjects.ImportBatch
    };

    // GET /api/v1/master-data/audit-history?subjectType=&subjectId=&actorId=&action=&from=&to=&descending=&page=&size=
    [HttpGet]
    [HasPermission(MasterDataPermissions.AuditView)]
    public async Task<IActionResult> Search(
        [FromQuery] AuditHistoryQuery query,
        [FromServices] SearchAuditHistoryHandler handler,
        CancellationToken ct) =>
        Ok(await handler.HandleAsync(ToRequest(query, query.SubjectType, query.SubjectId), ct));

    // GET /api/v1/master-data/{resource}/{id}/audit-history   (one record, for example items/{id}/audit-history)
    // The leading "/" replaces the route of the controller.
    [HttpGet("/api/v1/master-data/{resource}/{id:guid}/audit-history")]
    [HasPermission(MasterDataPermissions.AuditView)]
    public async Task<IActionResult> GetForRecord(
        string resource,
        Guid id,
        [FromQuery] RecordHistoryQuery query,
        [FromServices] SearchAuditHistoryHandler handler,
        CancellationToken ct)
    {
        if (!Subjects.TryGetValue(resource, out var subjectType))
            return NotFoundProblem("master_data.resource_not_found", "This kind of record does not exist.");

        return Ok(await handler.HandleAsync(ToRequest(query, subjectType, id), ct));
    }

    private static SearchAuditHistoryRequest ToRequest(RecordHistoryQuery query, string? subjectType, Guid? subjectId) => new(
        subjectType, subjectId, query.ActorId, query.Action, query.From, query.To, query.Descending, query.Page, query.Size);
}
