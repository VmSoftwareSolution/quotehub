using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Mappers;

namespace QuoteHub.Application.Tests.Features.QuoteReasons.CreateQuoteReason;

public class CreateQuoteReasonMapperTests
{
    [Fact]
    public void ToQuoteReasonEntity_TrimsTextAndUppercasesAbbreviation()
    {
        var command = CreateQuoteReasonCommands.Soporte();

        var entity = command.QuoteReason.ToQuoteReasonEntity(command.TenantId, QuoteReasonEntities.CreatedAt);

        Assert.Equal(command.TenantId, entity.TenantId);
        Assert.Equal("Soporte técnico", entity.Name);
        Assert.Equal("SO", entity.Abbreviation);
        Assert.Equal("Visitas y horas de soporte técnico.", entity.Description);
        Assert.True(entity.IsActive);
        Assert.Equal(QuoteReasonEntities.CreatedAt, entity.CreatedAt);
        Assert.Equal(7, entity.Id.Version);
    }
}
