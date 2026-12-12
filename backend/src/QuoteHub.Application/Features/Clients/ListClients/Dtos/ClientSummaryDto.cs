using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Clients.ListClients.Dtos;

public sealed record ClientSummaryDto
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public required DocumentType DocumentType { get; init; }

    public required string DocumentNumber { get; init; }

    public int? VerificationDigit { get; init; }

    public required string City { get; init; }

    public string? ContactName { get; init; }

    public required bool IsActive { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
