using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.Helpers.Extensions;

/// <summary>Provides asynchronous pagination for Entity Framework queries.</summary>
public static class PaginationExtensions
{
    /// <summary>Executes a query and returns the requested page with its total count.</summary>
    /// <typeparam name="T">The type of query results.</typeparam>
    /// <param name="query">The query to paginate.</param>
    /// <param name="pageNumber">The one-based page number to retrieve.</param>
    /// <param name="pageSize">The maximum number of items to retrieve.</param>
    /// <param name="cancellationToken">A token that can cancel the database operations.</param>
    /// <returns>The page of results and its pagination metadata.</returns>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageNumber);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

        var offset = ((long)pageNumber - 1) * pageSize;
        if (offset > int.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "The requested page exceeds the supported result offset.");
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((int)offset)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<T>(items, totalCount, pageNumber, pageSize);
    }
}
