using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.ListUsers.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Users.ListUsers.Mappers;

public static class ListUsersMapper
{
    public static UserListCriteria ToCriteria(this ListUsersRequestDto dto, Guid tenantId)
    {
        var sortBy = SnakeCaseEnum.ParseOrNull<UserSortField>(dto.SortBy) ?? UserSortField.CreatedAt;

        return new UserListCriteria
        {
            TenantId = tenantId,
            Page = dto.ToPageCriteria(),
            Search = NullIfBlank(dto.Search),
            Role = SnakeCaseEnum.ParseOrNull<UserRole>(dto.Role),
            IsActive = dto.IsActive,
            SortBy = sortBy,
            SortOrder = SnakeCaseEnum.ParseOrNull<SortDirection>(dto.SortOrder) ?? DefaultSortOrder(sortBy),
        };
    }

    public static ResultDto<PagedResultDto<UserSummaryDto>> ToResult(this PagedEntities<TenantUserEntity> users, UserListCriteria criteria)
    {
        var page = PagedResultDto<UserSummaryDto>.Create(
            users.Items.Select(ToUserSummary).ToList(),
            criteria.Page,
            users.TotalCount);

        return ResultDto<PagedResultDto<UserSummaryDto>>.Success(page, Message.UsersListed);
    }

    private static SortDirection DefaultSortOrder(UserSortField sortBy) =>
        sortBy == UserSortField.CreatedAt ? SortDirection.Desc : SortDirection.Asc;

    private static UserSummaryDto ToUserSummary(TenantUserEntity user) => new()
    {
        Id = user.Id,
        DocumentNumber = user.DocumentNumber,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role,
        MustChangePassword = user.MustChangePassword,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt,
    };

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
