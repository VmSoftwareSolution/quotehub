using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.ApproveQuote.Dtos;
using QuoteHub.Application.Features.Quotes.ApproveQuote.Mappers;
using QuoteHub.Application.Features.Quotes.Shared.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.ApproveQuote.Commands;

public sealed class ApproveQuoteCommandHandler(
    IQuoteRepository quoteRepository,
    IQuoteDocumentRepository documentRepository,
    ITenantRepository tenantRepository,
    ITenantBillingProfileRepository billingProfileRepository,
    IClientRepository clientRepository,
    ITenantUserRepository userRepository,
    IQuotePdfRenderer pdfRenderer,
    IFileStorage fileStorage,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<ApproveQuoteCommand, ResultDto<ApproveQuoteResponseDto>>
{
    private readonly IQuoteRepository _quoteRepository = quoteRepository;
    private readonly IQuoteDocumentRepository _documentRepository = documentRepository;
    private readonly ITenantRepository _tenantRepository = tenantRepository;
    private readonly ITenantBillingProfileRepository _billingProfileRepository = billingProfileRepository;
    private readonly IClientRepository _clientRepository = clientRepository;
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IQuotePdfRenderer _pdfRenderer = pdfRenderer;
    private readonly IFileStorage _fileStorage = fileStorage;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<ResultDto<ApproveQuoteResponseDto>> Handle(ApproveQuoteCommand request, CancellationToken cancellationToken)
    {
        var quote = await GetQuoteAsync(request.TenantId, request.QuoteId, cancellationToken);
        EnsureVersionMatches(quote, request.Approval.Version);
        EnsureIsInReview(quote);
        var actor = await GetActorAsync(request, cancellationToken);
        var tenant = await GetTenantAsync(request.TenantId, cancellationToken);
        EnsureActorCanApprove(tenant, actor);
        var profile = await GetBillingProfileAsync(request.TenantId, cancellationToken);
        var client = await GetClientAsync(quote, cancellationToken);

        var now = _timeProvider.GetUtcNow();
        var content = _pdfRenderer.Render(quote.ToPdfContent(tenant, profile, client, isDraft: false));
        var document = quote.ToDocumentEntity(content, now);

        await _fileStorage.UploadAsync(document.StorageKey, content, document.ContentType, cancellationToken);
        _documentRepository.Add(document);
        quote.MoveTo(QuoteStatus.Approved, actor, request.Approval.Note, now);
        await SaveOrDiscardDocumentAsync(document, cancellationToken);

        return ApproveQuoteMapper.ToResult(quote);
    }

    private async Task<QuoteEntity> GetQuoteAsync(Guid tenantId, Guid quoteId, CancellationToken cancellationToken) =>
        await _quoteRepository.FindByIdAsync(tenantId, quoteId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteNotFound, Message.QuoteNotFound);

    private static void EnsureVersionMatches(QuoteEntity quote, int version)
    {
        if (quote.Version != version)
        {
            throw new ConflictException(ErrorCode.QuoteConcurrencyConflict, Message.QuoteConcurrencyConflict);
        }
    }

    private static void EnsureIsInReview(QuoteEntity quote)
    {
        if (quote.Status != QuoteStatus.InReview)
        {
            throw new ConflictException(ErrorCode.QuoteTransitionNotAllowed, Message.QuoteTransitionNotAllowed);
        }
    }

    private static void EnsureActorCanApprove(TenantEntity tenant, TenantUserEntity actor)
    {
        if (!QuoteStatusFlow.IsReviewer(tenant.RequireApprovalForPdf, actor.Role))
        {
            throw new ForbiddenException(ErrorCode.QuoteApprovalRequired, Message.QuoteApprovalRequired);
        }
    }

    private async Task<TenantUserEntity> GetActorAsync(ApproveQuoteCommand request, CancellationToken cancellationToken) =>
        await _userRepository.FindActiveByIdentityAsync(request.TenantId, request.IdentityId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UserNotFound, Message.UserNotFound);

    private async Task<TenantEntity> GetTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _tenantRepository.FindByIdAsync(tenantId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TenantNotFound, Message.TenantNotFound);

    private async Task<TenantBillingProfileEntity> GetBillingProfileAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _billingProfileRepository.FindAsync(tenantId, cancellationToken)
            ?? throw new ConflictException(ErrorCode.QuoteBillingProfileMissing, Message.QuoteBillingProfileMissing);

    private async Task<ClientEntity> GetClientAsync(QuoteEntity quote, CancellationToken cancellationToken) =>
        await _clientRepository.FindByIdAsync(quote.TenantId, quote.ClientId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ClientNotFound, Message.ClientNotFound);

    private async Task SaveOrDiscardDocumentAsync(QuoteDocumentEntity document, CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await _fileStorage.DeleteAsync(document.StorageKey, CancellationToken.None);
            throw;
        }
    }
}
