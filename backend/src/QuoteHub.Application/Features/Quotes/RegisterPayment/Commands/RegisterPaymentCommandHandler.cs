using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Dtos;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Mappers;
using QuoteHub.Application.Features.Quotes.Shared.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.RegisterPayment.Commands;

public sealed class RegisterPaymentCommandHandler(
    IQuoteRepository quoteRepository,
    ITenantUserRepository userRepository,
    IFileStorage fileStorage,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<RegisterPaymentCommand, ResultDto<RegisterPaymentResponseDto>>
{
    private readonly IQuoteRepository _quoteRepository = quoteRepository;
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IFileStorage _fileStorage = fileStorage;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<ResultDto<RegisterPaymentResponseDto>> Handle(RegisterPaymentCommand request, CancellationToken cancellationToken)
    {
        var quote = await GetQuoteAsync(request.TenantId, request.QuoteId, cancellationToken);

        if (FindAlreadyRegistered(quote, request.IdempotencyKey) is { } alreadyRegistered)
        {
            return RegisterPaymentMapper.ToResult(quote, alreadyRegistered);
        }

        EnsureVersionMatches(quote, request.Payment.Version);
        EnsureAcceptsPayments(quote);
        EnsureWithinBalance(quote, request.Payment.Amount);
        var actor = await GetActorAsync(request, cancellationToken);

        var payment = quote.AddPayment(request.Payment, request.IdempotencyKey, actor, _timeProvider.GetUtcNow());

        await SaveWithAttachmentsAsync(payment, request.Payment.Attachments, cancellationToken);

        return RegisterPaymentMapper.ToResult(quote, payment);
    }

    private async Task<QuoteEntity> GetQuoteAsync(Guid tenantId, Guid quoteId, CancellationToken cancellationToken) =>
        await _quoteRepository.FindByIdAsync(tenantId, quoteId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteNotFound, Message.QuoteNotFound);

    private static QuotePaymentEntity? FindAlreadyRegistered(QuoteEntity quote, Guid? idempotencyKey) =>
        idempotencyKey is { } key ? quote.Payments.SingleOrDefault(p => p.IdempotencyKey == key) : null;

    private static void EnsureVersionMatches(QuoteEntity quote, int version)
    {
        if (quote.Version != version)
        {
            throw new ConflictException(ErrorCode.QuoteConcurrencyConflict, Message.QuoteConcurrencyConflict);
        }
    }

    private static void EnsureAcceptsPayments(QuoteEntity quote)
    {
        if (!QuoteStatusFlow.AcceptsPayments(quote.Status))
        {
            throw new ConflictException(ErrorCode.QuotePaymentNotAllowed, Message.QuotePaymentNotAllowed);
        }
    }

    private static void EnsureWithinBalance(QuoteEntity quote, decimal amount)
    {
        if (amount > quote.Balance())
        {
            throw new ConflictException(ErrorCode.QuotePaymentExceedsBalance, Message.QuotePaymentExceedsBalance);
        }
    }

    private async Task<TenantUserEntity> GetActorAsync(RegisterPaymentCommand request, CancellationToken cancellationToken) =>
        await _userRepository.FindActiveByIdentityAsync(request.TenantId, request.IdentityId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UserNotFound, Message.UserNotFound);

    private async Task SaveWithAttachmentsAsync(
        QuotePaymentEntity payment, IReadOnlyList<PaymentAttachmentDto> files, CancellationToken cancellationToken)
    {
        var uploadedKeys = new List<string>();
        try
        {
            foreach (var (attachment, file) in payment.Attachments.Zip(files))
            {
                await _fileStorage.UploadAsync(attachment.StorageKey, file.Content, attachment.ContentType, cancellationToken);
                uploadedKeys.Add(attachment.StorageKey);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            foreach (var key in uploadedKeys)
            {
                await _fileStorage.DeleteAsync(key, CancellationToken.None);
            }

            throw;
        }
    }
}
