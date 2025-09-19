using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Common.Pagination;

public static class Pagination
{
    public static IEnumerable<TSource> ToPaged<TSource>(this IEnumerable<TSource> source, int page, int pageSize, out int rowsCount)
    {
        rowsCount = source.Count();
        return source.Skip((page - 1) * pageSize).Take(pageSize).ToList();
    }

    public static IQueryable<TSource> ToPaged<TSource>(this IQueryable<TSource> source, int page, int pageSize, out int rowsCount)
    {
        rowsCount = source.Count();
        return source.Skip((page - 1) * pageSize).Take(pageSize);
    }

    public static async Task<(IQueryable<T> Query, long ItemsCount)> GenericPaginationAsync<T>(this IQueryable<T> query, RequestPagination pagination)
    {
        if (!System.Enum.IsDefined(typeof(PageItemsCount), pagination.PageItemsCount))
        {
            pagination.PageItemsCount = PageItemsCount.Five;
        }
        if (pagination.PageNumber < 1)
            pagination.PageNumber = 1;
        var take = (short)pagination.PageItemsCount;
        var itemsCount = await query.LongCountAsync();
        var pagesCount = (int)Math.Ceiling(
            (decimal)itemsCount / take
        );
        if (pagesCount <= 0)
            pagesCount = 1;
        if (pagination.PageNumber > pagesCount)
            pagination.PageNumber = pagesCount;
        var skip = (pagination.PageNumber - 1) * take;
        return (query.Skip(skip).Take(take), itemsCount);
    }
}