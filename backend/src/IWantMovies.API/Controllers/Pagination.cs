namespace IWantMovies.Api.Controllers;

public record PaginationParams(int PageNumber = 1, int PageSize = 10)
{
    private const int MaxPageSize = 50;
    public int PageSize { get; init; } = Math.Clamp(PageSize, 1, MaxPageSize);
    public int PageNumber { get; init; } = PageNumber < 1 ? 1 : PageNumber;
}

public record PagedResult<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
