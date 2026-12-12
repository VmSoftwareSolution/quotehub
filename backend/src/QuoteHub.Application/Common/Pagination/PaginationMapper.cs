using QuoteHub.Application.Interfaces;

namespace QuoteHub.Application.Common.Pagination;

public static class PaginationMapper
{
    public static PageCriteria ToPageCriteria(this PageRequestDto dto) =>
        new(dto.Page ?? PaginationLimits.FirstPage, dto.PageSize ?? PaginationLimits.DefaultPageSize);
}
