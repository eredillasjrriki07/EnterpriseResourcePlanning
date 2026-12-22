using ERP.SharedKernel.Time;
using Identity.Contracts;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.BusinessPartners;
using MasterData.Application.Common;
using MasterData.Application.Items;
using MasterData.Application.Options;
using MasterData.Contracts.Permissions;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Security.Cryptography;

namespace MasterData.Application.Exports;

// The same filters as the lists. Tax ids, contact details and attachments are never exported (spec 5.7).
public sealed class ExportHandler(
    IBusinessPartnerQueries partners,
    IItemQueries items,
    ICategoryQueries categories,
    IUomQueries units,
    IExportWriter writer,
    IOptions<ExportOptions> options,
    AuditTrail audit,
    ICurrentActor actor,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<ExportFile> ExportBusinessPartnersAsync(SearchBusinessPartnersRequest filter, CancellationToken ct)
    {
        actor.Require(MasterDataPermissions.BusinessPartnersExport);

        var result = await partners.SearchAsync(SearchBusinessPartnersHandler.ToSearch(filter, AllRows()), ct);
        EnsureNotTooMany(result.TotalCount);

        var table = new ExportTable(
            ["PartnerCode", "LegalName", "DisplayName", "PartyType", "Status", "Roles", "UpdatedAt"],
            result.Items.Select(p => Row(
                p.PartnerCode, p.LegalName, p.DisplayName, p.PartyType, p.Status, string.Join(";", p.EnabledRoles), p.UpdatedAt)).ToList());

        // The searched tax id must not end up in the audit log
        return await FinishAsync("business-partners", table, filter with { Identifier = filter.Identifier is null ? null : "***" }, ct);
    }

    public async Task<ExportFile> ExportItemsAsync(SearchItemsRequest filter, CancellationToken ct)
    {
        actor.Require(MasterDataPermissions.ItemsExport);

        var result = await items.SearchAsync(SearchItemsHandler.ToSearch(filter, AllRows()), ct);
        EnsureNotTooMany(result.TotalCount);

        var table = new ExportTable(
            ["ItemCode", "Name", "ItemType", "Status", "Category", "BaseUom", "IsSellable", "IsPurchasable", "IsStockTracked", "UpdatedAt"],
            result.Items.Select(i => Row(
                i.ItemCode, i.Name, i.ItemType, i.Status, i.CategoryName, i.BaseUomCode,
                i.IsSellable, i.IsPurchasable, i.IsStockTracked, i.UpdatedAt)).ToList());

        return await FinishAsync("items", table, filter, ct);
    }

    public async Task<ExportFile> ExportCategoriesAsync(CancellationToken ct)
    {
        actor.Require(MasterDataPermissions.ItemCategoriesExport);

        var all = await categories.GetAllAsync(includeInactive: true, ct);
        var codes = all.ToDictionary(c => c.Id, c => c.CategoryCode);

        var table = new ExportTable(
            ["CategoryCode", "Name", "ParentCategoryCode", "SortOrder", "Status"],
            all.Select(c => Row(
                c.CategoryCode, c.Name, c.ParentCategoryId is { } id ? codes.GetValueOrDefault(id) : null, c.SortOrder, c.Status)).ToList());

        return await FinishAsync("item-categories", table, null, ct);
    }

    public async Task<ExportFile> ExportUnitsAsync(CancellationToken ct)
    {
        actor.Require(MasterDataPermissions.UnitsOfMeasureExport);

        var classes = await units.GetClassesAsync(includeInactive: true, ct);

        var table = new ExportTable(
            ["ClassCode", "Dimension", "UnitCode", "Name", "Symbol", "ReferenceFactor", "DecimalPrecision", "IsReferenceUnit", "Status"],
            classes.SelectMany(c => c.Units.Select(u => Row(
                c.ClassCode, c.DimensionType, u.Code, u.Name, u.Symbol,
                u.ReferenceFactor, u.DecimalPrecision, u.IsReferenceUnit, u.Status))).ToList());

        return await FinishAsync("units-of-measure", table, null, ct);
    }

    // ---------- Helpers ----------

    private PageRequest AllRows() => new(1, options.Value.MaxRows);

    // Never cut a file off silently
    private void EnsureNotTooMany(int total)
    {
        if (total > options.Value.MaxRows)
            throw ValidationException.ForField(
                "filter", $"The export has {total} rows and the limit is {options.Value.MaxRows}. Use a narrower filter.");
    }

    private async Task<ExportFile> FinishAsync(string resource, ExportTable table, object? filter, CancellationToken ct)
    {
        var content = writer.Write(table);
        var fileName = $"{resource}-{clock.UtcNow:yyyyMMdd-HHmmss}.csv";

        audit.Record("MasterDataExported", AuditSubjects.Export, null, new
        {
            resource,
            fileName,
            filter,
            columns = table.Columns,
            rowCount = table.Rows.Count,
            checksum = Convert.ToHexStringLower(SHA256.HashData(content))
        });

        await uow.SaveChangesAsync(ct); // no export without a trace

        return new ExportFile(fileName, "text/csv", content);
    }

    private static IReadOnlyList<string?> Row(params object?[] values) => values
        .Select(value => value switch
        {
            null => null,
            DateTimeOffset date => date.ToString("O", CultureInfo.InvariantCulture),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString()
        })
        .ToList();
}
