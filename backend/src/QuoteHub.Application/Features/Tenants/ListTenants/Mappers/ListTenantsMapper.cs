using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.ListTenants.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.ListTenants.Mappers;

public static class ListTenantsMapper
{
    public static TenantListCriteria ToCriteria(this ListTenantsRequestDto dto)
    {
        var sortBy = SnakeCaseEnum.ParseOrNull<TenantSortField>(dto.SortBy) ?? TenantSortField.CreatedAt;

        return new TenantListCriteria
        {
            Page = dto.ToPageCriteria(),
            Name = NullIfBlank(dto.Name),
            DocumentNumber = NullIfBlank(dto.DocumentNumber),
            IsActive = dto.IsActive,
            SortBy = sortBy,
            SortOrder = SnakeCaseEnum.ParseOrNull<SortDirection>(dto.SortOrder) ?? DefaultSortOrder(sortBy),
        };
    }

    public static ResultDto<PagedResultDto<TenantSummaryDto>> ToResult(this PagedEntities<TenantEntity> tenants, TenantListCriteria criteria)
    {
        var page = PagedResultDto<TenantSummaryDto>.Create(
            tenants.Items.Select(ToTenantSummary).ToList(),
            criteria.Page,
            tenants.TotalCount);

        return ResultDto<PagedResultDto<TenantSummaryDto>>.Success(page, Message.TenantsListed);
    }

    private static SortDirection DefaultSortOrder(TenantSortField sortBy) =>
        sortBy == TenantSortField.CreatedAt ? SortDirection.Desc : SortDirection.Asc;

    private static TenantSummaryDto ToTenantSummary(TenantEntity tenant) => new()
    {
        Id = tenant.Id,
        PersonType = tenant.PersonType,
        DisplayName = tenant.DisplayName,
        LegalName = tenant.LegalName,
        DocumentType = tenant.DocumentType,
        DocumentNumber = tenant.DocumentNumber,
        VerificationDigit = tenant.VerificationDigit,
        RequireApprovalForPdf = tenant.RequireApprovalForPdf,
        IsActive = tenant.IsActive,
        CreatedAt = tenant.CreatedAt,
    };

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
