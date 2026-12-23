using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Application.Items;
using MasterData.Domain.Categories;
using MasterData.Domain.Items;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace MasterData.Infrastructure.Persistence.Queries;

public sealed class ItemQueries(MasterDataDbContext db) : IItemQueries
{
    public async Task<PagedResult<ItemListItem>> SearchAsync(ItemSearch search, CancellationToken ct)
    {
        var query = Filter(db.Items.AsNoTracking(), search);

        if (search.CategoryId is { } categoryId)
        {
            var branch = await GetBranchIdsAsync(categoryId, ct);
            query = query.Where(i => i.PrimaryCategoryId != null && branch.Contains(i.PrimaryCategoryId.Value));
        }

        return await Order(query, search)
            .ThenBy(i => i.Id)   // a stable order, so paging never repeats or skips a row
            .ToPageAsync(
                search.Page,
                i => new ItemListItem(
                    i.Id,
                    i.ItemCode.Value,
                    i.Name,
                    i.ItemType,
                    i.Status,
                    db.ItemCategories.Where(c => c.Id == i.PrimaryCategoryId).Select(c => c.Name).FirstOrDefault(),
                    db.UnitsOfMeasure.Where(u => u.Id == i.UnitProfile!.BaseUomId).Select(u => u.Code.Value).FirstOrDefault(),
                    i.IsSellable,
                    i.IsPurchasable,
                    i.IsStockTracked,
                    i.UpdatedAt),
                ct);
    }

    public async Task<ItemDetails?> GetAsync(Guid id, CancellationToken ct)
    {
        var row = await db.Items
            .AsNoTracking()
            .Include(i => i.Identifiers)
            .Include(i => i.AttributeValues)
            .Include(i => i.UomConversions)
            .AsSplitQuery()
            .Where(i => i.Id == id)
            .Select(i => new
            {
                Item = i,
                CategoryName = db.ItemCategories.Where(c => c.Id == i.PrimaryCategoryId).Select(c => c.Name).FirstOrDefault(),
                Version = EF.Property<uint>(i, "xmin")
            })
            .FirstOrDefaultAsync(ct);

        if (row is null)
            return null;

        var item = row.Item;
        var definitionIds = item.AttributeValues.Select(a => a.AttributeDefinitionId).ToList();

        var definitions = await db.AttributeDefinitions
            .AsNoTracking()
            .Where(a => definitionIds.Contains(a.Id))
            .Select(a => new { a.Id, a.Label, a.DataType })
            .ToDictionaryAsync(a => a.Id, ct);

        var suppliers = await db.SupplierItemReferences
            .AsNoTracking()
            .Where(r => r.ItemId == id)
            .Join(db.BusinessPartners, r => r.SupplierPartnerId, p => p.Id, (r, p) => new { Reference = r, p.DisplayName })
            .OrderByDescending(x => x.Reference.IsPreferred)
            .ThenBy(x => x.DisplayName)
            .ThenBy(x => x.Reference.Id)
            .Select(x => new SupplierReferenceDetails(
                x.Reference.Id,
                x.Reference.SupplierPartnerId,
                x.DisplayName,
                x.Reference.SupplierItemCode,
                x.Reference.SupplierDescription,
                x.Reference.IsPreferred,
                x.Reference.DefaultPurchaseUomId,
                x.Reference.LeadTimeDays,
                EF.Property<uint>(x.Reference, "xmin").ToString()))
            .ToListAsync(ct);

        return new ItemDetails(
            item.Id,
            item.ItemCode.Value,
            item.Name,
            item.Description,
            item.ItemType,
            item.Status,
            item.PrimaryCategoryId,
            row.CategoryName,
            item.IsSellable,
            item.IsPurchasable,
            item.IsStockTracked,
            item.UnitProfile is { } units
                ? new ItemUnitDetails(units.BaseUomId, units.SalesUomId, units.PurchaseUomId, units.AllowedUomIds.ToList())
                : null,
            item.UomConversions
                .OrderBy(c => c.Id)
                .Select(c => new ItemConversionDetails(c.Id, c.FromUomId, c.ToUomId, c.Numerator, c.Denominator, c.Label))
                .ToList(),
            item.Identifiers
                .OrderBy(i => i.Type)
                .ThenByDescending(i => i.IsPrimary)
                .ThenBy(i => i.Id)
                .Select(i => new ItemIdentifierDetails(i.Id, i.Type, i.Value, i.Scope, i.IsPrimary))
                .ToList(),
            item.AttributeValues
                .OrderBy(a => a.AttributeCode, StringComparer.Ordinal)
                .Select(a => new ItemAttributeDetails(
                    a.AttributeDefinitionId,
                    a.AttributeCode,
                    definitions[a.AttributeDefinitionId].Label,
                    definitions[a.AttributeDefinitionId].DataType,
                    ToText(a.Value)))
                .ToList(),
            suppliers,
            item.CreatedAt,
            item.CreatedBy,
            item.UpdatedAt,
            item.UpdatedBy,
            row.Version.ToString());
    }

    // ---------- Helpers ----------

    private static IQueryable<Item> Filter(IQueryable<Item> query, ItemSearch search)
    {
        if (search.Text is { } text)
        {
            var pattern = text.ToContainsPattern();

            query = query.Where(i =>
                EF.Functions.ILike(i.ItemCode.Value, pattern, "\\") ||
                EF.Functions.ILike(i.Name, pattern, "\\") ||
                EF.Functions.ILike(i.Description!, pattern, "\\") ||
                i.Identifiers.Any(x => EF.Functions.ILike(x.Value, pattern, "\\")));
        }

        if (search.Status is { } status)
            query = query.Where(i => i.Status == status);

        if (search.ItemType is { } itemType)
            query = query.Where(i => i.ItemType == itemType);

        if (search.UomId is { } uomId)
            query = query.Where(i => i.UnitProfile != null && i.UnitProfile.AllowedUomIds.Contains(uomId));

        if (search.IsSellable is { } sellable)
            query = query.Where(i => i.IsSellable == sellable);

        if (search.IsPurchasable is { } purchasable)
            query = query.Where(i => i.IsPurchasable == purchasable);

        if (search.IsStockTracked is { } stockTracked)
            query = query.Where(i => i.IsStockTracked == stockTracked);

        // PostgreSQL only accepts times in UTC, and the caller may send another offset
        if (search.UpdatedFrom?.ToUniversalTime() is { } from)
            query = query.Where(i => i.UpdatedAt >= from);

        if (search.UpdatedTo?.ToUniversalTime() is { } to)
            query = query.Where(i => i.UpdatedAt <= to);

        return query;
    }

    private static IOrderedQueryable<Item> Order(IQueryable<Item> query, ItemSearch search) => search.SortBy switch
    {
        ItemSortField.ItemCode => query.SortBy(i => i.ItemCode.Value, search.Descending),
        ItemSortField.UpdatedAt => query.SortBy(i => i.UpdatedAt, search.Descending),
        _ => query.SortBy(i => i.Name, search.Descending)
    };

    // The category and everything below it
    private async Task<List<Guid>> GetBranchIdsAsync(Guid categoryId, CancellationToken ct)
    {
        var links = await db.ItemCategories
            .AsNoTracking()
            .Where(c => c.ParentCategoryId != null)
            .Select(c => new { c.Id, ParentId = c.ParentCategoryId!.Value })
            .ToListAsync(ct);

        var children = links.ToLookup(c => c.ParentId, c => c.Id);
        var branch = new HashSet<Guid> { categoryId };
        var waiting = new Queue<Guid>([categoryId]);

        while (waiting.TryDequeue(out var current))
            foreach (var child in children[current].Where(branch.Add))
                waiting.Enqueue(child);

        return branch.ToList();
    }

    // The same formats that AttributeDefinition.Parse accepts, so a value can be sent back unchanged
    private static string ToText(AttributeValue value) =>
        value.Text ??
        value.LookupCode ??
        value.Number?.ToString(CultureInfo.InvariantCulture) ??
        value.Date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ??
        (value.Boolean == true ? "true" : "false");
}
