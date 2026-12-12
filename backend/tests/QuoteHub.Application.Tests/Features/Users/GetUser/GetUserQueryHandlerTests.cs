using NSubstitute;
using QuoteHub.Application.Features.Users.GetUser.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Users.GetUser;

public class GetUserQueryHandlerTests
{
    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();
    private readonly GetUserQueryHandler _handler;

    public GetUserQueryHandlerTests()
    {
        _handler = new GetUserQueryHandler(_userRepository);
    }

    [Fact]
    public async Task Handle_UserOfTheTenant_ReturnsItsDetail()
    {
        var user = TenantUserEntities.Vendedor("kc-1");
        _userRepository.FindByIdAsync(user.TenantId, user.Id, Arg.Any<CancellationToken>()).Returns(user);

        var result = await _handler.Handle(new GetUserQuery(user.TenantId, user.Id), CancellationToken.None);

        Assert.Equal(Message.UserRetrieved, result.Message);
        Assert.Equal(user.Id, result.Results.Id);
        Assert.Equal(user.Email, result.Results.Email);
        Assert.Equal(user.DocumentNumber, result.Results.DocumentNumber);
    }

    [Fact]
    public async Task Handle_UserOfAnotherTenant_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetUserQuery(Guid.CreateVersion7(), Guid.CreateVersion7()), CancellationToken.None));

        Assert.Equal(ErrorCode.UserNotFound, exception.Code);
    }
}
