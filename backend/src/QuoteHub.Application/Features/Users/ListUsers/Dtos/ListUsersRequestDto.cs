using QuoteHub.Application.Common.Pagination;

namespace QuoteHub.Application.Features.Users.ListUsers.Dtos;

public sealed record ListUsersRequestDto : PageRequestDto
{
    public string? Search { get; init; }

    public string? Role { get; init; }

    public bool? IsActive { get; init; }

    public string? SortBy { get; init; }

    public string? SortOrder { get; init; }
}
