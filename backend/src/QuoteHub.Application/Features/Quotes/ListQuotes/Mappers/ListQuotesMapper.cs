using System.Globalization;
using System.Text.RegularExpressions;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.ListQuotes.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.ListQuotes.Mappers;

public static class ListQuotesMapper
{
    private static readonly string[] _dateFormats = ["d/M/yyyy", "dd/MM/yyyy", "d-M-yyyy", "yyyy-MM-dd"];
    private static readonly Regex _amountPattern = new(@"^\d[\d.,]*$", RegexOptions.Compiled);
    private static readonly Regex _thousandsWithDots = new(@"^\d{1,3}(\.\d{3})+(,\d{1,2})?$", RegexOptions.Compiled);
    private static readonly Regex _thousandsWithCommas = new(@"^\d{1,3}(,\d{3})+(\.\d{1,2})?$", RegexOptions.Compiled);

    public static QuoteListCriteria ToCriteria(this ListQuotesRequestDto dto, Guid tenantId)
    {
        var sortBy = SnakeCaseEnum.ParseOrNull<QuoteSortField>(dto.SortBy) ?? QuoteSortField.Number;

        return new QuoteListCriteria
        {
            TenantId = tenantId,
            Page = dto.ToPageCriteria(),
            Search = ToSearch(dto.Search),
            Status = SnakeCaseEnum.ParseOrNull<QuoteStatus>(dto.Status),
            ClientId = dto.ClientId,
            QuoteReasonId = dto.QuoteReasonId,
            IssuedFrom = dto.IssuedFrom,
            IssuedTo = dto.IssuedTo,
            AmountMin = dto.AmountMin,
            AmountMax = dto.AmountMax,
            SortBy = sortBy,
            SortOrder = SnakeCaseEnum.ParseOrNull<SortDirection>(dto.SortOrder) ?? DefaultSortOrder(sortBy),
        };
    }

    public static ResultDto<PagedResultDto<QuoteSummaryDto>> ToResult(this PagedEntities<QuoteListItem> quotes, QuoteListCriteria criteria)
    {
        var page = PagedResultDto<QuoteSummaryDto>.Create(quotes.Items.Select(ToQuoteSummary).ToList(), criteria.Page, quotes.TotalCount);

        return ResultDto<PagedResultDto<QuoteSummaryDto>>.Success(page, Message.QuotesListed);
    }

    private static SortDirection DefaultSortOrder(QuoteSortField sortBy) =>
        sortBy is QuoteSortField.Client or QuoteSortField.Status ? SortDirection.Asc : SortDirection.Desc;

    private static QuoteSummaryDto ToQuoteSummary(QuoteListItem quote) => new()
    {
        Id = quote.Id,
        Number = quote.Number,
        ClientId = quote.ClientId,
        ClientName = quote.ClientName,
        QuoteReasonName = quote.QuoteReasonName,
        QuoteReasonAbbreviation = quote.QuoteReasonAbbreviation,
        IssueDate = quote.IssueDate,
        Amount = quote.Amount,
        PaidAmount = quote.PaidAmount,
        Balance = quote.Amount - quote.PaidAmount,
        Status = quote.Status,
        CreatedAt = quote.CreatedAt,
    };

    private static QuoteSearch? ToSearch(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var text = value.Trim();
        return new QuoteSearch
        {
            Text = text,
            Number = int.TryParse(text.TrimStart('#'), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : null,
            Amount = ParseAmount(text),
            IssueDate = DateOnly.TryParseExact(text, _dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null,
        };
    }

    private static decimal? ParseAmount(string text)
    {
        var compact = text.Replace("$", string.Empty, StringComparison.Ordinal).Replace(" ", string.Empty, StringComparison.Ordinal);
        if (!_amountPattern.IsMatch(compact))
        {
            return null;
        }

        var normalized = _thousandsWithDots.IsMatch(compact)
            ? compact.Replace(".", string.Empty, StringComparison.Ordinal).Replace(',', '.')
            : _thousandsWithCommas.IsMatch(compact)
                ? compact.Replace(",", string.Empty, StringComparison.Ordinal)
                : compact.Replace(',', '.');

        return decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount) && amount > 0 ? amount : null;
    }
}
