using QuoteHub.Application.Common.Pagination;

namespace QuoteHub.Application.Features.Tenants.ListTenants.Dtos;

public sealed record ListTenantsRequestDto : PageRequestDto
{
    public string? Name { get; init; }

    public string? DocumentNumber { get; init; }

    public bool? IsActive { get; init; }

    public string? SortBy { get; init; }

    public string? SortOrder { get; init; }
}
