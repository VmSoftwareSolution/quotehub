using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Dtos;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.UpdateQuote.Commands;

public sealed class UpdateQuoteCommandHandler(
    IQuoteRepository quoteRepository,
    IClientRepository clientRepository,
    IQuoteReasonRepository quoteReasonRepository,
    ITenantRepository tenantRepository,
    ITenantUserRepository userRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<UpdateQuoteCommand, ResultDto<UpdateQuoteResponseDto>>
{
    private readonly IQuoteRepository _quoteRepository = quoteRepository;
    private readonly IClientRepository _clientRepository = clientRepository;
    private readonly IQuoteReasonRepository _quoteReasonRepository = quoteReasonRepository;
    private readonly ITenantRepository _tenantRepository = tenantRepository;
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<ResultDto<UpdateQuoteResponseDto>> Handle(UpdateQuoteCommand request, CancellationToken cancellationToken)
    {
        var quote = await GetQuoteAsync(request.TenantId, request.QuoteId, cancellationToken);
        EnsureVersionMatches(quote, request.Quote.Version);
        EnsureIsEditable(quote);
        await EnsureActorCanEditAsync(request, quote, cancellationToken);
        await EnsureClientCanBeUsedAsync(quote, request.Quote.ClientId, cancellationToken);
        await EnsureQuoteReasonCanBeUsedAsync(quote, request.Quote.QuoteReasonId, cancellationToken);

        request.Quote.ApplyTo(quote, _timeProvider.GetUtcNow());

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return UpdateQuoteMapper.ToResult(quote);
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

    private static void EnsureIsEditable(QuoteEntity quote)
    {
        if (!QuoteStatusFlow.IsEditableStatus(quote.Status))
        {
            throw new ConflictException(ErrorCode.QuoteNotEditable, Message.QuoteNotEditable);
        }
    }

    private async Task EnsureActorCanEditAsync(UpdateQuoteCommand request, QuoteEntity quote, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.FindByIdAsync(request.TenantId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TenantNotFound, Message.TenantNotFound);
        var actor = await _userRepository.FindActiveByIdentityAsync(request.TenantId, request.IdentityId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UserNotFound, Message.UserNotFound);

        if (!QuoteStatusFlow.CanEdit(quote.Status, QuoteStatusFlow.IsReviewer(tenant.RequireApprovalForPdf, actor.Role)))
        {
            throw new ForbiddenException(ErrorCode.QuoteReviewerRequired, Message.QuoteReviewerRequired);
        }
    }

    private async Task EnsureClientCanBeUsedAsync(QuoteEntity quote, Guid clientId, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.FindByIdAsync(quote.TenantId, clientId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ClientNotFound, Message.ClientNotFound);

        if (!client.IsActive && client.Id != quote.ClientId)
        {
            throw new ConflictException(ErrorCode.ClientInactive, Message.ClientInactive);
        }
    }

    private async Task EnsureQuoteReasonCanBeUsedAsync(QuoteEntity quote, Guid quoteReasonId, CancellationToken cancellationToken)
    {
        var quoteReason = await _quoteReasonRepository.FindByIdAsync(quote.TenantId, quoteReasonId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteReasonNotFound, Message.QuoteReasonNotFound);

        if (!quoteReason.IsActive && quoteReason.Id != quote.QuoteReasonId)
        {
            throw new ConflictException(ErrorCode.QuoteReasonInactive, Message.QuoteReasonInactive);
        }
    }
}
