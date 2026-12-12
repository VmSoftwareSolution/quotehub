using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.PreviewQuote.Dtos;
using QuoteHub.Application.Features.Quotes.PreviewQuote.Mappers;
using QuoteHub.Application.Features.Quotes.Shared.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.PreviewQuote.Queries;

public sealed class PreviewQuoteQueryHandler(
    IQuoteRepository quoteRepository,
    ITenantRepository tenantRepository,
    ITenantBillingProfileRepository billingProfileRepository,
    IClientRepository clientRepository,
    IQuotePdfRenderer pdfRenderer) : IRequestHandler<PreviewQuoteQuery, ResultDto<QuotePreviewDto>>
{
    private readonly IQuoteRepository _quoteRepository = quoteRepository;
    private readonly ITenantRepository _tenantRepository = tenantRepository;
    private readonly ITenantBillingProfileRepository _billingProfileRepository = billingProfileRepository;
    private readonly IClientRepository _clientRepository = clientRepository;
    private readonly IQuotePdfRenderer _pdfRenderer = pdfRenderer;

    public async Task<ResultDto<QuotePreviewDto>> Handle(PreviewQuoteQuery request, CancellationToken cancellationToken)
    {
        var quote = await GetQuoteAsync(request.TenantId, request.QuoteId, cancellationToken);
        EnsureCanPreview(quote);
        var tenant = await GetTenantAsync(request.TenantId, cancellationToken);
        var profile = await GetBillingProfileAsync(request.TenantId, cancellationToken);
        var client = await GetClientAsync(quote, cancellationToken);

        var pages = _pdfRenderer.RenderPages(quote.ToPdfContent(tenant, profile, client, isDraft: true));

        return PreviewQuoteMapper.ToResult(pages);
    }

    private async Task<QuoteEntity> GetQuoteAsync(Guid tenantId, Guid quoteId, CancellationToken cancellationToken) =>
        await _quoteRepository.FindByIdAsync(tenantId, quoteId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteNotFound, Message.QuoteNotFound);

    private static void EnsureCanPreview(QuoteEntity quote)
    {
        if (!QuoteStatusFlow.CanPreview(quote.Status))
        {
            throw new ConflictException(ErrorCode.QuotePreviewNotAllowed, Message.QuotePreviewNotAllowed);
        }
    }

    private async Task<TenantEntity> GetTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _tenantRepository.FindByIdAsync(tenantId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TenantNotFound, Message.TenantNotFound);

    private async Task<TenantBillingProfileEntity> GetBillingProfileAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _billingProfileRepository.FindAsync(tenantId, cancellationToken)
            ?? throw new ConflictException(ErrorCode.QuoteBillingProfileMissing, Message.QuoteBillingProfileMissing);

    private async Task<ClientEntity> GetClientAsync(QuoteEntity quote, CancellationToken cancellationToken) =>
        await _clientRepository.FindByIdAsync(quote.TenantId, quote.ClientId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ClientNotFound, Message.ClientNotFound);
}
