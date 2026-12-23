using MasterData.Application.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MasterData.Infrastructure.Persistence.Queries;

internal static class QueryExtensions
{
    // For EF.Functions.ILike(column, pattern, "\\")
    public static string ToContainsPattern(this string text) => $"%{EscapeLike(text)}%";

    // % and _ are wildcards in LIKE, so a search for "50%" must not match everything
    public static string EscapeLike(string text) =>
        text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    public static IOrderedQueryable<T> SortBy<T, TKey>(
        this IQueryable<T> query, Expression<Func<T, TKey>> key, bool descending) =>
        descending ? query.OrderByDescending(key) : query.OrderBy(key);

    // Counts before the paging, then reads one page. The query must already be sorted.
    public static async Task<PagedResult<TResult>> ToPageAsync<T, TResult>(
        this IOrderedQueryable<T> query, PageRequest page, Expression<Func<T, TResult>> select, CancellationToken ct)
    {
        var totalCount = await query.CountAsync(ct);
        var items = await query.Skip(page.Skip).Take(page.Size).Select(select).ToListAsync(ct);

        return new PagedResult<TResult>(items, page.Page, page.Size, totalCount);
    }
}
