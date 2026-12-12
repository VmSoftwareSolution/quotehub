using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Commands;

public sealed class UpdateQuoteReasonCommandHandler(IQuoteReasonRepository quoteReasonRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateQuoteReasonCommand, ResultDto<UpdateQuoteReasonResponseDto>>
{
    private readonly IQuoteReasonRepository _quoteReasonRepository = quoteReasonRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<ResultDto<UpdateQuoteReasonResponseDto>> Handle(UpdateQuoteReasonCommand request, CancellationToken cancellationToken)
    {
        var quoteReason = await GetQuoteReasonAsync(request.TenantId, request.QuoteReasonId, cancellationToken);

        request.QuoteReason.ApplyTo(quoteReason);

        await EnsureNameIsAvailableAsync(quoteReason, cancellationToken);
        await EnsureAbbreviationIsAvailableAsync(quoteReason, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return UpdateQuoteReasonMapper.ToResult(quoteReason);
    }

    private async Task<QuoteReasonEntity> GetQuoteReasonAsync(Guid tenantId, Guid quoteReasonId, CancellationToken cancellationToken) =>
        await _quoteReasonRepository.FindByIdAsync(tenantId, quoteReasonId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteReasonNotFound, Message.QuoteReasonNotFound);

    private async Task EnsureNameIsAvailableAsync(QuoteReasonEntity quoteReason, CancellationToken cancellationToken)
    {
        if (await _quoteReasonRepository.IsNameTakenAsync(quoteReason, cancellationToken))
        {
            throw new ConflictException(ErrorCode.QuoteReasonNameAlreadyRegistered, Message.QuoteReasonNameAlreadyRegistered);
        }
    }

    private async Task EnsureAbbreviationIsAvailableAsync(QuoteReasonEntity quoteReason, CancellationToken cancellationToken)
    {
        if (await _quoteReasonRepository.IsAbbreviationTakenAsync(quoteReason, cancellationToken))
        {
            throw new ConflictException(ErrorCode.QuoteReasonAbbreviationAlreadyRegistered, Message.QuoteReasonAbbreviationAlreadyRegistered);
        }
    }
}
