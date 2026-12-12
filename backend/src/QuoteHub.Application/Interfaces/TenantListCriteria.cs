using QuoteHub.Application.Common.Pagination;

namespace QuoteHub.Application.Interfaces;

public sealed record TenantListCriteria
{
    public required PageCriteria Page { get; init; }

    public string? Name { get; init; }

    public string? DocumentNumber { get; init; }

    public bool? IsActive { get; init; }

    public required TenantSortField SortBy { get; init; }

    public required SortDirection SortOrder { get; init; }
}
