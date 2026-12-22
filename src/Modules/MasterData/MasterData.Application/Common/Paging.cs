using MasterData.Application.Options;

namespace MasterData.Application.Common;

public sealed record PageRequest(int Page, int Size)
{
    public int Skip => (Page - 1) * Size;

    public static PageRequest Create(int? page, int? size, PagingOptions options)
    {
        if (page is < 1)
            throw ValidationException.ForField("page", "Page must be 1 or greater.");

        if (size is < 1 || size > options.MaxPageSize)
            throw ValidationException.ForField("size", $"Size must be between 1 and {options.MaxPageSize}.");

        return new PageRequest(page ?? 1, size ?? options.DefaultPageSize);
    }
}

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int Size, int TotalCount);
