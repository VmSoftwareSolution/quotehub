using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.ListUsers.Dtos;
using QuoteHub.Application.Features.Users.ListUsers.Mappers;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Application.Features.Users.ListUsers.Queries;

public sealed class ListUsersQueryHandler(ITenantUserRepository userRepository)
    : IRequestHandler<ListUsersQuery, ResultDto<PagedResultDto<UserSummaryDto>>>
{
    private readonly ITenantUserRepository _userRepository = userRepository;

    public async Task<ResultDto<PagedResultDto<UserSummaryDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
    {
        var criteria = request.Filter.ToCriteria(request.TenantId);

        var users = await _userRepository.ListAsync(criteria, cancellationToken);

        return users.ToResult(criteria);
    }
}
