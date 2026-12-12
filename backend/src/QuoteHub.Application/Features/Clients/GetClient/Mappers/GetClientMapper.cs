using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.GetClient.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Clients.GetClient.Mappers;

public static class GetClientMapper
{
    public static ResultDto<ClientDetailDto> ToResult(this ClientEntity client) =>
        ResultDto<ClientDetailDto>.Success(ToClientDetail(client), Message.ClientRetrieved);

    private static ClientDetailDto ToClientDetail(ClientEntity client) => new()
    {
        Id = client.Id,
        TenantId = client.TenantId,
        Name = client.Name,
        DocumentType = client.DocumentType,
        DocumentNumber = client.DocumentNumber,
        VerificationDigit = client.VerificationDigit,
        Address = client.Address,
        City = client.City,
        ContactName = client.ContactName,
        ContactEmail = client.ContactEmail,
        ContactPhone = client.ContactPhone,
        IsActive = client.IsActive,
        CreatedAt = client.CreatedAt,
    };
}
