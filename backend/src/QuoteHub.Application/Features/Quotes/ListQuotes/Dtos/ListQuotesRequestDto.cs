using QuoteHub.Application.Common.Pagination;

namespace QuoteHub.Application.Features.Quotes.ListQuotes.Dtos;

public sealed record ListQuotesRequestDto : PageRequestDto
{
    public string? Search { get; init; }

    public string? Status { get; init; }

    public Guid? ClientId { get; init; }

    public Guid? QuoteReasonId { get; init; }

    public DateOnly? IssuedFrom { get; init; }

    public DateOnly? IssuedTo { get; init; }

    public decimal? AmountMin { get; init; }

    public decimal? AmountMax { get; init; }

    public string? SortBy { get; init; }

    public string? SortOrder { get; init; }
}
