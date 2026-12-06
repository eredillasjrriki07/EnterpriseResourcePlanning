using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Application.Roles;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Queries;

public sealed class RoleQueries(IdentityDbContext db) : IRoleQueries
{
    public async Task<PagedResult<RoleListItem>> SearchAsync(RoleSearch search, CancellationToken ct)
    {
        var obsolete = await LoadObsoleteCodesAsync(ct);

        var query = db.Roles.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search.Text))
        {
            var pattern = $"%{EscapeLike(search.Text)}%";

            query = query.Where(r =>
                EF.Functions.ILike(r.Name, pattern, "\\") ||
                EF.Functions.ILike(r.Description, pattern, "\\"));
        }

        var totalCount = await query.CountAsync(ct);

        // Obsolete codes are not counted, to match what the role details show
        var ordered = search.SortBy switch
        {
            RoleSortField.PermissionCount => search.Descending
                ? query.OrderByDescending(r => r.Permissions.Count(p => !obsolete.Contains(p.Value)))
                : query.OrderBy(r => r.Permissions.Count(p => !obsolete.Contains(p.Value))),
            _ => search.Descending
                ? query.OrderByDescending(r => r.Name)
                : query.OrderBy(r => r.Name)
        };

        var items = await ordered
            .ThenBy(r => r.Id)
            .Skip(search.Page.Skip)
            .Take(search.Page.Size)
            .Select(r => new RoleListItem(
                r.Id,
                r.Name,
                r.Description,
                r.IsSystem,
                r.Permissions.Count(p => !obsolete.Contains(p.Value))))
            .ToListAsync(ct);

        return new PagedResult<RoleListItem>(items, search.Page.Page, search.Page.Size, totalCount);
    }

    public async Task<RoleDetails?> GetAsync(Guid id, CancellationToken ct)
    {
        var role = await db.Roles
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new
            {
                r.Id,
                r.Name,
                r.Description,
                r.IsSystem,
                Version = EF.Property<uint>(r, "xmin")   // sent back in PUT /roles/{id} and PUT /roles/{id}/permissions
            })
            .FirstOrDefaultAsync(ct);

        if (role is null)
            return null;

        var codes = await db.Roles
            .AsNoTracking()
            .Where(r => r.Id == id)
            .SelectMany(r => r.Permissions)
            .Select(p => p.Value)
            .ToListAsync(ct);

        // A role can still hold a code that a module has removed. It is left out here, so the role
        // editor never shows it and saving the role drops it.
        var obsolete = await LoadObsoleteCodesAsync(ct);

        var permissions = codes
            .Except(obsolete)
            .OrderBy(code => code, StringComparer.Ordinal)
            .ToList();

        return new RoleDetails(
            role.Id,
            role.Name,
            role.Description,
            role.IsSystem,
            permissions,
            role.Version.ToString()
        );
    }

    private Task<List<string>> LoadObsoleteCodesAsync(CancellationToken ct) =>
        db.Permissions
            .AsNoTracking()
            .Where(p => p.IsObsolete)
            .Select(p => p.Code)
            .ToListAsync(ct);

    private static string EscapeLike(string text) =>
        text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}