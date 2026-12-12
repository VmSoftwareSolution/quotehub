using QuoteHub.Application.Features.Quotes.CreateQuote.Commands;
using QuoteHub.Application.Features.Quotes.CreateQuote.Dtos;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Quotes.CreateQuote;

internal static class CreateQuoteCommands
{
    public static readonly Guid ClientId = Guid.CreateVersion7(QuoteEntities.CreatedAt);

    public static readonly Guid QuoteReasonId = Guid.CreateVersion7(QuoteEntities.CreatedAt);

    public static CreateQuoteRequestDto Request() => new()
    {
        ClientId = ClientId,
        QuoteReasonId = QuoteReasonId,
        IssueCity = " Cali ",
        IssueDate = new DateOnly(2026, 12, 12),
        Amount = 1_500_000m,
        Description = " Mantenimiento de redes. ",
        PeriodStart = new DateOnly(2026, 11, 1),
        PeriodEnd = new DateOnly(2026, 11, 30),
        ContractReference = "  ",
        WithholdingOption = WithholdingOption.WithDeductions,
    };

    public static CreateQuoteCommand Command(Guid? idempotencyKey = null) => With(r => r, idempotencyKey);

    public static CreateQuoteCommand With(Func<CreateQuoteRequestDto, CreateQuoteRequestDto> change, Guid? idempotencyKey = null) =>
        new(QuoteEntities.TenantId, QuoteEntities.IdentityId, idempotencyKey, change(Request()));
}
