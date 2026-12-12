using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Queries;

public sealed class GetQuoteReasonQueryHandler(IQuoteReasonRepository quoteReasonRepository)
    : IRequestHandler<GetQuoteReasonQuery, ResultDto<QuoteReasonDetailDto>>
{
    private readonly IQuoteReasonRepository _quoteReasonRepository = quoteReasonRepository;

    public async Task<ResultDto<QuoteReasonDetailDto>> Handle(GetQuoteReasonQuery request, CancellationToken cancellationToken)
    {
        var quoteReason = await GetQuoteReasonAsync(request.TenantId, request.QuoteReasonId, cancellationToken);

        return quoteReason.ToResult();
    }

    private async Task<QuoteReasonEntity> GetQuoteReasonAsync(Guid tenantId, Guid quoteReasonId, CancellationToken cancellationToken) =>
        await _quoteReasonRepository.FindByIdAsync(tenantId, quoteReasonId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteReasonNotFound, Message.QuoteReasonNotFound);
}
