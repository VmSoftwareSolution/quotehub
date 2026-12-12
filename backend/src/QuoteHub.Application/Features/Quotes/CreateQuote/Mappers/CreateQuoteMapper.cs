using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Quotes.CreateQuote.Dtos;
using QuoteHub.Application.Features.Quotes.Shared.Mappers;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Quotes.CreateQuote.Mappers;

public static class CreateQuoteMapper
{
    private const int _firstVersion = 1;

    public static QuoteEntity ToQuoteEntity(
        this CreateQuoteRequestDto dto, Guid tenantId, int number, Guid? idempotencyKey, TenantUserEntity actor, DateTimeOffset now)
    {
        var id = Guid.CreateVersion7(now);

        return new QuoteEntity
        {
            Id = id,
            TenantId = tenantId,
            Number = number,
            ClientId = dto.ClientId,
            QuoteReasonId = dto.QuoteReasonId,
            IssueCity = dto.IssueCity.Trim(),
            IssueDate = dto.IssueDate,
            Amount = dto.Amount,
            Description = dto.Description.Trim(),
            PeriodStart = dto.PeriodStart,
            PeriodEnd = dto.PeriodEnd,
            ContractReference = QuoteChangeMapper.NullIfBlank(dto.ContractReference),
            WithholdingOption = dto.WithholdingOption,
            Status = QuoteStatus.Created,
            Version = _firstVersion,
            IdempotencyKey = idempotencyKey,
            Payments = [],
            StatusChanges =
            [
                new QuoteStatusChangeEntity
                {
                    Id = Guid.CreateVersion7(now),
                    QuoteId = id,
                    ToStatus = QuoteStatus.Created,
                    ChangedByUserId = actor.Id,
                    ChangedBy = actor.FullName,
                    ChangedAt = now,
                },
            ],
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    public static ResultDto<CreateQuoteResponseDto> ToResult(QuoteEntity quote) =>
        ResultDto<CreateQuoteResponseDto>.Success(new CreateQuoteResponseDto(quote.Id, quote.Number), Message.QuoteCreated);
}
