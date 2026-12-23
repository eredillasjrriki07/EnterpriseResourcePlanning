using MasterData.Application.Abstractions;
using MasterData.Application.Categories;
using MasterData.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Queries;

public sealed class CategoryQueries(MasterDataDbContext db) : ICategoryQueries
{
    public async Task<IReadOnlyList<CategoryListItem>> GetAllAsync(bool includeInactive, CancellationToken ct) =>
        await db.ItemCategories
            .AsNoTracking()
            .Where(c => includeInactive || c.Status == ActiveStatus.Active)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Select(c => new CategoryListItem(
                c.Id, c.CategoryCode.Value, c.Name, c.ParentCategoryId, c.SortOrder, c.Status))
            .ToListAsync(ct);

    public Task<CategoryDetails?> GetAsync(Guid id, CancellationToken ct) =>
        db.ItemCategories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDetails(
                c.Id,
                c.CategoryCode.Value,
                c.Name,
                c.Description,
                c.ParentCategoryId,
                c.SortOrder,
                c.Status,
                db.Items.Count(i => i.PrimaryCategoryId == c.Id && i.Status == ItemStatus.Active),
                EF.Property<uint>(c, "xmin").ToString()))
            .FirstOrDefaultAsync(ct);

    public Task<Guid?> FindIdByCodeAsync(string code, CancellationToken ct)
    {
        var normalized = code.Trim().ToUpperInvariant();

        return db.ItemCategories
            .AsNoTracking()
            .Where(c => c.CategoryCode.Value == normalized)
            .Select(c => (Guid?)c.Id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<AttributeDetails>> GetAttributesAsync(bool includeInactive, CancellationToken ct)
    {
        var rows = await db.AttributeDefinitions
            .AsNoTracking()
            .Include(a => a.AllowedValues)
            .Where(a => includeInactive || a.Status == ActiveStatus.Active)
            .OrderBy(a => a.Label)
            .ThenBy(a => a.Id)
            .Select(a => new { Attribute = a, Version = EF.Property<uint>(a, "xmin") })
            .ToListAsync(ct);

        return rows
            .Select(row => new AttributeDetails(
                row.Attribute.Id,
                row.Attribute.Code,
                row.Attribute.Label,
                row.Attribute.DataType,
                row.Attribute.IsRequired,
                row.Attribute.Status,
                row.Attribute.ApplicableCategoryIds.ToList(),
                row.Attribute.AllowedValues
                    .OrderBy(v => v.SortOrder)
                    .ThenBy(v => v.Label, StringComparer.OrdinalIgnoreCase)
                    .Select(v => new AllowedValueDetails(v.Code, v.Label, v.SortOrder, v.IsActive))
                    .ToList(),
                row.Version.ToString()))
            .ToList();
    }
}
