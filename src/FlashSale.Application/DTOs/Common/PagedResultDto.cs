namespace FlashSale.Application.DTOs.Common;

public record PagedResultDto<T>(
    IEnumerable<T> Items,
    int PageNumber,
    int PageSize,
    int TotalCount,
    int TotalPages
)
{
    public static PagedResultDto<T> Create(IEnumerable<T> items, int pageNumber, int pageSize, int totalCount)
    {
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        return new PagedResultDto<T>(items, pageNumber, pageSize, totalCount, totalPages);
    }
}
