using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Clients.CreateClient.Dtos;

public sealed record CreateClientRequestDto
{
    public required string Name { get; init; }

    public required DocumentType DocumentType { get; init; }

    public required string DocumentNumber { get; init; }

    public int? VerificationDigit { get; init; }

    public required string Address { get; init; }

    public required string City { get; init; }

    public string? ContactName { get; init; }

    public string? ContactEmail { get; init; }

    public string? ContactPhone { get; init; }
}
