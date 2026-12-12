using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.ListUsers.Dtos;

namespace QuoteHub.Application.Features.Users.ListUsers.Queries;

public sealed record ListUsersQuery(Guid TenantId, ListUsersRequestDto Filter) : IRequest<ResultDto<PagedResultDto<UserSummaryDto>>>;
