using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.CreateQuote.Dtos;
using QuoteHub.Application.Features.Quotes.CreateQuote.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.CreateQuote.Commands;

public sealed class CreateQuoteCommandHandler(
    IQuoteRepository quoteRepository,
    IClientRepository clientRepository,
    IQuoteReasonRepository quoteReasonRepository,
    ITenantBillingProfileRepository billingProfileRepository,
    ITenantUserRepository userRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<CreateQuoteCommand, ResultDto<CreateQuoteResponseDto>>
{
    private readonly IQuoteRepository _quoteRepository = quoteRepository;
    private readonly IClientRepository _clientRepository = clientRepository;
    private readonly IQuoteReasonRepository _quoteReasonRepository = quoteReasonRepository;
    private readonly ITenantBillingProfileRepository _billingProfileRepository = billingProfileRepository;
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<ResultDto<CreateQuoteResponseDto>> Handle(CreateQuoteCommand request, CancellationToken cancellationToken)
    {
        if (await FindAlreadyCreatedAsync(request, cancellationToken) is { } alreadyCreated)
        {
            return CreateQuoteMapper.ToResult(alreadyCreated);
        }

        var actor = await GetActorAsync(request, cancellationToken);
        await EnsureBillingProfileExistsAsync(request.TenantId, cancellationToken);
        await EnsureClientIsActiveAsync(request.TenantId, request.Quote.ClientId, cancellationToken);
        await EnsureQuoteReasonIsActiveAsync(request.TenantId, request.Quote.QuoteReasonId, cancellationToken);

        var number = await _quoteRepository.NextNumberAsync(request.TenantId, cancellationToken);
        var quote = request.Quote.ToQuoteEntity(request.TenantId, number, request.IdempotencyKey, actor, _timeProvider.GetUtcNow());

        await SaveInDatabaseAsync(quote, cancellationToken);

        return CreateQuoteMapper.ToResult(quote);
    }

    private async Task<QuoteEntity?> FindAlreadyCreatedAsync(CreateQuoteCommand request, CancellationToken cancellationToken) =>
        request.IdempotencyKey is { } key
            ? await _quoteRepository.FindByIdempotencyKeyAsync(request.TenantId, key, cancellationToken)
            : null;

    private async Task<TenantUserEntity> GetActorAsync(CreateQuoteCommand request, CancellationToken cancellationToken) =>
        await _userRepository.FindActiveByIdentityAsync(request.TenantId, request.IdentityId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UserNotFound, Message.UserNotFound);

    private async Task EnsureBillingProfileExistsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        if (await _billingProfileRepository.FindAsync(tenantId, cancellationToken) is null)
        {
            throw new ConflictException(ErrorCode.QuoteBillingProfileMissing, Message.QuoteBillingProfileMissing);
        }
    }

    private async Task EnsureClientIsActiveAsync(Guid tenantId, Guid clientId, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.FindByIdAsync(tenantId, clientId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ClientNotFound, Message.ClientNotFound);

        if (!client.IsActive)
        {
            throw new ConflictException(ErrorCode.ClientInactive, Message.ClientInactive);
        }
    }

    private async Task EnsureQuoteReasonIsActiveAsync(Guid tenantId, Guid quoteReasonId, CancellationToken cancellationToken)
    {
        var quoteReason = await _quoteReasonRepository.FindByIdAsync(tenantId, quoteReasonId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteReasonNotFound, Message.QuoteReasonNotFound);

        if (!quoteReason.IsActive)
        {
            throw new ConflictException(ErrorCode.QuoteReasonInactive, Message.QuoteReasonInactive);
        }
    }

    private async Task SaveInDatabaseAsync(QuoteEntity quote, CancellationToken cancellationToken)
    {
        _quoteRepository.Add(quote);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
