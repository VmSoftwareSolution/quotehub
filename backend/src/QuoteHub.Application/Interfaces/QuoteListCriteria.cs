using QuoteHub.Application.Common.Pagination;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Interfaces;

public sealed record QuoteListCriteria
{
    public required Guid TenantId { get; init; }

    public required PageCriteria Page { get; init; }

    public QuoteSearch? Search { get; init; }

    public QuoteStatus? Status { get; init; }

    public Guid? ClientId { get; init; }

    public Guid? QuoteReasonId { get; init; }

    public DateOnly? IssuedFrom { get; init; }

    public DateOnly? IssuedTo { get; init; }

    public decimal? AmountMin { get; init; }

    public decimal? AmountMax { get; init; }

    public required QuoteSortField SortBy { get; init; }

    public required SortDirection SortOrder { get; init; }
}
