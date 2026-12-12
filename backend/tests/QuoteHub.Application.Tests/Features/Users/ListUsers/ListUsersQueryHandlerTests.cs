using NSubstitute;
using QuoteHub.Application.Features.Users.ListUsers.Dtos;
using QuoteHub.Application.Features.Users.ListUsers.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Users.ListUsers;

public class ListUsersQueryHandlerTests
{
    private readonly ITenantUserRepository _userRepository = Substitute.For<ITenantUserRepository>();

    [Fact]
    public async Task Handle_ListsOnlyTheRequestedTenantWithItsFilters()
    {
        var user = TenantUserEntities.Vendedor("kc-1");
        _userRepository.ListAsync(Arg.Any<UserListCriteria>(), Arg.Any<CancellationToken>())
            .Returns(new PagedEntities<TenantUserEntity>([user], 1));
        var handler = new ListUsersQueryHandler(_userRepository);

        var result = await handler.Handle(
            new ListUsersQuery(TenantUserEntities.TenantId, new ListUsersRequestDto { Role = "vendedor" }), CancellationToken.None);

        Assert.Equal(Message.UsersListed, result.Message);
        Assert.Equal(user.Id, Assert.Single(result.Results.Items).Id);
        await _userRepository.Received(1).ListAsync(
            Arg.Is<UserListCriteria>(c => c.TenantId == TenantUserEntities.TenantId && c.Role == UserRole.Vendedor),
            Arg.Any<CancellationToken>());
    }
}
