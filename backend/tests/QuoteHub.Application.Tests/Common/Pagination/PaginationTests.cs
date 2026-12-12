using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Application.Tests.Common.Pagination;

public class PaginationTests
{
    [Fact]
    public void ToPageCriteria_WithoutValues_UsesFirstPageAndDefaultSize()
    {
        Assert.Equal(new PageCriteria(1, PaginationLimits.DefaultPageSize), new PageRequestDto().ToPageCriteria());
    }

    [Fact]
    public void ToPageCriteria_WithValues_KeepsThem()
    {
        Assert.Equal(new PageCriteria(3, 50), new PageRequestDto { Page = 3, PageSize = 50 }.ToPageCriteria());
    }

    [Theory]
    [InlineData(1, 20, 0)]
    [InlineData(3, 20, 40)]
    public void PageCriteria_Skip_SkipsPreviousPages(int page, int pageSize, int expectedSkip)
    {
        Assert.Equal(expectedSkip, new PageCriteria(page, pageSize).Skip);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(20, 1)]
    [InlineData(21, 2)]
    public void Create_RoundsTotalPagesUp(int totalCount, int expectedPages)
    {
        var page = PagedResultDto<string>.Create([], new PageCriteria(1, 20), totalCount);

        Assert.Equal(expectedPages, page.TotalPages);
        Assert.Equal(totalCount, page.TotalCount);
    }
}
