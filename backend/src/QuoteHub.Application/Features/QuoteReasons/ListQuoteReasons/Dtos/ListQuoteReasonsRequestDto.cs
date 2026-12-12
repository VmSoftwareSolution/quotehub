using QuoteHub.Application.Common.Pagination;

namespace QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Dtos;

public sealed record ListQuoteReasonsRequestDto : PageRequestDto
{
    public string? Search { get; init; }

    public bool? IsActive { get; init; }

    public string? SortBy { get; init; }

    public string? SortOrder { get; init; }
}
