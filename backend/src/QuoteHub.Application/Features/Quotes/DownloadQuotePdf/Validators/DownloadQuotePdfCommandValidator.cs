using FluentValidation;
using QuoteHub.Application.Features.Quotes.DownloadQuotePdf.Commands;
using QuoteHub.Application.Validation;

namespace QuoteHub.Application.Features.Quotes.DownloadQuotePdf.Validators;

public sealed class DownloadQuotePdfCommandValidator : AbstractValidator<DownloadQuotePdfCommand>
{
    public DownloadQuotePdfCommandValidator()
    {
        RuleFor(x => x.Download.Version).ValidVersion();
    }
}
