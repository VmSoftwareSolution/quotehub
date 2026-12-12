using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Mappers;

public static class ListQuoteReasonsMapper
{
    public static QuoteReasonListCriteria ToCriteria(this ListQuoteReasonsRequestDto dto, Guid tenantId)
    {
        var sortBy = SnakeCaseEnum.ParseOrNull<QuoteReasonSortField>(dto.SortBy) ?? QuoteReasonSortField.Name;

        return new QuoteReasonListCriteria
        {
            TenantId = tenantId,
            Page = dto.ToPageCriteria(),
            Search = NullIfBlank(dto.Search),
            IsActive = dto.IsActive,
            SortBy = sortBy,
            SortOrder = SnakeCaseEnum.ParseOrNull<SortDirection>(dto.SortOrder) ?? DefaultSortOrder(sortBy),
        };
    }

    public static ResultDto<PagedResultDto<QuoteReasonSummaryDto>> ToResult(
        this PagedEntities<QuoteReasonEntity> quoteReasons, QuoteReasonListCriteria criteria)
    {
        var page = PagedResultDto<QuoteReasonSummaryDto>.Create(
            quoteReasons.Items.Select(ToQuoteReasonSummary).ToList(),
            criteria.Page,
            quoteReasons.TotalCount);

        return ResultDto<PagedResultDto<QuoteReasonSummaryDto>>.Success(page, Message.QuoteReasonsListed);
    }

    private static SortDirection DefaultSortOrder(QuoteReasonSortField sortBy) =>
        sortBy == QuoteReasonSortField.CreatedAt ? SortDirection.Desc : SortDirection.Asc;

    private static QuoteReasonSummaryDto ToQuoteReasonSummary(QuoteReasonEntity quoteReason) => new()
    {
        Id = quoteReason.Id,
        Name = quoteReason.Name,
        Abbreviation = quoteReason.Abbreviation,
        Description = quoteReason.Description,
        IsActive = quoteReason.IsActive,
        CreatedAt = quoteReason.CreatedAt,
    };

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
