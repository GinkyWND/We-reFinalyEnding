namespace MewgenicsCatalog.Models;

// Общая информация о пагинации (используется ViewComponent'ом)
public class PaginationInfo
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;
}

// Страница данных
public class PagedResult<T> : PaginationInfo
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
}
