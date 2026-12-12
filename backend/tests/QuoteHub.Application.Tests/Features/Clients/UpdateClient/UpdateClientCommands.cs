using QuoteHub.Application.Features.Clients.UpdateClient.Commands;
using QuoteHub.Application.Features.Clients.UpdateClient.Dtos;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Clients.UpdateClient;

internal static class UpdateClientCommands
{
    public static UpdateClientCommand Cc(Guid tenantId, Guid clientId) => new(tenantId, clientId, new UpdateClientRequestDto
    {
        Name = " Acme Colombia ",
        DocumentType = DocumentType.CC,
        DocumentNumber = "79111222",
        Address = " Avenida 68 # 1-50 ",
        City = " Cali ",
        ContactName = "  ",
        ContactEmail = " Pagos@Acme.CO ",
        ContactPhone = " 6015550000 ",
        IsActive = true,
    });

    public static UpdateClientCommand With(Func<UpdateClientRequestDto, UpdateClientRequestDto> change)
    {
        var command = Cc(ClientEntities.TenantId, Guid.CreateVersion7());
        return command with { Client = change(command.Client) };
    }
}
