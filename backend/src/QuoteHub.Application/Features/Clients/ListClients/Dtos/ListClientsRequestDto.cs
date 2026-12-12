using QuoteHub.Application.Common.Pagination;

namespace QuoteHub.Application.Features.Clients.ListClients.Dtos;

public sealed record ListClientsRequestDto : PageRequestDto
{
    public string? Search { get; init; }

    public bool? IsActive { get; init; }

    public string? SortBy { get; init; }

    public string? SortOrder { get; init; }
}
