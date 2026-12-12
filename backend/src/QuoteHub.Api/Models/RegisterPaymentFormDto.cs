namespace QuoteHub.Api.Models;

public sealed record RegisterPaymentFormDto
{
    public required decimal Amount { get; init; }

    public required DateOnly PaidOn { get; init; }

    public string? Note { get; init; }

    public required int Version { get; init; }

    public IReadOnlyList<IFormFile>? Attachments { get; init; }
}
