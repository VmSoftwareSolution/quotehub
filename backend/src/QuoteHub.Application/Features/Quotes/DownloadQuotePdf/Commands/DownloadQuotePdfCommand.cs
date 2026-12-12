using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Features.Quotes.DownloadQuotePdf.Dtos;
using QuoteHub.Application.Features.Quotes.Shared.Dtos;

namespace QuoteHub.Application.Features.Quotes.DownloadQuotePdf.Commands;

public sealed record DownloadQuotePdfCommand(Guid TenantId, Guid QuoteId, string IdentityId, DownloadQuotePdfRequestDto Download)
    : IRequest<QuoteFileDto>;
