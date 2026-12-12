using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Dtos;
using QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Mappers;
using QuoteHub.Application.Features.Quotes.Shared.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Commands;

public sealed class ChangeQuoteStatusCommandHandler(
    IQuoteRepository quoteRepository,
    ITenantRepository tenantRepository,
    ITenantUserRepository userRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<ChangeQuoteStatusCommand, ResultDto<ChangeQuoteStatusResponseDto>>
{
    private readonly IQuoteRepository _quoteRepository = quoteRepository;
    private readonly ITenantRepository _tenantRepository = tenantRepository;
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<ResultDto<ChangeQuoteStatusResponseDto>> Handle(ChangeQuoteStatusCommand request, CancellationToken cancellationToken)
    {
        var quote = await GetQuoteAsync(request.TenantId, request.QuoteId, cancellationToken);
        EnsureVersionMatches(quote, request.Change.Version);
        EnsureTransitionIsAllowed(quote, request.Change.Status);
        var actor = await GetActorAsync(request, cancellationToken);
        await EnsureActorCanMoveAsync(quote, request.Change.Status, actor, cancellationToken);

        quote.MoveTo(request.Change.Status, actor, request.Change.Note, _timeProvider.GetUtcNow());

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ChangeQuoteStatusMapper.ToResult(quote);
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

    private static void EnsureTransitionIsAllowed(QuoteEntity quote, QuoteStatus target)
    {
        if (!QuoteStatusFlow.CanTransition(quote.Status, target))
        {
            throw new ConflictException(ErrorCode.QuoteTransitionNotAllowed, Message.QuoteTransitionNotAllowed);
        }
    }

    private async Task EnsureActorCanMoveAsync(QuoteEntity quote, QuoteStatus target, TenantUserEntity actor, CancellationToken cancellationToken)
    {
        if (!QuoteStatusFlow.RequiresReviewer(quote.Status, target))
        {
            return;
        }

        var tenant = await _tenantRepository.FindByIdAsync(quote.TenantId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TenantNotFound, Message.TenantNotFound);

        if (!QuoteStatusFlow.IsReviewer(tenant.RequireApprovalForPdf, actor.Role))
        {
            throw new ForbiddenException(ErrorCode.QuoteReviewerRequired, Message.QuoteReviewerRequired);
        }
    }

    private async Task<TenantUserEntity> GetActorAsync(ChangeQuoteStatusCommand request, CancellationToken cancellationToken) =>
        await _userRepository.FindActiveByIdentityAsync(request.TenantId, request.IdentityId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UserNotFound, Message.UserNotFound);
}
