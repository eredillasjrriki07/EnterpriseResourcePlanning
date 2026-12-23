using MasterData.Api.Authorization;
using MasterData.Application.Exports;
using MasterData.Contracts.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Controllers;

// CSV files with the same filters as the lists (page and size are ignored). Every export is audited.
public sealed class ExportsController : BaseApiController
{
    // GET /api/v1/master-data/exports/business-partners
    [HttpGet("business-partners")]
    [HasPermission(MasterDataPermissions.BusinessPartnersExport)]
    public async Task<IActionResult> BusinessPartners(
        [FromQuery] BusinessPartnerSearchQuery query,
        [FromServices] ExportHandler handler,
        CancellationToken ct) =>
        Download(await handler.ExportBusinessPartnersAsync(query.ToRequest(), ct));

    // GET /api/v1/master-data/exports/items
    [HttpGet("items")]
    [HasPermission(MasterDataPermissions.ItemsExport)]
    public async Task<IActionResult> Items(
        [FromQuery] ItemSearchQuery query,
        [FromServices] ExportHandler handler,
        CancellationToken ct) =>
        Download(await handler.ExportItemsAsync(query.ToRequest(), ct));

    // GET /api/v1/master-data/exports/item-categories
    [HttpGet("item-categories")]
    [HasPermission(MasterDataPermissions.ItemCategoriesExport)]
    public async Task<IActionResult> ItemCategories(
        [FromServices] ExportHandler handler,
        CancellationToken ct) =>
        Download(await handler.ExportCategoriesAsync(ct));

    // GET /api/v1/master-data/exports/units-of-measure
    [HttpGet("units-of-measure")]
    [HasPermission(MasterDataPermissions.UnitsOfMeasureExport)]
    public async Task<IActionResult> UnitsOfMeasure(
        [FromServices] ExportHandler handler,
        CancellationToken ct) =>
        Download(await handler.ExportUnitsAsync(ct));
}
