using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Commands;

public sealed class DeleteQuoteReasonCommandHandler(IQuoteReasonRepository quoteReasonRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteQuoteReasonCommand, ResultDto<DeleteQuoteReasonResponseDto>>
{
    private readonly IQuoteReasonRepository _quoteReasonRepository = quoteReasonRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<ResultDto<DeleteQuoteReasonResponseDto>> Handle(DeleteQuoteReasonCommand request, CancellationToken cancellationToken)
    {
        var quoteReason = await GetQuoteReasonAsync(request.TenantId, request.QuoteReasonId, cancellationToken);
        EnsureIsActive(quoteReason);

        quoteReason.MarkInactive();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return DeleteQuoteReasonMapper.ToResult(quoteReason);
    }

    private async Task<QuoteReasonEntity> GetQuoteReasonAsync(Guid tenantId, Guid quoteReasonId, CancellationToken cancellationToken) =>
        await _quoteReasonRepository.FindByIdAsync(tenantId, quoteReasonId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteReasonNotFound, Message.QuoteReasonNotFound);

    private static void EnsureIsActive(QuoteReasonEntity quoteReason)
    {
        if (!quoteReason.IsActive)
        {
            throw new ConflictException(ErrorCode.QuoteReasonAlreadyInactive, Message.QuoteReasonAlreadyInactive);
        }
    }
}
