using DotnetVX.Api.Core.Common;
using Microsoft.EntityFrameworkCore;

namespace DotnetVX.Api.Infrastructure.Data;

/// <summary>
/// Composition helper replacing generic BaseRepository inheritance.
/// </summary>
public static class PaginationExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PageQuery pageQuery,
        CancellationToken ct = default)
    {
        var page = pageQuery.NormalizedPage;
        var pageSize = pageQuery.NormalizedPageSize;
        var total = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<T>(items, total, page, pageSize);
    }
}
