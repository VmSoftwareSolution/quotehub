using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Commands;

public sealed class CreateQuoteReasonCommandHandler(
    IQuoteReasonRepository quoteReasonRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<CreateQuoteReasonCommand, ResultDto<CreateQuoteReasonResponseDto>>
{
    private readonly IQuoteReasonRepository _quoteReasonRepository = quoteReasonRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<ResultDto<CreateQuoteReasonResponseDto>> Handle(CreateQuoteReasonCommand request, CancellationToken cancellationToken)
    {
        var quoteReason = request.QuoteReason.ToQuoteReasonEntity(request.TenantId, _timeProvider.GetUtcNow());

        await EnsureNameIsAvailableAsync(quoteReason, cancellationToken);
        await EnsureAbbreviationIsAvailableAsync(quoteReason, cancellationToken);

        await SaveInDatabaseAsync(quoteReason, cancellationToken);

        return CreateQuoteReasonMapper.ToResult(quoteReason);
    }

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

    private async Task SaveInDatabaseAsync(QuoteReasonEntity quoteReason, CancellationToken cancellationToken)
    {
        _quoteReasonRepository.Add(quoteReason);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
