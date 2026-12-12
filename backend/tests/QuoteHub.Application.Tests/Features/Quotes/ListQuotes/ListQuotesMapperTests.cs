using QuoteHub.Application.Features.Quotes.ListQuotes.Dtos;
using QuoteHub.Application.Features.Quotes.ListQuotes.Mappers;

namespace QuoteHub.Application.Tests.Features.Quotes.ListQuotes;

public class ListQuotesMapperTests
{
    private static ListQuotesRequestDto Filter(string? search = null) => new() { Search = search };

    [Theory]
    [InlineData("1.500.000", 1_500_000)]
    [InlineData("$ 1.500.000", 1_500_000)]
    [InlineData("1.500.000,50", 1_500_000.50)]
    [InlineData("1,500,000", 1_500_000)]
    [InlineData("1500000", 1_500_000)]
    [InlineData("1500000.5", 1_500_000.5)]
    [InlineData("250,75", 250.75)]
    public void ToCriteria_TextThatLooksLikeAnAmount_SearchesByAmount(string text, decimal expected)
    {
        var criteria = Filter(text).ToCriteria(QuoteEntities.TenantId);

        Assert.Equal(expected, criteria.Search!.Amount);
        Assert.Equal(text.Trim(), criteria.Search.Text);
    }

    [Theory]
    [InlineData("12/12/2026")]
    [InlineData("2026-12-12")]
    [InlineData("12-12-2026")]
    public void ToCriteria_TextThatLooksLikeADate_SearchesByIssueDate(string text)
    {
        var criteria = Filter(text).ToCriteria(QuoteEntities.TenantId);

        Assert.Equal(new DateOnly(2026, 12, 12), criteria.Search!.IssueDate);
    }

    [Theory]
    [InlineData("7", 7)]
    [InlineData("#7", 7)]
    [InlineData("007", 7)]
    public void ToCriteria_WholeNumber_SearchesByQuoteNumber(string text, int expected)
    {
        Assert.Equal(expected, Filter(text).ToCriteria(QuoteEntities.TenantId).Search!.Number);
    }

    [Fact]
    public void ToCriteria_PlainText_SearchesOnlyByText()
    {
        var search = Filter("  Constructora Andina ").ToCriteria(QuoteEntities.TenantId).Search!;

        Assert.Equal("Constructora Andina", search.Text);
        Assert.Null(search.Number);
        Assert.Null(search.Amount);
        Assert.Null(search.IssueDate);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void ToCriteria_BlankSearch_HasNoSearch(string? text)
    {
        Assert.Null(Filter(text).ToCriteria(QuoteEntities.TenantId).Search);
    }

    [Fact]
    public void ToCriteria_CopiesRangeFilters()
    {
        var reasonId = Guid.NewGuid();
        var criteria = new ListQuotesRequestDto
        {
            QuoteReasonId = reasonId,
            IssuedFrom = new DateOnly(2026, 12, 1),
            IssuedTo = new DateOnly(2026, 12, 31),
            AmountMin = 100,
            AmountMax = 900,
        }.ToCriteria(QuoteEntities.TenantId);

        Assert.Equal(reasonId, criteria.QuoteReasonId);
        Assert.Equal(new DateOnly(2026, 12, 1), criteria.IssuedFrom);
        Assert.Equal(new DateOnly(2026, 12, 31), criteria.IssuedTo);
        Assert.Equal(100, criteria.AmountMin);
        Assert.Equal(900, criteria.AmountMax);
    }
}
