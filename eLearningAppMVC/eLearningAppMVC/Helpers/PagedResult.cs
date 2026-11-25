namespace eLearningAppMVC.Helpers;

/// <summary>Contains one page of items and the metadata needed to navigate the result set.</summary>
/// <typeparam name="T">The type of paged items.</typeparam>
public sealed class PagedResult<T>
{
    /// <summary>Initializes a page result with items and pagination metadata.</summary>
    /// <param name="items">The items on the current page.</param>
    /// <param name="totalCount">The total number of matching items.</param>
    /// <param name="pageNumber">The one-based current page number.</param>
    /// <param name="pageSize">The maximum number of items on a page.</param>
    public PagedResult(IReadOnlyList<T> items, int totalCount, int pageNumber, int pageSize)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegative(totalCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageNumber);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }

    /// <summary>Gets the items on the current page.</summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>Gets the total number of items matching the query.</summary>
    public int TotalCount { get; }

    /// <summary>Gets the one-based current page number.</summary>
    public int PageNumber { get; }

    /// <summary>Gets the maximum number of items on each page.</summary>
    public int PageSize { get; }

    /// <summary>Gets the number of pages required to contain all matching items.</summary>
    public int TotalPages => TotalCount / PageSize + (TotalCount % PageSize == 0 ? 0 : 1);

    /// <summary>Gets whether a page exists before the current page.</summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>Gets whether a page exists after the current page.</summary>
    public bool HasNextPage => PageNumber < TotalPages;
}
