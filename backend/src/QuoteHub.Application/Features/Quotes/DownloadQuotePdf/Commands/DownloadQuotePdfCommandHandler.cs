using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Features.Quotes.Shared.Dtos;
using QuoteHub.Application.Features.Quotes.Shared.Mappers;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.DownloadQuotePdf.Commands;

public sealed class DownloadQuotePdfCommandHandler(
    IQuoteRepository quoteRepository,
    IQuoteDocumentRepository documentRepository,
    ITenantUserRepository userRepository,
    IFileStorage fileStorage,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<DownloadQuotePdfCommand, QuoteFileDto>
{
    private readonly IQuoteRepository _quoteRepository = quoteRepository;
    private readonly IQuoteDocumentRepository _documentRepository = documentRepository;
    private readonly ITenantUserRepository _userRepository = userRepository;
    private readonly IFileStorage _fileStorage = fileStorage;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<QuoteFileDto> Handle(DownloadQuotePdfCommand request, CancellationToken cancellationToken)
    {
        var quote = await GetQuoteAsync(request.TenantId, request.QuoteId, cancellationToken);
        EnsureIsFrozen(quote);
        var document = await GetDocumentAsync(quote, cancellationToken);

        var content = await _fileStorage.DownloadAsync(document.StorageKey, cancellationToken);

        if (quote.Status == QuoteStatus.Approved)
        {
            await MarkAsDownloadedAsync(request, quote, cancellationToken);
        }

        return document.ToFile(content);
    }

    private async Task<QuoteEntity> GetQuoteAsync(Guid tenantId, Guid quoteId, CancellationToken cancellationToken) =>
        await _quoteRepository.FindByIdAsync(tenantId, quoteId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.QuoteNotFound, Message.QuoteNotFound);

    private static void EnsureIsFrozen(QuoteEntity quote)
    {
        if (!QuoteStatusFlow.IsFrozen(quote.Status))
        {
            throw new ConflictException(ErrorCode.QuoteDownloadNotAllowed, Message.QuoteDownloadNotAllowed);
        }
    }

    private async Task<QuoteDocumentEntity> GetDocumentAsync(QuoteEntity quote, CancellationToken cancellationToken) =>
        await _documentRepository.FindAsync(quote.Id, cancellationToken)
            ?? throw new ConflictException(ErrorCode.QuoteDownloadNotAllowed, Message.QuoteDownloadNotAllowed);

    private async Task MarkAsDownloadedAsync(DownloadQuotePdfCommand request, QuoteEntity quote, CancellationToken cancellationToken)
    {
        if (quote.Version != request.Download.Version)
        {
            throw new ConflictException(ErrorCode.QuoteConcurrencyConflict, Message.QuoteConcurrencyConflict);
        }

        var actor = await _userRepository.FindActiveByIdentityAsync(request.TenantId, request.IdentityId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UserNotFound, Message.UserNotFound);

        quote.MoveTo(QuoteStatus.Downloaded, actor, null, _timeProvider.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
