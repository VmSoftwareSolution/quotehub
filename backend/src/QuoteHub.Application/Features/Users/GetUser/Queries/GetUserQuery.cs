using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.GetUser.Dtos;

namespace QuoteHub.Application.Features.Users.GetUser.Queries;

public sealed record GetUserQuery(Guid TenantId, Guid UserId) : IRequest<ResultDto<UserDetailDto>>;
