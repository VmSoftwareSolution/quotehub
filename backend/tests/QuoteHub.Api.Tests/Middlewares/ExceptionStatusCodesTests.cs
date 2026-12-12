using QuoteHub.Api.Middlewares;
using QuoteHub.Domain.Exceptions;

namespace QuoteHub.Api.Tests.Middlewares;

public class ExceptionStatusCodesTests
{
    public static TheoryData<Type> ExpectedExceptionTypes() =>
    [
        .. typeof(QuoteHubException).Assembly.GetTypes()
            .Where(type => type is { IsAbstract: false } && type.IsSubclassOf(typeof(QuoteHubException))),
    ];

    [Theory]
    [MemberData(nameof(ExpectedExceptionTypes))]
    public void EveryDomainException_HasAnHttpStatus(Type exceptionType)
    {
        Assert.True(
            ExceptionStatusCodes.TryGet(exceptionType, out _),
            $"{exceptionType.Name} has no entry in {nameof(ExceptionStatusCodes)} and would be answered as a 500.");
    }
}
