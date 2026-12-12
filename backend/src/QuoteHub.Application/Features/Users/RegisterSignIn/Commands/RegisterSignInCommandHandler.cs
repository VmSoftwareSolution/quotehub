using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Users.RegisterSignIn.Dtos;
using QuoteHub.Application.Features.Users.RegisterSignIn.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Features.Users.RegisterSignIn.Commands;

public sealed class RegisterSignInCommandHandler(ITenantUserRepository userRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterSignInCommand, ResultDto<RegisterSignInResponseDto>>
{
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<ResultDto<RegisterSignInResponseDto>> Handle(RegisterSignInCommand request, CancellationToken cancellationToken)
    {
        var pending = await _userRepository.ListPendingPasswordChangeAsync(request.IdentityId, cancellationToken);

        pending.MarkPasswordChanged();

        await SaveInDatabaseAsync(pending, cancellationToken);

        return RegisterSignInMapper.ToResult(pending);
    }

    private async Task SaveInDatabaseAsync(IReadOnlyList<TenantUserEntity> pending, CancellationToken cancellationToken)
    {
        if (pending.Count > 0)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
