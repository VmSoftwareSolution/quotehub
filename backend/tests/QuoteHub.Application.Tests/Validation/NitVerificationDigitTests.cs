using QuoteHub.Application.Validation;

namespace QuoteHub.Application.Tests.Validation;

public class NitVerificationDigitTests
{
    [Theory]
    [InlineData("800197268", 4)]
    [InlineData("890903938", 8)]
    [InlineData("860002964", 4)]
    [InlineData("899999068", 1)]
    [InlineData("830114921", 1)]
    public void Calculate_KnownNit_ReturnsDianDigit(string nit, int expected)
    {
        Assert.Equal(expected, NitVerificationDigit.Calculate(nit));
    }

    [Theory]
    [InlineData("")]
    [InlineData("90037A913")]
    [InlineData("1234567890123456")]
    public void Calculate_MalformedNit_Throws(string nit)
    {
        Assert.Throws<ArgumentException>(() => NitVerificationDigit.Calculate(nit));
    }
}
