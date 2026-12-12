using QuoteHub.Domain.Enums;
using QuoteHub.Infrastructure.Persistence.Converters;

namespace QuoteHub.Infrastructure.Tests.Persistence;

public class SnakeCaseEnumConverterTests
{
    public static TheoryData<QuoteStatus, string> QuoteStatuses() => new()
    {
        { QuoteStatus.Created, "created" },
        { QuoteStatus.InReview, "in_review" },
        { QuoteStatus.Downloaded, "downloaded" },
        { QuoteStatus.Sent, "sent" },
        { QuoteStatus.PendingPayment, "pending_payment" },
        { QuoteStatus.PartiallyPaid, "partially_paid" },
        { QuoteStatus.Paid, "paid" },
        { QuoteStatus.Cancelled, "cancelled" },
    };

    [Theory]
    [MemberData(nameof(QuoteStatuses))]
    public void Convert_QuoteStatus_RoundTripsThroughSnakeCase(QuoteStatus status, string column)
    {
        var converter = new SnakeCaseEnumConverter<QuoteStatus>();

        Assert.Equal(column, converter.ConvertToProviderExpression.Compile()(status));
        Assert.Equal(status, converter.ConvertFromProviderExpression.Compile()(column));
    }

    [Theory]
    [InlineData(WithholdingOption.WithoutDeductions, "without_deductions")]
    [InlineData(WithholdingOption.WithDeductions, "with_deductions")]
    public void Convert_WithholdingOption_RoundTripsThroughSnakeCase(WithholdingOption option, string column)
    {
        var converter = new SnakeCaseEnumConverter<WithholdingOption>();

        Assert.Equal(column, converter.ConvertToProviderExpression.Compile()(option));
        Assert.Equal(option, converter.ConvertFromProviderExpression.Compile()(column));
    }

    [Theory]
    [InlineData(BankAccountType.Ahorros, "ahorros")]
    [InlineData(BankAccountType.Corriente, "corriente")]
    public void Convert_BankAccountType_RoundTripsThroughSnakeCase(BankAccountType type, string column)
    {
        var converter = new SnakeCaseEnumConverter<BankAccountType>();

        Assert.Equal(column, converter.ConvertToProviderExpression.Compile()(type));
        Assert.Equal(type, converter.ConvertFromProviderExpression.Compile()(column));
    }

    [Fact]
    public void ConvertFromProvider_UnknownValue_Throws()
    {
        var fromColumn = new SnakeCaseEnumConverter<QuoteStatus>().ConvertFromProviderExpression.Compile();

        Assert.Throws<ArgumentException>(() => fromColumn("archived"));
    }
}
