using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Quotes.Shared.Mappers;

public static class QuoteChangeMapper
{
    public static void MoveTo(this QuoteEntity quote, QuoteStatus status, TenantUserEntity actor, string? note, DateTimeOffset now)
    {
        quote.StatusChanges.Add(new QuoteStatusChangeEntity
        {
            Id = Guid.CreateVersion7(now),
            QuoteId = quote.Id,
            FromStatus = quote.Status,
            ToStatus = status,
            Note = NullIfBlank(note),
            ChangedByUserId = actor.Id,
            ChangedBy = actor.FullName,
            ChangedAt = now,
        });
        quote.Status = status;
        quote.Touch(now);
    }

    public static void Touch(this QuoteEntity quote, DateTimeOffset now)
    {
        quote.Version++;
        quote.UpdatedAt = now;
    }

    public static decimal PaidAmount(this QuoteEntity quote) => quote.Payments.Sum(p => p.Amount);

    public static decimal Balance(this QuoteEntity quote) => quote.Amount - quote.PaidAmount();

    public static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
