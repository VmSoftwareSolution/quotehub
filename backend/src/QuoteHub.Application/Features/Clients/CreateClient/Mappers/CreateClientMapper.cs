using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.CreateClient.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Clients.CreateClient.Mappers;

public static class CreateClientMapper
{
    public static ClientEntity ToClientEntity(this CreateClientRequestDto dto, Guid tenantId, DateTimeOffset now) => new()
    {
        Id = Guid.CreateVersion7(now),
        TenantId = tenantId,
        Name = dto.Name.Trim(),
        DocumentType = dto.DocumentType,
        DocumentNumber = dto.DocumentNumber.Trim(),
        VerificationDigit = dto.VerificationDigit,
        Address = dto.Address.Trim(),
        City = dto.City.Trim(),
        ContactName = NullIfBlank(dto.ContactName),
        ContactEmail = NullIfBlank(dto.ContactEmail)?.ToLowerInvariant(),
        ContactPhone = NullIfBlank(dto.ContactPhone),
        IsActive = true,
        CreatedAt = now,
    };

    public static ResultDto<CreateClientResponseDto> ToResult(ClientEntity client) =>
        ResultDto<CreateClientResponseDto>.Success(new CreateClientResponseDto(client.Id), Message.ClientCreated);

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
