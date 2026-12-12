using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.UpdateClient.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Clients.UpdateClient.Mappers;

public static class UpdateClientMapper
{
    public static void ApplyTo(this UpdateClientRequestDto dto, ClientEntity client)
    {
        client.Name = dto.Name.Trim();
        client.DocumentType = dto.DocumentType;
        client.DocumentNumber = dto.DocumentNumber.Trim();
        client.VerificationDigit = dto.VerificationDigit;
        client.Address = dto.Address.Trim();
        client.City = dto.City.Trim();
        client.ContactName = NullIfBlank(dto.ContactName);
        client.ContactEmail = NullIfBlank(dto.ContactEmail)?.ToLowerInvariant();
        client.ContactPhone = NullIfBlank(dto.ContactPhone);
        client.IsActive = dto.IsActive;
    }

    public static ResultDto<UpdateClientResponseDto> ToResult(ClientEntity client) =>
        ResultDto<UpdateClientResponseDto>.Success(new UpdateClientResponseDto(client.Id), Message.ClientUpdated);

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
