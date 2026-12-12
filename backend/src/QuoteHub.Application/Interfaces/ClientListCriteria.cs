using QuoteHub.Application.Common.Pagination;

namespace QuoteHub.Application.Interfaces;

public sealed record ClientListCriteria
{
    public required Guid TenantId { get; init; }

    public required PageCriteria Page { get; init; }

    public string? Search { get; init; }

    public bool? IsActive { get; init; }

    public required ClientSortField SortBy { get; init; }

    public required SortDirection SortOrder { get; init; }
}
