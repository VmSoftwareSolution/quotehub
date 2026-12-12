using QuoteHub.Application.Features.Clients.CreateClient.Commands;
using QuoteHub.Application.Features.Clients.CreateClient.Dtos;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Clients.CreateClient;

internal static class CreateClientCommands
{
    public static CreateClientCommand Nit() => new(ClientEntities.TenantId, new CreateClientRequestDto
    {
        Name = "  Acme S.A.S. ",
        DocumentType = DocumentType.NIT,
        DocumentNumber = ClientEntities.Nit,
        VerificationDigit = ClientEntities.NitVerificationDigit,
        Address = " Calle 10 # 20-30 ",
        City = " Bogotá ",
        ContactName = " Laura Pérez ",
        ContactEmail = " Tesoreria@ACME.co ",
        ContactPhone = "   ",
    });

    public static CreateClientCommand Cc() => new(ClientEntities.TenantId, new CreateClientRequestDto
    {
        Name = "Carlos Gómez",
        DocumentType = DocumentType.CC,
        DocumentNumber = "79111222",
        Address = "Carrera 7 # 45-10",
        City = "Medellín",
    });

    public static CreateClientCommand With(Func<CreateClientRequestDto, CreateClientRequestDto> change) => WithClient(Nit(), change);

    public static CreateClientCommand CcWith(Func<CreateClientRequestDto, CreateClientRequestDto> change) => WithClient(Cc(), change);

    private static CreateClientCommand WithClient(CreateClientCommand command, Func<CreateClientRequestDto, CreateClientRequestDto> change) =>
        command with { Client = change(command.Client) };
}
