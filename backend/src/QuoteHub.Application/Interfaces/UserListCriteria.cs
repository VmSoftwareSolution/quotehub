using QuoteHub.Application.Common.Pagination;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Interfaces;

public sealed record UserListCriteria
{
    public required Guid TenantId { get; init; }

    public required PageCriteria Page { get; init; }

    public string? Search { get; init; }

    public UserRole? Role { get; init; }

    public bool? IsActive { get; init; }

    public required UserSortField SortBy { get; init; }

    public required SortDirection SortOrder { get; init; }
}
