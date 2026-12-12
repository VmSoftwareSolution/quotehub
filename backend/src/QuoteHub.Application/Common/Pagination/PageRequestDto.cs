namespace QuoteHub.Application.Common.Pagination;

public record PageRequestDto
{
    public int? Page { get; init; }

    public int? PageSize { get; init; }
}
