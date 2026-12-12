using QuoteHub.Application.Interfaces;

namespace QuoteHub.Application.Common.Pagination;

public sealed record PagedResultDto<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount, int TotalPages)
{
    public static PagedResultDto<T> Create(IReadOnlyList<T> items, PageCriteria page, int totalCount) =>
        new(items, page.Page, page.PageSize, totalCount, (totalCount + page.PageSize - 1) / page.PageSize);
}
