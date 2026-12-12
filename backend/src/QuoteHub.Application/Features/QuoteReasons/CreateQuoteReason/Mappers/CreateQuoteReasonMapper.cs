using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Mappers;

public static class CreateQuoteReasonMapper
{
    public static QuoteReasonEntity ToQuoteReasonEntity(this CreateQuoteReasonRequestDto dto, Guid tenantId, DateTimeOffset now) => new()
    {
        Id = Guid.CreateVersion7(now),
        TenantId = tenantId,
        Name = dto.Name.Trim(),
        Abbreviation = dto.Abbreviation.Trim().ToUpperInvariant(),
        Description = dto.Description.Trim(),
        IsActive = true,
        CreatedAt = now,
    };

    public static ResultDto<CreateQuoteReasonResponseDto> ToResult(QuoteReasonEntity quoteReason) =>
        ResultDto<CreateQuoteReasonResponseDto>.Success(new CreateQuoteReasonResponseDto(quoteReason.Id), Message.QuoteReasonCreated);
}
