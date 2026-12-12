using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Dtos;

namespace QuoteHub.Application.Tests.Features.QuoteReasons.CreateQuoteReason;

internal static class CreateQuoteReasonCommands
{
    public static CreateQuoteReasonCommand Soporte() => new(QuoteReasonEntities.TenantId, new CreateQuoteReasonRequestDto
    {
        Name = "  Soporte técnico ",
        Abbreviation = " so ",
        Description = " Visitas y horas de soporte técnico. ",
    });

    public static CreateQuoteReasonCommand With(Func<CreateQuoteReasonRequestDto, CreateQuoteReasonRequestDto> change)
    {
        var command = Soporte();
        return command with { QuoteReason = change(command.QuoteReason) };
    }
}
