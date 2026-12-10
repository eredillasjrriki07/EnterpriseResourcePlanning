using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Application.Users;
using Identity.Contracts;
using Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Identity.Infrastructure.Persistence.Queries;

public sealed class UserReadService(IdentityDbContext db, IClock clock) : IUserDirectory, IUserQueries
{
    // ---------- IUserDirectory (other modules) ----------
    // Both interfaces have a GetAsync(Guid, CancellationToken) with different return types,
    // so each one is implemented explicitly. Callers use the interface, so this is invisible to them.

    async Task<UserSummary?> IUserDirectory.GetAsync(Guid userId, CancellationToken ct)
    {
        var row = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.Id, u.DisplayName, u.Status })
            .FirstOrDefaultAsync(ct);

        return row is null
            ? null
            : new UserSummary(row.Id, row.DisplayName, ToDirectoryStatus(row.Status));
    }

    public async Task<IReadOnlyDictionary<Guid, UserSummary>> GetManyAsync(
        IEnumerable<Guid> userIds, CancellationToken ct)
    {
        var ids = userIds.Distinct().ToList();

        if (ids.Count == 0)
            return new Dictionary<Guid, UserSummary>();

        var rows = await db.Users
            .AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .Select(u => new { u.Id, u.DisplayName, u.Status })
            .ToListAsync(ct);

        return rows.ToDictionary(
            row => row.Id,
            row => new UserSummary(row.Id, row.DisplayName, ToDirectoryStatus(row.Status)));
    }

    // ---------- IUserQueries (Identity's own API) ----------

    public async Task<PagedResult<UserListItem>> SearchAsync(UserSearch search, CancellationToken ct)
    {
        var query = db.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search.Text))
        {
            var pattern = $"%{EscapeLike(search.Text)}%";

            query = query.Where(u =>
                EF.Functions.ILike(u.DisplayName, pattern, "\\") ||
                EF.Functions.ILike(u.Email.Value, pattern, "\\"));
        }

        if (search.Status is { } status)
            query = query.Where(u => u.Status == status);

        if (search.RoleId is { } roleId)
            query = query.Where(u => u.RoleAssignments.Any(a => a.RoleId == roleId));

        var totalCount = await query.CountAsync(ct);

        var rows = await Order(query, search)
            .ThenBy(u => u.Id)   // a stable order, so paging never repeats or skips a row
            .Skip(search.Page.Skip)
            .Take(search.Page.Size)
            .Select(u => new
            {
                u.Id,
                Email = u.Email.Value,
                u.DisplayName,
                u.Status,
                u.LastLoginAt,
                // The lockout end is kept in the credentials, in its own table
                LockoutEnd = db.Credentials
                    .Where(c => c.Id == u.Id)
                    .Select(c => c.LockoutEnd)
                    .FirstOrDefault()
            })
            .ToListAsync(ct);

        // One more query for the roles of everyone on this page
        var roleNames = await LoadRoleNamesAsync(rows.Select(row => row.Id).ToList(), ct);
        var now = clock.UtcNow;

        var items = rows
            .Select(row => new UserListItem(
                row.Id,
                row.Email,
                row.DisplayName,
                row.Status,
                row.LastLoginAt,
                roleNames.GetValueOrDefault(row.Id) ?? [],
                ActiveLock(row.LockoutEnd, now)))
            .ToList();

        return new PagedResult<UserListItem>(items, search.Page.Page, search.Page.Size, totalCount);
    }

    async Task<UserDetails?> IUserQueries.GetAsync(Guid id, CancellationToken ct)
    {
        var user = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new
            {
                u.Id,
                Email = u.Email.Value,
                u.DisplayName,
                u.Status,
                u.MustChangePassword,
                u.CreatedAt,
                u.LastLoginAt,
                LockoutEnd = db.Credentials
                    .Where(c => c.Id == u.Id)
                    .Select(c => c.LockoutEnd)
                    .FirstOrDefault(),
                Version = EF.Property<uint>(u, "xmin")   // PostgreSQL's row version, sent back in PUT /users/{id}
            })
            .FirstOrDefaultAsync(ct);

        if (user is null)
            return null;

        var rows = await db.Set<RoleAssignment>()
            .AsNoTracking()
            .Where(a => EF.Property<Guid>(a, "UserId") == id)
            .Join(db.Roles, a => a.RoleId, r => r.Id,
                (a, r) => new { AssignmentId = a.Id, a.RoleId, RoleName = r.Name, a.Scope })
            .OrderBy(x => x.RoleName)
            .ToListAsync(ct);

        var assignments = rows
            .Select(x => new RoleAssignmentView(x.AssignmentId, x.RoleId, x.RoleName, x.Scope.Type, x.Scope.Id))
            .ToList();

        return new UserDetails(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Status,
            user.MustChangePassword,
            user.CreatedAt,
            user.LastLoginAt,
            ActiveLock(user.LockoutEnd, clock.UtcNow),
            assignments,
            user.Version.ToString());
    }

    // ---------- Helpers ----------

    // role names by user id, for a list of users
    private async Task<Dictionary<Guid, IReadOnlyList<string>>> LoadRoleNamesAsync(
        List<Guid> userIds, CancellationToken ct)
    {
        if (userIds.Count == 0)
            return [];

        var rows = await db.Set<RoleAssignment>()
            .AsNoTracking()
            .Where(a => userIds.Contains(EF.Property<Guid>(a, "UserId")))
            .Join(db.Roles, a => a.RoleId, r => r.Id,
                (a, r) => new { UserId = EF.Property<Guid>(a, "UserId"), RoleName = r.Name })
            .ToListAsync(ct);

        return rows
            .GroupBy(row => row.UserId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<string>)group
                    .Select(row => row.RoleName)
                    .Distinct()
                    .Order()
                    .ToList());
    }

    // A lockout time in the past means the account is not locked any more
    private static DateTimeOffset? ActiveLock(DateTimeOffset? lockoutEnd, DateTimeOffset now) =>
        lockoutEnd is { } end && end > now ? end : null;

    // The sort field is an enum (checked earlier), so no text from the client ever reaches the query
    private static IOrderedQueryable<User> Order(IQueryable<User> query, UserSearch search) =>
        search.SortBy switch
        {
            UserSortField.Email => Sort(query, u => u.Email.Value, search.Descending),
            UserSortField.Status => Sort(query, u => u.Status, search.Descending),
            UserSortField.CreatedAt => Sort(query, u => u.CreatedAt, search.Descending),
            UserSortField.LastLoginAt => Sort(query, u => u.LastLoginAt, search.Descending),
            _ => Sort(query, u => u.DisplayName, search.Descending)
        };

    private static IOrderedQueryable<User> Sort<TKey>(
        IQueryable<User> query, Expression<Func<User, TKey>> key, bool descending) =>
        descending ? query.OrderByDescending(key) : query.OrderBy(key);

    // % and _ are wildcards in LIKE, so a search for "50%" must not match everything
    private static string EscapeLike(string text) =>
        text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    private static UserDirectoryStatus ToDirectoryStatus(UserStatus status) => status switch
    {
        UserStatus.Invited => UserDirectoryStatus.Invited,
        UserStatus.Active => UserDirectoryStatus.Active,
        _ => UserDirectoryStatus.Deactivated   // also covers statuses that later phases add
    };
}