using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.GetQuote.Dtos;
using QuoteHub.Application.Features.Quotes.GetQuote.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.GetQuote.Queries;

public sealed class GetQuoteQueryHandler(
    IQuoteRepository quoteRepository,
    IClientRepository clientRepository,
    IQuoteReasonRepository quoteReasonRepository,
    ITenantRepository tenantRepository,
    ITenantUserRepository userRepository) : IRequestHandler<GetQuoteQuery, ResultDto<QuoteDetailDto>>
{
    private readonly IQuoteRepository _quoteRepository = quoteRepository;
    private readonly IClientRepository _clientRepository = clientRepository;
    private readonly IQuoteReasonRepository _quoteReasonRepository = quoteReasonRepository;
    private readonly ITenantRepository _tenantRepository = tenantRepository;
    private readonly ITenantUserRepository _userRepository = userRepository;

    public async Task<ResultDto<QuoteDetailDto>> Handle(GetQuoteQuery request, CancellationToken cancellationToken)
    {
        var quote = await GetQuoteAsync(request.TenantId, request.QuoteId, cancellationToken);
        var client = await GetClientAsync(quote, cancellationToken);
        var quoteReason = await GetQuoteReasonAsync(quote, cancellationToken);
        var isReviewer = await IsReviewerAsync(request, cancellationToken);

        return quote.ToResult(client, quoteReason, isReviewer);
    }

    private async Task<QuoteEntity> GetQuoteAsync(Guid tenantId, Guid quoteId, CancellationToken cancellationToken) =>
        await _quoteRepository.FindByIdAsync(tenantId, quoteId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteNotFound, Message.QuoteNotFound);

    private async Task<ClientEntity> GetClientAsync(QuoteEntity quote, CancellationToken cancellationToken) =>
        await _clientRepository.FindByIdAsync(quote.TenantId, quote.ClientId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ClientNotFound, Message.ClientNotFound);

    private async Task<QuoteReasonEntity> GetQuoteReasonAsync(QuoteEntity quote, CancellationToken cancellationToken) =>
        await _quoteReasonRepository.FindByIdAsync(quote.TenantId, quote.QuoteReasonId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteReasonNotFound, Message.QuoteReasonNotFound);

    private async Task<bool> IsReviewerAsync(GetQuoteQuery request, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.FindByIdAsync(request.TenantId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TenantNotFound, Message.TenantNotFound);
        var role = await _userRepository.FindActiveRoleAsync(request.TenantId, request.IdentityId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UserNotFound, Message.UserNotFound);

        return QuoteStatusFlow.IsReviewer(tenant.RequireApprovalForPdf, role);
    }
}
