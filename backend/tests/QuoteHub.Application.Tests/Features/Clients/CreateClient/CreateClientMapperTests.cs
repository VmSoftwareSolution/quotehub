using QuoteHub.Application.Features.Clients.CreateClient.Mappers;

namespace QuoteHub.Application.Tests.Features.Clients.CreateClient;

public class CreateClientMapperTests
{
    [Fact]
    public void ToClientEntity_TrimsTextLowercasesEmailAndNullsBlankContact()
    {
        var command = CreateClientCommands.Nit();

        var entity = command.Client.ToClientEntity(command.TenantId, ClientEntities.CreatedAt);

        Assert.Equal(command.TenantId, entity.TenantId);
        Assert.Equal("Acme S.A.S.", entity.Name);
        Assert.Equal("Calle 10 # 20-30", entity.Address);
        Assert.Equal("Bogotá", entity.City);
        Assert.Equal("Laura Pérez", entity.ContactName);
        Assert.Equal("tesoreria@acme.co", entity.ContactEmail);
        Assert.Null(entity.ContactPhone);
        Assert.True(entity.IsActive);
        Assert.Equal(ClientEntities.CreatedAt, entity.CreatedAt);
        Assert.Equal(7, entity.Id.Version);
    }
}
