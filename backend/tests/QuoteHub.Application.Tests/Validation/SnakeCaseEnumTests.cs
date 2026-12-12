using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;

namespace QuoteHub.Application.Tests.Validation;

public class SnakeCaseEnumTests
{
    [Theory]
    [InlineData("document_number", TenantSortField.DocumentNumber)]
    [InlineData("CREATED_AT", TenantSortField.CreatedAt)]
    [InlineData(" name ", TenantSortField.Name)]
    public void ParseOrNull_SnakeCaseName_ReturnsValue(string value, TenantSortField expected)
    {
        Assert.Equal(expected, SnakeCaseEnum.ParseOrNull<TenantSortField>(value));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("DocumentNumber")]
    [InlineData("other")]
    public void ParseOrNull_NumericPascalCaseOrUnknown_ReturnsNull(string value)
    {
        Assert.Null(SnakeCaseEnum.ParseOrNull<TenantSortField>(value));
        Assert.False(SnakeCaseEnum.IsDefined<TenantSortField>(value));
    }

    [Fact]
    public void IsDefined_Null_IsValidBecauseItIsOptional()
    {
        Assert.True(SnakeCaseEnum.IsDefined<SortDirection>(null));
    }
}
