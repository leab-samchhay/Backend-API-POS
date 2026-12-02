using Microsoft.EntityFrameworkCore;

namespace Inventory_Stock_and_POS.Helpers;

public static class QueryableExtensions
{
    public static async Task<PagedResult<T>> ToPageResultAsync<T>(
        this IQueryable<T> query,
        int pageNumber,
        int pageSize
    )
    {
        var totalRecords = await query.CountAsync();
        var data = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<T>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            Data = data,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
        };
    }
}