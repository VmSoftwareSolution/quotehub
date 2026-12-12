using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.RegisterSignIn.Dtos;

namespace QuoteHub.Application.Features.Users.RegisterSignIn.Commands;

public sealed record RegisterSignInCommand(string IdentityId) : IRequest<ResultDto<RegisterSignInResponseDto>>;
